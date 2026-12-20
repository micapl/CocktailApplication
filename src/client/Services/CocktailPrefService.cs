using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using client.Services.DAOs;

namespace client.Services;

public class CocktailUserPreference
{
    public bool IsFavourite { get; set; }
    public int Rating { get; set; } // 0 = unrated, 1..5 = stars
}

public class CocktailPreferencesService : ICocktailPreferencesDao
{
    private readonly string _filePath;
    private Dictionary<string, CocktailUserPreference> _preferences = new();
    private bool _isLoaded;

    public CocktailPreferencesService()
    {
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var folder = Path.Combine(appData, "client");
        Directory.CreateDirectory(folder);
        _filePath = Path.Combine(folder, "cocktail-preferences.json");
    }

    public async Task EnsureLoadedAsync()
    {
        if (_isLoaded)
            return;

        if (File.Exists(_filePath))
        {
            try
            {
                await using var stream = File.OpenRead(_filePath);
                var loaded = await JsonSerializer.DeserializeAsync<Dictionary<string, CocktailUserPreference>>(stream);
                if (loaded is not null)
                    _preferences = loaded;
            }
            catch
            {
                _preferences = new Dictionary<string, CocktailUserPreference>();
            }
        }

        _isLoaded = true;
    }

    public IReadOnlyDictionary<string, CocktailUserPreference> GetAllSnapshot()
    {
        var copy = new Dictionary<string, CocktailUserPreference>(_preferences.Count, StringComparer.Ordinal);
        foreach (var (drinkId, pref) in _preferences)
        {
            copy[drinkId] = new CocktailUserPreference
            {
                IsFavourite = pref.IsFavourite,
                Rating = pref.Rating
            };
        }

        return copy;
    }

    public CocktailUserPreference GetPreference(string? drinkId)
    {
        if (string.IsNullOrWhiteSpace(drinkId))
            return new CocktailUserPreference();

        return _preferences.TryGetValue(drinkId, out var pref)
            ? new CocktailUserPreference { IsFavourite = pref.IsFavourite, Rating = pref.Rating }
            : new CocktailUserPreference();
    }

    public async Task SavePreferenceAsync(string? drinkId, bool isFavourite, int rating)
    {
        if (string.IsNullOrWhiteSpace(drinkId))
            return;

        await EnsureLoadedAsync();

        var clampedRating = Math.Clamp(rating, 0, 5);
        if (!isFavourite && clampedRating == 0)
        {
            _preferences.Remove(drinkId);
        }
        else
        {
            _preferences[drinkId] = new CocktailUserPreference
            {
                IsFavourite = isFavourite,
                Rating = clampedRating
            };
        }

        await PersistToDiskAsync();
    }

    private async Task PersistToDiskAsync()
    {
        var tempPath = _filePath + ".tmp";
        await using (var stream = File.Create(tempPath))
        {
            await JsonSerializer.SerializeAsync(stream, _preferences, new JsonSerializerOptions
            {
                WriteIndented = true
            });
        }

        File.Move(tempPath, _filePath, overwrite: true);
    }
}