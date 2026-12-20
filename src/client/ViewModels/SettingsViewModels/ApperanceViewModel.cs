using System.Collections.Generic;
using client.Services;
using CommunityToolkit.Mvvm.ComponentModel;

namespace client.ViewModels.SettingsViews;

public sealed record AccentSwatchOption(AppAccentTheme Theme, string Label, string Hex);

public partial class AppearanceViewModel : ObservableObject
{
    private bool _isDarkMode = ThemeService.IsDarkMode;
    private AccentSwatchOption _selectedAccent;

    public AppearanceViewModel()
    {
        AccentOptions =
        [
            new(AppAccentTheme.Purple, "Purple", "#9B30FF"),
            new(AppAccentTheme.Ocean, "Ocean", "#0284C7"),
            new(AppAccentTheme.Forest, "Forest", "#16A34A"),
            new(AppAccentTheme.Sunset, "Sunset", "#EA580C"),
            new(AppAccentTheme.Rose, "Rose", "#E11D48"),
            new(AppAccentTheme.Slate, "Slate", "#475569")
        ];

        _selectedAccent = AccentOptions[0];
    }

    public IReadOnlyList<AccentSwatchOption> AccentOptions { get; }

    public bool IsDarkMode
    {
        get => _isDarkMode;
        set
        {
            if (SetProperty(ref _isDarkMode, value))
            {
                ThemeService.SetThemeMode(value);
            }
        }
    }

    public AccentSwatchOption SelectedAccent
    {
        get => _selectedAccent;
        set
        {
            if (value is not null && SetProperty(ref _selectedAccent, value))
            {
                ThemeService.SetAccent(value.Theme);
            }
        }
    }
}