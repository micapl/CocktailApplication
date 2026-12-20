using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using client.Services;
using CommunityToolkit.Mvvm.ComponentModel;

namespace client.ViewModels.HomeViewModels;

public class BarViewModel : ObservableObject
{
    private readonly BarInventoryService _inventoryService;

    private string _ingredientName = string.Empty;
    private string _quantityText = string.Empty;
    private string _selectedUnit = "oz";
    private string _statusMessage = string.Empty;

    public BarViewModel() : this(new BarInventoryService())
    {
    }

    public BarViewModel(BarInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
        _ = LoadInventoryAsync();
    }

    public ObservableCollection<BarIngredientItem> Ingredients { get; } = [];

    /// <summary>
    /// Common quantity/fraction strings seen in TheCocktailDB measurements.
    /// </summary>
    public IReadOnlyList<string> QuantityPresets { get; } =
    [
        "",
        "1/4",
        "1/2",
        "3/4",
        "1",
        "1 1/2",
        "2",
        "3"
    ];

    /// <summary>
    /// Units and measurement words matching TheCocktailDB conventions.
    /// </summary>
    public IReadOnlyList<string> UnitOptions { get; } =
    [
        "oz",
        "cup",
        "tsp",
        "tbsp",
        "cl",
        "ml",
        "shot",
        "dash",
        "splash",
        "pinch",
        "slice",
        "twist",
        "sprig",
        "can",
        "bottle",
        "part",
        "Top with"
    ];

    public string IngredientName
    {
        get => _ingredientName;
        set => SetProperty(ref _ingredientName, value);
    }

    public string QuantityText
    {
        get => _quantityText;
        set => SetProperty(ref _quantityText, value);
    }

    public string SelectedUnit
    {
        get => _selectedUnit;
        set => SetProperty(ref _selectedUnit, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    public string PreviewMeasurement => FormatMeasurement(QuantityText, SelectedUnit);

    public async Task LoadInventoryAsync()
    {
        var loaded = await _inventoryService.LoadAsync();
        Ingredients.Clear();
        foreach (var item in loaded.OrderBy(i => i.Name, StringComparer.OrdinalIgnoreCase))
        {
            Ingredients.Add(item);
        }
    }

    public async Task AddOrUpdateIngredientAsync()
    {
        var cleanName = IngredientName.Trim();
        if (string.IsNullOrWhiteSpace(cleanName))
        {
            StatusMessage = "Enter an ingredient name first.";
            return;
        }

        var measurement = FormatMeasurement(QuantityText, SelectedUnit);

        var existing = Ingredients.FirstOrDefault(
            i => string.Equals(i.Name, cleanName, StringComparison.OrdinalIgnoreCase));

        if (existing is not null)
        {
            existing.Name = cleanName;
            existing.Measurement = measurement;
            StatusMessage = $"Updated \"{existing.FormattedDisplay}\" in your bar.";
        }
        else
        {
            var newItem = new BarIngredientItem
            {
                Name = cleanName,
                Measurement = measurement
            };
            Ingredients.Add(newItem);
            StatusMessage = $"Added \"{newItem.FormattedDisplay}\" to your bar.";
        }

        IngredientName = string.Empty;
        QuantityText = string.Empty;
        OnPropertyChanged(nameof(PreviewMeasurement));

        await _inventoryService.SaveAllAsync(Ingredients);
    }

    public async Task RemoveIngredientAsync(BarIngredientItem? item)
    {
        if (item is null)
            return;

        Ingredients.Remove(item);
        StatusMessage = $"Removed \"{item.Name}\" from your bar.";
        await _inventoryService.SaveAllAsync(Ingredients);
    }

    public async Task ClearAllAsync()
    {
        if (Ingredients.Count == 0)
            return;

        Ingredients.Clear();
        StatusMessage = "Cleared all ingredients from your bar.";
        await _inventoryService.SaveAllAsync(Ingredients);
    }

    public void NotifyPreviewChanged()
    {
        OnPropertyChanged(nameof(PreviewMeasurement));
    }

    public static string FormatMeasurement(string? quantity, string? unit)
    {
        var q = quantity?.Trim() ?? string.Empty;
        var u = unit?.Trim() ?? string.Empty;

        if (string.IsNullOrEmpty(q) && string.IsNullOrEmpty(u))
            return string.Empty;

        if (string.IsNullOrEmpty(q))
            return u;

        if (string.IsNullOrEmpty(u))
            return q;

        return $"{q} {u}";
    }
}