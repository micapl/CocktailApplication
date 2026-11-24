using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Interactivity;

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
}