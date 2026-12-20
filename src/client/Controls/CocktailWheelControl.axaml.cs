using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using client.Models;

namespace client.Controls;

public sealed class CocktailWheelControl : Control
{
    public static readonly StyledProperty<IReadOnlyList<CocktailWheelSlice>?> SlicesProperty =
        AvaloniaProperty.Register<CocktailWheelControl, IReadOnlyList<CocktailWheelSlice>?>(nameof(Slices));

    public static readonly StyledProperty<CocktailWheelSlice?> SelectedSliceProperty =
        AvaloniaProperty.Register<CocktailWheelControl, CocktailWheelSlice?>(
            nameof(SelectedSlice),
            defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    public static readonly StyledProperty<double> HoleRatioProperty =
        AvaloniaProperty.Register<CocktailWheelControl, double>(nameof(HoleRatio), 0.58);

    private static readonly string[] Palette =
    [
        "#9B30FF", // Electric violet
        "#C084FC", // Soft lavender
        "#6D28D9", // Deep purple
        "#A855F7", // Neon amethyst
        "#38BDF8", // Subtle cyan accent
        "#F472B6"  // Berry highlight
    ];

    public IReadOnlyList<CocktailWheelSlice>? Slices
    {
        get => GetValue(SlicesProperty);
        set => SetValue(SlicesProperty, value);
    }

    public CocktailWheelSlice? SelectedSlice
    {
        get => GetValue(SelectedSliceProperty);
        set => SetValue(SelectedSliceProperty, value);
    }

    public double HoleRatio
    {
        get => GetValue(HoleRatioProperty);
        set => SetValue(HoleRatioProperty, Math.Clamp(value, 0.0, 0.85));
    }

    static CocktailWheelControl()
    {
        AffectsRender<CocktailWheelControl>(SlicesProperty, SelectedSliceProperty, HoleRatioProperty);
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);

        var slices = Slices;
        var rect = new Rect(0, 0, Bounds.Width, Bounds.Height);
        var radius = Math.Min(rect.Width, rect.Height) / 2.0 - 6;
        if (radius <= 8)
            return;

        var center = new Point(rect.Width / 2.0, rect.Height / 2.0);
        var total = slices?.Sum(s => Math.Max(0, s.Count)) ?? 0;

        if (slices is null || slices.Count == 0 || total == 0)
        {
            var emptyPen = new Pen(new SolidColorBrush(Color.Parse("#44FFFFFF")), 2);
            context.DrawEllipse(null, emptyPen, center, radius, radius);
            return;
        }

        double currentAngle = -90.0;
        for (int i = 0; i < slices.Count; i++)
        {
            var slice = slices[i];
            if (slice.Count <= 0)
                continue;

            double sweep = (double)slice.Count / total * 360.0;
            bool isSelected = ReferenceEquals(slice, SelectedSlice) || slice.Label == SelectedSlice?.Label;
            double outerR = isSelected ? radius + 4 : radius;

            var colorHex = !string.IsNullOrWhiteSpace(slice.ColorHex)
                ? slice.ColorHex
                : Palette[i % Palette.Length];

            var brush = new SolidColorBrush(Color.Parse(colorHex));
            var geometry = BuildDonutSliceGeometry(center, outerR, outerR * HoleRatio, currentAngle, sweep);

            context.DrawGeometry(brush, new Pen(Brushes.Black, 1.5), geometry);
            currentAngle += sweep;
        }
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);

        var slices = Slices;
        var total = slices?.Sum(s => Math.Max(0, s.Count)) ?? 0;
        if (slices is null || slices.Count == 0 || total == 0)
            return;

        var point = e.GetPosition(this);
        var center = new Point(Bounds.Width / 2.0, Bounds.Height / 2.0);
        var dx = point.X - center.X;
        var dy = point.Y - center.Y;
        var dist = Math.Sqrt(dx * dx + dy * dy);
        var radius = Math.Min(Bounds.Width, Bounds.Height) / 2.0 - 6;

        if (dist < radius * HoleRatio || dist > radius + 6)
            return;

        var angle = Math.Atan2(dy, dx) * 180.0 / Math.PI + 90.0;
        if (angle < 0)
            angle += 360.0;

        double acc = 0;
        foreach (var slice in slices)
        {
            double sweep = (double)slice.Count / total * 360.0;
            if (angle >= acc && angle < acc + sweep)
            {
                SelectedSlice = ReferenceEquals(SelectedSlice, slice) ? null : slice;
                break;
            }
            acc += sweep;
        }
    }

    private static PathGeometry BuildDonutSliceGeometry(
        Point center,
        double outerRadius,
        double innerRadius,
        double startAngleDeg,
        double sweepAngleDeg)
    {
        double startRad = startAngleDeg * Math.PI / 180.0;
        double endRad = (startAngleDeg + sweepAngleDeg) * Math.PI / 180.0;

        Point outerStart = new(center.X + outerRadius * Math.Cos(startRad), center.Y + outerRadius * Math.Sin(startRad));
        Point outerEnd = new(center.X + outerRadius * Math.Cos(endRad), center.Y + outerRadius * Math.Sin(endRad));
        Point innerEnd = new(center.X + innerRadius * Math.Cos(endRad), center.Y + innerRadius * Math.Sin(endRad));
        Point innerStart = new(center.X + innerRadius * Math.Cos(startRad), center.Y + innerRadius * Math.Sin(startRad));

        bool isLargeArc = sweepAngleDeg > 180.0;

        var fig = new PathFigure { StartPoint = outerStart, IsClosed = true };
        fig.Segments!.Add(new ArcSegment
        {
            Point = outerEnd,
            Size = new Size(outerRadius, outerRadius),
            SweepDirection = SweepDirection.Clockwise,
            IsLargeArc = isLargeArc
        });
        fig.Segments.Add(new LineSegment { Point = innerEnd });
        if (innerRadius > 0.5)
        {
            fig.Segments.Add(new ArcSegment
            {
                Point = innerStart,
                Size = new Size(innerRadius, innerRadius),
                SweepDirection = SweepDirection.CounterClockwise,
                IsLargeArc = isLargeArc
            });
        }

        return new PathGeometry { Figures = [fig] };
    }
}