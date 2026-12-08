using Avalonia.Controls;
using Avalonia.Interactivity;
using client.Models;
using client.ViewModels.HomeViewModels;

namespace client.Views.HomeViews;

public partial class FavouritesView : UserControl
{
    public FavouritesView()
    {
        InitializeComponent();
    }

    private async void OnRefreshClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is FavouritesViewModel vm)
            await vm.LoadFavouritesAsync();
    }

    private async void OnFavouriteToggled(object? sender, RoutedEventArgs e)
    {
        if (sender is Control { DataContext: CocktailDto cocktail } && DataContext is FavouritesViewModel vm)
            await vm.SaveCocktailPreferenceAsync(cocktail);
    }

    private async void OnRateButtonClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string tagStr, DataContext: CocktailDto cocktail }
            && int.TryParse(tagStr, out var stars)
            && DataContext is FavouritesViewModel vm)
        {
            cocktail.ToggleOrSetRating(stars);
            await vm.SaveCocktailPreferenceAsync(cocktail);
        }
    }
}