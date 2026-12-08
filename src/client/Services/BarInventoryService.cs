using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;

namespace client.Services;

public partial class BarIngredientItem : ObservableObject
{
    private string _name = string.Empty;
    private string _measurement = string.Empty;

    public string Id { get; set; } = Guid.NewGuid().ToString("N");

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    /// <summary>
    /// Formatted in TheCocktailDB style, e.g. "1 1/2 oz", "3/4 cup", "1 tsp", "Dash".
    /// </summary>
    public string Measurement
    {
        get => _measurement;
        set
        {
            if (SetProperty(ref _measurement, value))
                OnPropertyChanged(nameof(FormattedDisplay));
        }
    }

    public string FormattedDisplay =>
        string.IsNullOrWhiteSpace(Measurement)
            ? Name.Trim()
            : $"{Measurement.Trim()} {Name.Trim()}";
}

public class BarInventoryService
{
    private readonly string _filePath;
    private List<BarIngredientItem> _items = [];
    private bool _isLoaded;

    public BarInventoryService()
    {
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var folder = Path.Combine(appData, "client");
        Directory.CreateDirectory(folder);
        _filePath = Path.Combine(folder, "bar-inventory.json");
    }

    public async Task<IReadOnlyList<BarIngredientItem>> LoadAsync()
    {
        if (_isLoaded)
            return _items.Select(Clone).ToList();

        if (File.Exists(_filePath))
        {
            try
            {
                await using var stream = File.OpenRead(_filePath);
                var loaded = await JsonSerializer.DeserializeAsync<List<BarIngredientItem>>(stream);
                if (loaded is not null)
                    _items = loaded;
            }
            catch
            {
                _items = [];
            }
        }

        _isLoaded = true;
        return _items.Select(Clone).ToList();
    }

    public async Task SaveAllAsync(IEnumerable<BarIngredientItem> items)
    {
        _items = items
            .Where(i => !string.IsNullOrWhiteSpace(i.Name))
            .Select(i => new BarIngredientItem
            {
                Id = string.IsNullOrWhiteSpace(i.Id) ? Guid.NewGuid().ToString("N") : i.Id,
                Name = i.Name.Trim(),
                Measurement = i.Measurement.Trim()
            })
            .ToList();

        _isLoaded = true;

        var tempPath = _filePath + ".tmp";
        await using (var stream = File.Create(tempPath))
        {
            await JsonSerializer.SerializeAsync(stream, _items, new JsonSerializerOptions
            {
                WriteIndented = true
            });
        }

        File.Move(tempPath, _filePath, overwrite: true);
    }

    private static BarIngredientItem Clone(BarIngredientItem item) => new()
    {
        Id = item.Id,
        Name = item.Name,
        Measurement = item.Measurement
    };
}