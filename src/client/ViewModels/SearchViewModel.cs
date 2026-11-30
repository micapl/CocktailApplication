using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using client.Models;
using client.Services;
using CommunityToolkit.Mvvm.ComponentModel;

namespace client.SearchViews;

public class SearchViewModel : ObservableObject
{
    private readonly CocktailApiService _apiService;
    private CancellationTokenSource? _searchCts;

    private string _searchQuery = "margarita";
    private bool _isBusy;
    private string _statusMessage = string.Empty;

    public SearchViewModel() : this(new CocktailApiService())
    {
    }

    public SearchViewModel(CocktailApiService apiService)
    {
        _apiService = apiService;
    }

    public ObservableCollection<CocktailDto> Cocktails { get; } = [];

    public string SearchQuery
    {
        get => _searchQuery;
        set
        {
            if (SetField(ref _searchQuery, value))
            {
                _ = SearchAsync();
            }
        }
    }

    public bool IsBusy
    {
        get => _isBusy;
        private set => SetField(ref _isBusy, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetField(ref _statusMessage, value);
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
            Cocktails.Clear();
            StatusMessage = "Wpisz nazwę koktajlu, aby wyszukać.";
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

            Cocktails.Clear();
            foreach (var drink in results)
            {
                Cocktails.Add(drink);
            }

            if (Cocktails.Count == 0)
            {
                StatusMessage = $"Nie znaleziono koktajli dla: \"{query}\"";
            }
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            StatusMessage = $"Błąd podczas pobierania danych: {ex.Message}";
        }
        finally
        {
            if (!token.IsCancellationRequested)
                IsBusy = false;
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (Equals(field, value))
            return false;

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        return true;
    }

}