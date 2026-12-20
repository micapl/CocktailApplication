using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Media;
using Avalonia.Styling;

namespace client.Services;

public enum AppAccentTheme
{
    Purple,
    Ocean,
    Forest,
    Sunset,
    Rose,
    Slate
}

public sealed record AccentPalette(
    string Name,
    string PrimaryHex,
    string HoverHex,
    string MutedHex,
    string BorderHex);

public static class ThemeService
{
    public static IReadOnlyDictionary<AppAccentTheme, AccentPalette> Palettes { get; } =
        new Dictionary<AppAccentTheme, AccentPalette>
        {
            [AppAccentTheme.Purple] = new("Purple", "#9B30FF", "#7E22CE", "#229B30FF", "#669B30FF"),
            [AppAccentTheme.Ocean] = new("Ocean", "#0284C7", "#0369A1", "#220284C7", "#660284C7"),
            [AppAccentTheme.Forest] = new("Forest", "#16A34A", "#15803D", "#2216A34A", "#6616A34A"),
            [AppAccentTheme.Sunset] = new("Sunset", "#EA580C", "#C2410C", "#22EA580C", "#66EA580C"),
            [AppAccentTheme.Rose] = new("Rose", "#E11D48", "#BE123C", "#22E11D48", "#66E11D48"),
            [AppAccentTheme.Slate] = new("Slate", "#475569", "#334155", "#22475569", "#66475569")
        };

    public static bool IsDarkMode =>
        _darkModeOverride ?? Application.Current?.ActualThemeVariant == ThemeVariant.Dark;

    public static AppAccentTheme CurrentAccent { get; private set; } = AppAccentTheme.Purple;
    private static bool? _darkModeOverride;

    public static void SetThemeMode(bool isDark)
    {
        _darkModeOverride = isDark;
        if (Application.Current is null)
            return;

        Application.Current.RequestedThemeVariant = isDark
            ? ThemeVariant.Dark
            : ThemeVariant.Light;
        ApplyPalette(CurrentAccent, isDark);
    }

    public static void SetAccent(AppAccentTheme accent)
    {
        if (Application.Current is null || !Palettes.TryGetValue(accent, out var palette))
            return;

        CurrentAccent = accent;
        ApplyPalette(palette, IsDarkMode);
    }

    private static void ApplyPalette(AppAccentTheme accent, bool isDark)
    {
        ApplyPalette(Palettes[accent], isDark);
    }

    private static void ApplyPalette(AccentPalette palette, bool isDark)
    {
        var resources = Application.Current!.Resources;
        var accentColor = Color.Parse(palette.PrimaryHex);
        var hoverColor = Color.Parse(palette.HoverHex);
        var baseSurface = Color.Parse(isDark ? "#09090B" : "#F4F4F5");
        var inputSurface = Color.Parse(isDark ? "#141418" : "#F4F4F5");
        var accentBrush = new SolidColorBrush(accentColor);
        var hoverBrush = new SolidColorBrush(hoverColor);
        var mutedBrush = new SolidColorBrush(Color.Parse(palette.MutedHex));
        var borderBrush = new SolidColorBrush(Color.Parse(palette.BorderHex));

        resources["AccentColor"] = accentColor;
        resources["AccentBrush"] = accentBrush;
        resources["AccentHoverBrush"] = hoverBrush;
        resources["AccentMutedBrush"] = mutedBrush;
        resources["AccentBorderBrush"] = borderBrush;
        resources["PrimaryBG"] = accentBrush;
        resources["PrimaryBG2"] = accentBrush;
        resources["PrimaryBGHover"] = hoverBrush;
        resources["PrimaryBGGradient"] = CreateBackgroundGradient(baseSurface, accentColor, isDark);
        resources["SidebarOuterBrush"] = new SolidColorBrush(Blend(baseSurface, accentColor, isDark ? 0.3 : 0.14));
        resources["SidebarSurfaceBrush"] = new SolidColorBrush(Blend(baseSurface, accentColor, isDark ? 0.1 : 0.035));
        resources["ControlBackgroundBrush"] = new SolidColorBrush(Blend(baseSurface, accentColor, isDark ? 0.14 : 0.055));
        resources["InputBackgroundBrush"] = new SolidColorBrush(Blend(inputSurface, accentColor, isDark ? 0.12 : 0.06));
        resources["CardBackgroundBrush"] = new SolidColorBrush(Blend(baseSurface, accentColor, isDark ? 0.11 : 0.07));
        resources["CardBorderBrush"] = borderBrush;
        resources["SubtleSurfaceBrush"] = mutedBrush;

        resources["SystemAccentColor"] = accentColor;
        resources["SystemAccentColorDark1"] = Blend(accentColor, Color.Parse("#000000"), 0.15);
        resources["SystemAccentColorDark2"] = Blend(accentColor, Color.Parse("#000000"), 0.3);
        resources["SystemAccentColorDark3"] = Blend(accentColor, Color.Parse("#000000"), 0.45);
        resources["SystemAccentColorLight1"] = Blend(accentColor, Color.Parse("#FFFFFF"), 0.15);
        resources["SystemAccentColorLight2"] = Blend(accentColor, Color.Parse("#FFFFFF"), 0.3);
        resources["SystemAccentColorLight3"] = Blend(accentColor, Color.Parse("#FFFFFF"), 0.45);
    }

    private static LinearGradientBrush CreateBackgroundGradient(Color baseSurface, Color accentColor, bool isDark)
    {
        var startColor = Blend(baseSurface, accentColor, isDark ? 0.06 : 0.02);
        var endColor = Blend(baseSurface, accentColor, isDark ? 0.48 : 0.12);

        return new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
            GradientStops =
            [
                new GradientStop(startColor, 0),
                new GradientStop(endColor, 1)
            ]
        };
    }

    private static Color Blend(Color baseColor, Color tint, double amount)
    {
        return Color.FromRgb(
            BlendChannel(baseColor.R, tint.R, amount),
            BlendChannel(baseColor.G, tint.G, amount),
            BlendChannel(baseColor.B, tint.B, amount));
    }

    private static byte BlendChannel(byte baseValue, byte tintValue, double amount)
    {
        return (byte)Math.Round(baseValue + (tintValue - baseValue) * amount);
    }
}