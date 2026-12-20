using System.Collections.Generic;
using client.Factories;
using client.Services;
using client.ViewModels.HomeViewModels;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace client.ViewModels
{
    public partial class HomeViewModel : ObservableObject
    {
        private readonly AppServices _services;
        private readonly Dictionary<HomeSection, ObservableObject> _pageCache = [];

        [ObservableProperty]
        private ObservableObject? _currentPage;

        public HomeViewModel()
            : this(AppServices.Instance)
        {
        }

        public HomeViewModel(AppServices services)
        {
            _services = services;
            CurrentPage = null;
        }

        [RelayCommand]
        private void NavigateFavourites() => NavigateTo(HomeSection.Favourites, refreshFavourites: true);

        [RelayCommand]
        private void NavigateMakeCocktail() => NavigateTo(HomeSection.MakeCocktail);

        [RelayCommand]
        private void NavigateCategories() => NavigateTo(HomeSection.Categories);

        [RelayCommand]
        private void NavigateBar() => NavigateTo(HomeSection.Bar);

        private void NavigateTo(HomeSection section, bool refreshFavourites = false)
        {
            if (!_pageCache.TryGetValue(section, out var vm))
            {
                vm = HomePageFactory.Create(section, _services);
                _pageCache[section] = vm;
            }

            CurrentPage = vm;

            if (refreshFavourites && vm is FavouritesViewModel favouritesVm)
            {
                _ = favouritesVm.LoadFavouritesAsync();
            }
        }
    }
}