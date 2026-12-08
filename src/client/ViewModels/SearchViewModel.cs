using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using client.Models;
using client.Services;
using CommunityToolkit.Mvvm.ComponentModel;

namespace client.SearchViews;

public class SearchViewModel : ObservableObject
{
    private readonly CocktailApiService _apiService;
    private readonly CocktailPreferencesService _preferencesService;
    private readonly List<CocktailDto> _allCocktails = [];
    private CancellationTokenSource? _searchCts;

    private string _searchQuery = "margarita";
    private bool _isBusy;
    private string _statusMessage = string.Empty;

    private string _selectedAlcoholicFilter = "All";
    private string _selectedCategoryFilter = "All";
    private string _selectedSortOption = "Name (A-Z)";

    public SearchViewModel() : this(new CocktailApiService(), new CocktailPreferencesService())
    {
    }

    public SearchViewModel(CocktailApiService apiService, CocktailPreferencesService? preferencesService = null)
    {
        _apiService = apiService;
        _preferencesService = preferencesService ?? new CocktailPreferencesService();
    }

    public ObservableCollection<CocktailDto> Cocktails { get; } = [];
    public ObservableCollection<string> AvailableCategories { get; } = ["All"];

    public IReadOnlyList<string> AlcoholicOptions { get; } =
    [
        "All",
        "Alcoholic",
        "Non alcoholic",
        "Optional alcohol"
    ];

    public IReadOnlyList<string> SortOptions { get; } =
    [
        "Name (A-Z)",
        "Name (Z-A)",
        "Category (A-Z)",
        "ID (Asc)"
    ];

    public string SearchQuery
    {
        get => _searchQuery;
        set
        {
            if (SetProperty(ref _searchQuery, value))
            {
                _ = SearchAsync();
            }
        }
    }

    public string SelectedAlcoholicFilter
    {
        get => _selectedAlcoholicFilter;
        set
        {
            if (SetProperty(ref _selectedAlcoholicFilter, value))
            {
                ApplyFiltersAndSort();
            }
        }
    }

    public string SelectedCategoryFilter
    {
        get => _selectedCategoryFilter;
        set
        {
            if (SetProperty(ref _selectedCategoryFilter, value))
            {
                ApplyFiltersAndSort();
            }
        }
    }

    public string SelectedSortOption
    {
        get => _selectedSortOption;
        set
        {
            if (SetProperty(ref _selectedSortOption, value))
            {
                ApplyFiltersAndSort();
            }
        }
    }

    public bool IsBusy
    {
        get => _isBusy;
        private set => SetProperty(ref _isBusy, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    public void ResetFilters()
    {
        _selectedAlcoholicFilter = "All";
        OnPropertyChanged(nameof(SelectedAlcoholicFilter));

        _selectedCategoryFilter = "All";
        OnPropertyChanged(nameof(SelectedCategoryFilter));

        _selectedSortOption = "Name (A-Z)";
        OnPropertyChanged(nameof(SelectedSortOption));

        ApplyFiltersAndSort();
    }

    public async Task SaveCocktailPreferenceAsync(CocktailDto? cocktail)
    {
        if (cocktail is null)
            return;

        await _preferencesService.SavePreferenceAsync(
            cocktail.IdDrink,
            cocktail.IsFavourite,
            cocktail.Rating);
    }

    public async Task SearchAsync()
    {
        _searchCts?.Cancel();
        _searchCts?.Dispose();
        _searchCts = new CancellationTokenSource();
        var token = _searchCts.Token;

        string query = SearchQuery.Trim();
        if (string.IsNullOrEmpty(query))
        {
            _allCocktails.Clear();
            Cocktails.Clear();
            RebuildCategories();
            StatusMessage = "Type a cocktail name to search.";
            return;
        }

        IsBusy = true;
        StatusMessage = string.Empty;

        try
        {
            await Task.Delay(250, token);

            var results = await _apiService.SearchCocktailsByNameAsync(query, token);
            if (token.IsCancellationRequested)
                return;

            await ApplySavedPreferencesAsync(results);
            if (token.IsCancellationRequested)
                return;

            _allCocktails.Clear();
            _allCocktails.AddRange(results);

            RebuildCategories();
            ApplyFiltersAndSort();

            if (_allCocktails.Count == 0)
            {
                StatusMessage = $"No cocktails found for: \"{query}\"";
            }
        }
        catch (OperationCanceledException)
        {
            // Previous query canceled
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error occurred while fetching data: {ex.Message}";
        }
        finally
        {
            if (!token.IsCancellationRequested)
                IsBusy = false;
        }
    }

    private async Task ApplySavedPreferencesAsync(IEnumerable<CocktailDto> cocktails)
    {
        await _preferencesService.EnsureLoadedAsync();

        foreach (var cocktail in cocktails)
        {
            var pref = _preferencesService.GetPreference(cocktail.IdDrink);
            cocktail.IsFavourite = pref.IsFavourite;
            cocktail.Rating = pref.Rating;
        }
    }

    private void RebuildCategories()
    {
        var categories = _allCocktails
            .Select(d => d.StrCategory)
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Select(c => c!)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(c => c, StringComparer.OrdinalIgnoreCase)
            .ToList();

        AvailableCategories.Clear();
        AvailableCategories.Add("All");
        foreach (var category in categories)
        {
            AvailableCategories.Add(category);
        }

        if (!AvailableCategories.Contains(SelectedCategoryFilter))
        {
            _selectedCategoryFilter = "All";
            OnPropertyChanged(nameof(SelectedCategoryFilter));
        }
    }

    private void ApplyFiltersAndSort()
    {
        IEnumerable<CocktailDto> query = _allCocktails;

        if (!string.Equals(SelectedAlcoholicFilter, "All", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(d =>
                string.Equals(d.StrAlcoholic, SelectedAlcoholicFilter, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.Equals(SelectedCategoryFilter, "All", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(d =>
                string.Equals(d.StrCategory, SelectedCategoryFilter, StringComparison.OrdinalIgnoreCase));
        }

        query = SelectedSortOption switch
        {
            "Name (Z-A)" => query.OrderByDescending(d => d.StrDrink, StringComparer.OrdinalIgnoreCase),
            "Category (A-Z)" => query
                .OrderBy(d => d.StrCategory ?? string.Empty, StringComparer.OrdinalIgnoreCase)
                .ThenBy(d => d.StrDrink, StringComparer.OrdinalIgnoreCase),
            "ID (Asc)" => query.OrderBy(d => int.TryParse(d.IdDrink, out var id) ? id : int.MaxValue),
            _ => query.OrderBy(d => d.StrDrink, StringComparer.OrdinalIgnoreCase)
        };

        var filteredList = query.ToList();

        Cocktails.Clear();
        foreach (var item in filteredList)
        {
            Cocktails.Add(item);
        }

        if (_allCocktails.Count > 0 && Cocktails.Count == 0)
        {
            StatusMessage = "No results found matching the selected filters.";
        }
        else if (_allCocktails.Count > 0)
        {
            StatusMessage = $"Displaying {Cocktails.Count} out of {_allCocktails.Count} cocktails.";
        }
    }
}