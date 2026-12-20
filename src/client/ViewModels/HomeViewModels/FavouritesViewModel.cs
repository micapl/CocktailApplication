using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using client.Factories;
using client.Models;
using client.Services;
using client.Services.DAOs;
using CommunityToolkit.Mvvm.ComponentModel;

namespace client.ViewModels.HomeViewModels;

public class FavouritesViewModel : ObservableObject
{
    private static readonly HttpClient Http = new();
    private readonly ICocktailPreferencesDao _preferencesDao;
    private readonly CocktailFactory _cocktailFactory;

    private bool _isBusy;
    private string _statusMessage = string.Empty;

    public FavouritesViewModel() : this(AppServices.Instance.PreferencesDao)
    {
    }

    public FavouritesViewModel(ICocktailPreferencesDao preferencesDao, CocktailFactory? cocktailFactory = null)
    {
        _preferencesDao = preferencesDao;
        _cocktailFactory = cocktailFactory ?? new CocktailFactory(_preferencesDao);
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
            await _preferencesDao.EnsureLoadedAsync();

            var favEntries = _preferencesDao
                .GetAllSnapshot()
                .Where(kvp => kvp.Value is { IsFavourite: true } && !string.IsNullOrWhiteSpace(kvp.Key))
                .ToList();

            FavouriteCocktails.Clear();
            NotifyCollectionStateChanged();

            if (favEntries.Count == 0)
            {
                StatusMessage = string.Empty;
                return;
            }

            var loadedDrinks = new List<CocktailDto>();

            foreach (var (drinkId, pref) in favEntries)
            {
                var drink = await FetchCocktailByIdAsync(drinkId);
                if (drink is not null)
                {
                    _cocktailFactory.Hydrate(drink, forceFavourite: true);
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

        await _preferencesDao.SavePreferenceAsync(cocktail.IdDrink, cocktail.IsFavourite, cocktail.Rating);

        if (!cocktail.IsFavourite)
        {
            FavouriteCocktails.Remove(cocktail);
            NotifyCollectionStateChanged();
        }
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