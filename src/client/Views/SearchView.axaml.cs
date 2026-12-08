using Avalonia.Controls;
using Avalonia.Interactivity;
using client.Models;

namespace client.SearchViews;

public partial class SearchView : UserControl
{
    public SearchView()
    {
        InitializeComponent();
    }

    private async void OnSearchButtonClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is SearchViewModel vm)
            await vm.SearchAsync();
    }

    private void OnResetFiltersClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is SearchViewModel vm)
            vm.ResetFilters();
    }

    private async void OnFavouriteToggled(object? sender, RoutedEventArgs e)
    {
        if (sender is Control { DataContext: CocktailDto cocktail } && DataContext is SearchViewModel vm)
        {
            await vm.SaveCocktailPreferenceAsync(cocktail);
        }
    }

    private async void OnRateButtonClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { DataContext: CocktailDto cocktail, Tag: string tagText }
            && int.TryParse(tagText, out var stars)
            && DataContext is SearchViewModel vm)
        {
            cocktail.ToggleOrSetRating(stars);
            await vm.SaveCocktailPreferenceAsync(cocktail);
        }
    }
}