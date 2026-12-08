using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using client.Models;
using client.Services;
using CommunityToolkit.Mvvm.ComponentModel;

namespace client.ViewModels.HomeViewModels;

public class FavouritesViewModel : ObservableObject
{
    private static readonly HttpClient Http = new();
    private readonly CocktailPreferencesService _preferencesService;
    private readonly string _preferencesFilePath;

    private bool _isBusy;
    private string _statusMessage = string.Empty;

    public FavouritesViewModel() : this(new CocktailPreferencesService())
    {
    }

    public FavouritesViewModel(CocktailPreferencesService preferencesService)
    {
        _preferencesService = preferencesService;

        var appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        _preferencesFilePath = Path.Combine(appData, "client", "cocktail-preferences.json");

        _ = LoadFavouritesAsync();
    }

    public ObservableCollection<CocktailDto> FavouriteCocktails { get; } = [];

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            if (SetProperty(ref _isBusy, value))
                OnPropertyChanged(nameof(ShowEmptyState));
        }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    public bool HasFavourites => FavouriteCocktails.Count > 0;

    public bool ShowEmptyState => !IsBusy && FavouriteCocktails.Count == 0;

    public async Task LoadFavouritesAsync()
    {
        IsBusy = true;
        StatusMessage = "Loading your favourite cocktails...";

        try
        {
            await _preferencesService.EnsureLoadedAsync();

            var favIds = await GetFavouritedDrinkIdsAsync();

            FavouriteCocktails.Clear();
            NotifyCollectionStateChanged();

            if (favIds.Count == 0)
            {
                StatusMessage = string.Empty;
                return;
            }

            var loadedDrinks = new List<CocktailDto>();

            foreach (var drinkId in favIds)
            {
                var pref = _preferencesService.GetPreference(drinkId);
                if (!pref.IsFavourite)
                    continue;

                var drink = await FetchCocktailByIdAsync(drinkId);
                if (drink is not null)
                {
                    drink.IsFavourite = true;
                    drink.Rating = pref.Rating;
                    loadedDrinks.Add(drink);
                }
            }

            foreach (var drink in loadedDrinks.OrderBy(d => d.StrDrink, StringComparer.OrdinalIgnoreCase))
            {
                FavouriteCocktails.Add(drink);
            }

            NotifyCollectionStateChanged();
            StatusMessage = string.Empty;
        }
        catch (Exception ex)
        {
            StatusMessage = $"Could not load favourites: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    public async Task SaveCocktailPreferenceAsync(CocktailDto cocktail)
    {
        if (string.IsNullOrWhiteSpace(cocktail.IdDrink))
            return;

        await _preferencesService.SavePreferenceAsync(cocktail.IdDrink, cocktail.IsFavourite, cocktail.Rating);

        if (!cocktail.IsFavourite)
        {
            FavouriteCocktails.Remove(cocktail);
            NotifyCollectionStateChanged();
        }
    }

    private async Task<List<string>> GetFavouritedDrinkIdsAsync()
    {
        if (!File.Exists(_preferencesFilePath))
            return [];

        await using var stream = File.OpenRead(_preferencesFilePath);
        var dict = await JsonSerializer.DeserializeAsync<Dictionary<string, CocktailUserPreference>>(stream);

        if (dict is null)
            return [];

        return dict
            .Where(kvp => kvp.Value is { IsFavourite: true } && !string.IsNullOrWhiteSpace(kvp.Key))
            .Select(kvp => kvp.Key)
            .Distinct(StringComparer.Ordinal)
            .ToList();
    }

    private void NotifyCollectionStateChanged()
    {
        OnPropertyChanged(nameof(HasFavourites));
        OnPropertyChanged(nameof(ShowEmptyState));
    }

    private static async Task<CocktailDto?> FetchCocktailByIdAsync(string id)
    {
        var url = $"https://www.thecocktaildb.com/api/json/v1/1/lookup.php?i={Uri.EscapeDataString(id)}";
        using var response = await Http.GetAsync(url);
        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync();
        var payload = await JsonSerializer.DeserializeAsync<CocktailLookupResponse>(
            stream,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        return payload?.Drinks?.FirstOrDefault();
    }

    private sealed class CocktailLookupResponse
    {
        public List<CocktailDto>? Drinks { get; set; }
    }
}