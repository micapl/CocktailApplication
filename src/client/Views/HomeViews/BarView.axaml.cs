using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using client.Services;
using client.ViewModels.HomeViewModels;

namespace client.Views.HomeViews;

public partial class BarView : UserControl
{
    public BarView()
    {
        InitializeComponent();
    }

    private async void OnAddIngredientClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is BarViewModel vm)
            await vm.AddOrUpdateIngredientAsync();
    }

    private async void OnRemoveIngredientClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Control { DataContext: BarIngredientItem item } && DataContext is BarViewModel vm)
            await vm.RemoveIngredientAsync(item);
    }

    private async void OnClearAllClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is BarViewModel vm)
            await vm.ClearAllAsync();
    }

    private void OnUnitSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (DataContext is BarViewModel vm)
            vm.NotifyPreviewChanged();
    }

    private void OnMeasurementInputKeyUp(object? sender, KeyEventArgs e)
    {
        if (DataContext is BarViewModel vm)
            vm.NotifyPreviewChanged();
    }
}