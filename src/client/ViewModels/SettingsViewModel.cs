using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace client.ViewModels.SettingsViewModels;

public partial class SettingsViewModel : ObservableObject
{
    [ObservableProperty]
    private object? _currentSectionContent;

    [RelayCommand]
    private void ShowAccount()
    {
        CurrentSectionContent = new TextBlock
        {
            Text = "Account settings",
            Margin = new Avalonia.Thickness(8)
        };
    }

    [RelayCommand]
    private void ShowAppearance()
    {
        CurrentSectionContent = new TextBlock
        {
            Text = "Appearance settings",
            Margin = new Avalonia.Thickness(8)
        };
    }

    [RelayCommand]
    private void ShowAbout()
    {
        CurrentSectionContent = new TextBlock
        {
            Text = "About this app",
            Margin = new Avalonia.Thickness(8)
        };
    }
}