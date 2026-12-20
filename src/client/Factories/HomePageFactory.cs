using System;
using client.Services;
using client.ViewModels.HomeViewModels;
using CommunityToolkit.Mvvm.ComponentModel;

namespace client.Factories;

public enum HomeSection
{
    Bar,
    Favourites,
    MakeCocktail,
    Categories
}

public static class HomePageFactory
{
    public static ObservableObject Create(HomeSection section, AppServices? services = null)
    {
        var appServices = services ?? AppServices.Instance;

        return section switch
        {
            HomeSection.Favourites => new FavouritesViewModel(appServices.PreferencesDao),
            HomeSection.Bar => new BarViewModel(),
            HomeSection.MakeCocktail => new MakeCocktailViewModel(),
            HomeSection.Categories => new CocktailCategoriesViewModel(),
            _ => throw new ArgumentOutOfRangeException(nameof(section), section, null)
        };
    }
}