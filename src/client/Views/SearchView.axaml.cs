using Avalonia.Controls;
using Avalonia.Interactivity;
using client.ViewModels;

namespace client.SearchViews;

public partial class SearchView : UserControl
{
    public SearchView()
    {
        InitializeComponent();
        DataContext ??= new SearchViewModel();
    }

    private async void OnSearchButtonClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is SearchViewModel vm)
        {
            await vm.SearchAsync();
        }
    }

    private void OnResetFiltersClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is SearchViewModel vm)
        {
            vm.ResetFilters();
        }
    }
    
}