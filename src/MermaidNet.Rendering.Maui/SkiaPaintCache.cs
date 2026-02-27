using MermaidNet.Core.Common;
using MermaidNet.Core.Rendering;
using SkiaSharp;

namespace MermaidNet.Rendering.Maui;

/// <summary>
/// Pools and caches <see cref="SKPaint"/> objects to minimise allocation during rendering.
/// </summary>
public sealed class SkiaPaintCache : IDisposable
{
    private readonly List<SKPaint> _owned = new();
    private bool _disposed;

    /// <summary>Creates or retrieves a stroke <see cref="SKPaint"/> for the given <see cref="StrokeStyle"/>.</summary>
    public SKPaint GetStrokePaint(StrokeStyle stroke)
    {
        var paint = new SKPaint
        {
            Style       = SKPaintStyle.Stroke,
            Color       = ColorConverter.ToSKColor(stroke.Color),
            StrokeWidth = stroke.Width,
            IsAntialias = true,
        };
        if (stroke.DashPattern is { Length: > 0 })
            paint.PathEffect = SKPathEffect.CreateDash(stroke.DashPattern, 0f);
        _owned.Add(paint);
        return paint;
    }

    /// <summary>Creates or retrieves a fill <see cref="SKPaint"/> for the given <see cref="FillStyle"/>.</summary>
    public SKPaint GetFillPaint(FillStyle fill)
    {
        var paint = new SKPaint
        {
            Style       = SKPaintStyle.Fill,
            Color       = fill.Kind == FillKind.None
                              ? SKColors.Transparent
                              : ColorConverter.ToSKColor(fill.Color),
            IsAntialias = true,
        };
        _owned.Add(paint);
        return paint;
    }

    /// <summary>Creates a text <see cref="SKPaint"/> for the given <see cref="TextStyle"/>.</summary>
    public SKPaint GetTextPaint(TextStyle text)
    {
        var paint = new SKPaint
        {
            Color       = ColorConverter.ToSKColor(text.Color),
            IsAntialias = true,
        };
        _owned.Add(paint);
        return paint;
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        foreach (var p in _owned) p.Dispose();
        _owned.Clear();
    }
}
