using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using client.Factories;
using client.Models;
using client.Services;
using client.Services.DAOs;
using client.Services.Queries;
using CommunityToolkit.Mvvm.ComponentModel;

namespace client.SearchViews;

public class SearchViewModel : ObservableObject
{
    private static readonly string[] WheelPalette =
    [
        "#9B30FF",
        "#C084FC",
        "#6D28D9",
        "#A855F7",
        "#38BDF8",
        "#F472B6"
    ];

    private readonly CocktailApiService _apiService;
    private readonly ICocktailPreferencesDao _preferencesService;
    private readonly CocktailFactory _cocktailFactory;
    private readonly List<CocktailDto> _allCocktails = [];
    private CancellationTokenSource? _searchCts;

    private string _searchQuery = "margarita";
    private bool _isBusy;
    private string _statusMessage = string.Empty;

    private string _selectedAlcoholicFilter = "All";
    private string _selectedCategoryFilter = "All";
    private string _selectedGlassFilter = "All";
    private int _minRatingFilter;
    private bool _favouritesOnlyFilter;
    private string _selectedSortOption = "Name (A-Z)";
    private CocktailLayoutMode _layoutMode = CocktailLayoutMode.Grid;

    private bool _isIngredientWheelVisible;
    private IReadOnlyList<CocktailWheelSlice> _ingredientWheelSlices = [];
    private CocktailWheelSlice? _selectedIngredientSlice;
    private string? _selectedIngredientFilter;
    private int _wheelDrinkCount;

    public SearchViewModel()
        : this(new CocktailApiService(), AppServices.Instance.PreferencesDao)
    {
    }

    public SearchViewModel(
        CocktailApiService apiService,
        ICocktailPreferencesDao? preferencesService = null,
        CocktailFactory? cocktailFactory = null)
    {
        _apiService = apiService;
        _preferencesService = preferencesService ?? AppServices.Instance.PreferencesDao;
        _cocktailFactory = cocktailFactory ?? new CocktailFactory(_preferencesService);
    }

    public ObservableCollection<CocktailDto> Cocktails { get; } = [];
    public ObservableCollection<string> AvailableCategories { get; } = ["All"];
    public ObservableCollection<string> AvailableGlasses { get; } = ["All"];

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
        "Rating (High-Low)",
        "Favourites First",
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

    public string SelectedGlassFilter
    {
        get => _selectedGlassFilter;
        set
        {
            if (SetProperty(ref _selectedGlassFilter, value))
            {
                ApplyFiltersAndSort();
            }
        }
    }

    public int MinRatingFilter
    {
        get => _minRatingFilter;
        set
        {
            var clamped = Math.Clamp(value, 0, 5);
            if (SetProperty(ref _minRatingFilter, clamped))
            {
                ApplyFiltersAndSort();
            }
        }
    }

    public bool FavouritesOnlyFilter
    {
        get => _favouritesOnlyFilter;
        set
        {
            if (SetProperty(ref _favouritesOnlyFilter, value))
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

    public CocktailLayoutMode LayoutMode
    {
        get => _layoutMode;
        set
        {
            if (SetProperty(ref _layoutMode, value))
            {
                OnPropertyChanged(nameof(IsGridLayout));
                OnPropertyChanged(nameof(IsCompactListLayout));
            }
        }
    }

    public bool IsGridLayout => LayoutMode == CocktailLayoutMode.Grid;
    public bool IsCompactListLayout => LayoutMode == CocktailLayoutMode.CompactList;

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

    public bool IsIngredientWheelVisible
    {
        get => _isIngredientWheelVisible;
        set => SetProperty(ref _isIngredientWheelVisible, value);
    }

    public IReadOnlyList<CocktailWheelSlice> IngredientWheelSlices
    {
        get => _ingredientWheelSlices;
        private set => SetProperty(ref _ingredientWheelSlices, value);
    }

    public CocktailWheelSlice? SelectedIngredientSlice
    {
        get => _selectedIngredientSlice;
        set
        {
            if (!SetProperty(ref _selectedIngredientSlice, value))
                return;

            SelectedIngredientFilter = value is null ||
                string.Equals(value.Label, "Other", StringComparison.OrdinalIgnoreCase)
                ? null
                : value.Label;

            OnPropertyChanged(nameof(WheelCenterLabel));
            ApplyFiltersAndSort();
        }
    }

    public string? SelectedIngredientFilter
    {
        get => _selectedIngredientFilter;
        private set => SetProperty(ref _selectedIngredientFilter, value);
    }

    public string WheelCenterLabel =>
        SelectedIngredientSlice is { } slice
            ? $"{slice.Label}\n{slice.Percentage:0.#}%"
            : $"{_wheelDrinkCount}\n{(_wheelDrinkCount == 1 ? "drink" : "drinks")}";

    public void ResetFilters()
    {
        _selectedAlcoholicFilter = "All";
        OnPropertyChanged(nameof(SelectedAlcoholicFilter));

        _selectedCategoryFilter = "All";
        OnPropertyChanged(nameof(SelectedCategoryFilter));

        _selectedGlassFilter = "All";
        OnPropertyChanged(nameof(SelectedGlassFilter));

        _minRatingFilter = 0;
        OnPropertyChanged(nameof(MinRatingFilter));

        _favouritesOnlyFilter = false;
        OnPropertyChanged(nameof(FavouritesOnlyFilter));

        _selectedSortOption = "Name (A-Z)";
        OnPropertyChanged(nameof(SelectedSortOption));

        _selectedIngredientSlice = null;
        _selectedIngredientFilter = null;
        OnPropertyChanged(nameof(SelectedIngredientSlice));
        OnPropertyChanged(nameof(SelectedIngredientFilter));
        OnPropertyChanged(nameof(WheelCenterLabel));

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

        if (FavouritesOnlyFilter || MinRatingFilter > 0 || SelectedSortOption == "Favourites First")
        {
            ApplyFiltersAndSort();
        }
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
            RebuildFacetOptions();
            ClearSelectedIngredientFilter(notifyWheelCenter: false);
            _wheelDrinkCount = 0;
            RefreshIngredientWheel([]);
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

            await HydrateCocktailsAsync(results);
            if (token.IsCancellationRequested)
                return;

            _allCocktails.Clear();
            _allCocktails.AddRange(results);

            RebuildFacetOptions();
            SyncSelectedIngredientSliceWithCurrentSlices();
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
            _wheelDrinkCount = 0;
            RefreshIngredientWheel([]);
            StatusMessage = $"Error occurred while fetching data: {ex.Message}";
        }
        finally
        {
            if (!token.IsCancellationRequested)
                IsBusy = false;
        }
    }

    private async Task HydrateCocktailsAsync(IEnumerable<CocktailDto> cocktails)
    {
        await _preferencesService.EnsureLoadedAsync();

        foreach (var cocktail in cocktails)
        {
            _cocktailFactory.Hydrate(cocktail);
        }
    }

    private void RebuildFacetOptions()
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

        var glasses = _allCocktails
            .Select(d => d.StrGlass)
            .Where(g => !string.IsNullOrWhiteSpace(g))
            .Select(g => g!)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(g => g, StringComparer.OrdinalIgnoreCase)
            .ToList();

        AvailableGlasses.Clear();
        AvailableGlasses.Add("All");
        foreach (var glass in glasses)
        {
            AvailableGlasses.Add(glass);
        }

        if (!AvailableGlasses.Contains(SelectedGlassFilter))
        {
            _selectedGlassFilter = "All";
            OnPropertyChanged(nameof(SelectedGlassFilter));
        }
    }

    private void SyncSelectedIngredientSliceWithCurrentSlices()
    {
        if (string.IsNullOrWhiteSpace(SelectedIngredientFilter))
            return;

        var slices = BuildIngredientSlices(_allCocktails);
        var match = slices.FirstOrDefault(s =>
            string.Equals(s.Label, SelectedIngredientFilter, StringComparison.OrdinalIgnoreCase));

        if (match is null)
        {
            ClearSelectedIngredientFilter(notifyWheelCenter: false);
        }
        else
        {
            _selectedIngredientSlice = match;
            OnPropertyChanged(nameof(SelectedIngredientSlice));
        }
    }

    private void ClearSelectedIngredientFilter(bool notifyWheelCenter = true)
    {
        _selectedIngredientSlice = null;
        _selectedIngredientFilter = null;
        OnPropertyChanged(nameof(SelectedIngredientSlice));
        OnPropertyChanged(nameof(SelectedIngredientFilter));

        if (notifyWheelCenter)
            OnPropertyChanged(nameof(WheelCenterLabel));
    }

    private void ApplyFiltersAndSort()
    {
        var query = new CocktailQuery
        {
            SearchText = null,
            Category = SelectedCategoryFilter,
            Glass = SelectedGlassFilter,
            AlcoholicFilter = SelectedAlcoholicFilter,
            MinRating = MinRatingFilter,
            FavouritesOnly = FavouritesOnlyFilter,
            LayoutMode = LayoutMode
        };

        var sortOption = SelectedSortOption switch
        {
            "Name (Z-A)" => CocktailSortOption.NameDesc,
            "Category (A-Z)" => CocktailSortOption.NameAsc,
            "Rating (High-Low)" => CocktailSortOption.RatingDesc,
            "Favourites First" => CocktailSortOption.FavouritesFirst,
            _ => CocktailSortOption.NameAsc
        };

        IEnumerable<CocktailDto> filtered = CocktailQueryBuilder.Execute(_allCocktails, query, sortOption);

        filtered = SelectedSortOption switch
        {
            "Category (A-Z)" => filtered
                .OrderBy(d => d.StrCategory ?? string.Empty, StringComparer.OrdinalIgnoreCase)
                .ThenBy(d => d.StrDrink, StringComparer.OrdinalIgnoreCase),
            "ID (Asc)" => filtered.OrderBy(d => int.TryParse(d.IdDrink, out var id) ? id : int.MaxValue),
            _ => filtered
        };

        var baseFilteredList = filtered.ToList();

        IEnumerable<CocktailDto> finalSequence = baseFilteredList;
        if (!string.IsNullOrWhiteSpace(SelectedIngredientFilter))
        {
            finalSequence = finalSequence.Where(dto => ContainsIngredient(dto, SelectedIngredientFilter));
        }

        var filteredList = finalSequence.ToList();

        // Update center count from the narrowed results, while keeping slices anchored to the facet set
        _wheelDrinkCount = filteredList.Count;
        RefreshIngredientWheel(baseFilteredList);

        Cocktails.Clear();
        foreach (var item in filteredList)
        {
            Cocktails.Add(item);
        }

        if (_allCocktails.Count > 0 && Cocktails.Count == 0)
        {
            StatusMessage = string.IsNullOrWhiteSpace(SelectedIngredientFilter)
                ? "No results found matching the selected filters."
                : $"No cocktails found with {SelectedIngredientFilter} under the selected filters.";
        }
        else if (_allCocktails.Count > 0)
        {
            StatusMessage = string.IsNullOrWhiteSpace(SelectedIngredientFilter)
                ? $"Displaying {Cocktails.Count} out of {_allCocktails.Count} cocktails."
                : $"Displaying {Cocktails.Count} out of {_allCocktails.Count} cocktails (ingredient: {SelectedIngredientFilter}).";
        }
    }

    private void RefreshIngredientWheel(IEnumerable<CocktailDto> source)
    {
        IngredientWheelSlices = BuildIngredientSlices(source);
        OnPropertyChanged(nameof(WheelCenterLabel));
    }

    private static IReadOnlyList<CocktailWheelSlice> BuildIngredientSlices(
        IEnumerable<CocktailDto> cocktails,
        int maxSlices = 6)
    {
        var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        foreach (var dto in cocktails)
        {
            var seenInDrink = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var raw in dto.RawIngredients)
            {
                var normalized = NormalizeIngredient(raw);
                if (normalized is null || !seenInDrink.Add(normalized))
                    continue;

                counts[normalized] = counts.TryGetValue(normalized, out var c) ? c + 1 : 1;
            }
        }

        var total = counts.Values.Sum();
        if (total == 0)
            return [];

        var ordered = counts
            .OrderByDescending(kvp => kvp.Value)
            .ThenBy(kvp => kvp.Key, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var top = ordered.Take(maxSlices).ToList();
        var otherCount = ordered.Skip(maxSlices).Sum(kvp => kvp.Value);

        var slices = new List<CocktailWheelSlice>(top.Count + (otherCount > 0 ? 1 : 0));
        for (var i = 0; i < top.Count; i++)
        {
            var (label, count) = top[i];
            slices.Add(new CocktailWheelSlice(
                Label: label,
                Count: count,
                Percentage: Math.Round(count * 100.0 / total, 1),
                ColorHex: WheelPalette[i % WheelPalette.Length]));
        }

        if (otherCount > 0)
        {
            slices.Add(new CocktailWheelSlice(
                Label: "Other",
                Count: otherCount,
                Percentage: Math.Round(otherCount * 100.0 / total, 1),
                ColorHex: "#52525B"));
        }

        return slices;
    }

    private static string? NormalizeIngredient(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        var collapsed = string.Join(' ', value.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries));
        return CultureInfo.InvariantCulture.TextInfo.ToTitleCase(collapsed.ToLowerInvariant());
    }

    private static bool ContainsIngredient(CocktailDto dto, string ingredient) =>
        dto.RawIngredients.Any(raw =>
            string.Equals(NormalizeIngredient(raw), ingredient, StringComparison.OrdinalIgnoreCase));
}