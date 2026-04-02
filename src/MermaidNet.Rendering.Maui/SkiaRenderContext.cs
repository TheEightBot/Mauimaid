using MermaidNet.Core.Common;
using MermaidNet.Core.Rendering;
using SkiaSharp;

namespace MermaidNet.Rendering.Maui;

/// <summary>
/// <see cref="IRenderContext"/> implementation backed by a SkiaSharp <see cref="SKCanvas"/>.
/// All logical coordinates are scaled to physical pixels using <see cref="Scale"/>.
/// </summary>
public sealed class SkiaRenderContext : IRenderContext, IDisposable
{
    private readonly SKCanvas    _canvas;
    private readonly SkiaFontCache  _fontCache;
    private readonly SkiaPaintCache _paintCache;
    private bool _disposed;

    /// <summary>Pixel scale factor applied to all coordinates and sizes.</summary>
    public float PixelScale { get; }

    /// <inheritdoc/>
    public float Width  { get; }

    /// <inheritdoc/>
    public float Height { get; }

    /// <summary>
    /// Creates a new <see cref="SkiaRenderContext"/>.
    /// </summary>
    /// <param name="canvas">The SkiaSharp canvas to draw on.</param>
    /// <param name="width">Logical (unscaled) width in pixels.</param>
    /// <param name="height">Logical (unscaled) height in pixels.</param>
    /// <param name="scale">Pixel density scale factor (e.g. 2.0 for Retina).</param>
    /// <param name="fontCache">Optional shared font cache; a new one is created if not supplied.</param>
    public SkiaRenderContext(
        SKCanvas        canvas,
        float           width,
        float           height,
        float           scale     = 1f,
        SkiaFontCache?  fontCache = null)
    {
        _canvas     = canvas;
        Width       = width;
        Height      = height;
        PixelScale  = scale;
        _fontCache  = fontCache ?? new SkiaFontCache();
        _paintCache = new SkiaPaintCache();
    }

    // ── Transform ───────────────────────────────────────────────────────────

    /// <inheritdoc/>
    public void Save()    => _canvas.Save();

    /// <inheritdoc/>
    public void Restore() => _canvas.Restore();

    /// <inheritdoc/>
    public void Translate(float dx, float dy) => _canvas.Translate(dx * PixelScale, dy * PixelScale);

    /// <inheritdoc/>
    public void Scale(float sx, float sy) => _canvas.Scale(sx, sy);

    /// <inheritdoc/>
    public void Rotate(float radians) => _canvas.RotateRadians(radians);

    // ── Clipping ────────────────────────────────────────────────────────────

    /// <inheritdoc/>
    public void ClipRect(MermaidRect rect)
        => _canvas.ClipRect(ToSKRect(rect));

    // ── Primitives ──────────────────────────────────────────────────────────

    /// <inheritdoc/>
    public void DrawRect(MermaidRect rect, FillStyle fill, StrokeStyle? stroke = null)
    {
        var r = ToSKRect(rect);
        if (fill.Kind != FillKind.None)
            _canvas.DrawRect(r, _paintCache.GetFillPaint(fill));
        if (stroke != null)
            _canvas.DrawRect(r, _paintCache.GetStrokePaint(stroke));
    }

    /// <inheritdoc/>
    public void DrawRoundRect(MermaidRect rect, float radiusX, float radiusY, FillStyle fill, StrokeStyle? stroke = null)
    {
        var rr = new SKRoundRect(ToSKRect(rect), radiusX * PixelScale, radiusY * PixelScale);
        if (fill.Kind != FillKind.None)
            _canvas.DrawRoundRect(rr, _paintCache.GetFillPaint(fill));
        if (stroke != null)
            _canvas.DrawRoundRect(rr, _paintCache.GetStrokePaint(stroke));
    }

    /// <inheritdoc/>
    public void DrawEllipse(MermaidPoint center, float radiusX, float radiusY, FillStyle fill, StrokeStyle? stroke = null)
    {
        float cx = center.X * PixelScale, cy = center.Y * PixelScale;
        float rx = radiusX * PixelScale,  ry = radiusY * PixelScale;
        if (fill.Kind != FillKind.None)
            _canvas.DrawOval(cx, cy, rx, ry, _paintCache.GetFillPaint(fill));
        if (stroke != null)
            _canvas.DrawOval(cx, cy, rx, ry, _paintCache.GetStrokePaint(stroke));
    }

    /// <inheritdoc/>
    public void DrawLine(MermaidPoint from, MermaidPoint to, StrokeStyle stroke)
        => _canvas.DrawLine(
            from.X * PixelScale, from.Y * PixelScale,
            to.X   * PixelScale, to.Y   * PixelScale,
            _paintCache.GetStrokePaint(stroke));

    /// <inheritdoc/>
    public void DrawPolyline(IReadOnlyList<MermaidPoint> points, StrokeStyle stroke)
    {
        if (points.Count < 2) return;
        using var path = BuildPolylinePath(points, closed: false);
        _canvas.DrawPath(path, _paintCache.GetStrokePaint(stroke));
    }

    /// <inheritdoc/>
    public void DrawPolygon(IReadOnlyList<MermaidPoint> points, FillStyle fill, StrokeStyle? stroke = null)
    {
        if (points.Count < 2) return;
        using var path = BuildPolylinePath(points, closed: true);
        if (fill.Kind != FillKind.None)
            _canvas.DrawPath(path, _paintCache.GetFillPaint(fill));
        if (stroke != null)
            _canvas.DrawPath(path, _paintCache.GetStrokePaint(stroke));
    }

    /// <inheritdoc/>
    public void DrawBezier(MermaidPoint p0, MermaidPoint p1, MermaidPoint p2, MermaidPoint p3, StrokeStyle stroke)
    {
        using var path = new SKPath();
        path.MoveTo(p0.X * PixelScale, p0.Y * PixelScale);
        path.CubicTo(
            p1.X * PixelScale, p1.Y * PixelScale,
            p2.X * PixelScale, p2.Y * PixelScale,
            p3.X * PixelScale, p3.Y * PixelScale);
        _canvas.DrawPath(path, _paintCache.GetStrokePaint(stroke));
    }

    /// <inheritdoc/>
    public void DrawPath(RenderPath path, FillStyle fill, StrokeStyle? stroke = null)
    {
        using var skPath = BuildSKPath(path);
        if (fill.Kind != FillKind.None)
            _canvas.DrawPath(skPath, _paintCache.GetFillPaint(fill));
        if (stroke != null)
            _canvas.DrawPath(skPath, _paintCache.GetStrokePaint(stroke));
    }

    // ── Arrow Heads ──────────────────────────────────────────────────────────

    /// <inheritdoc/>
    public void DrawArrowHead(
        MermaidPoint from, MermaidPoint tip,
        ArrowHeadType type,
        FillStyle fill, StrokeStyle stroke,
        float size = 8f)
    {
        float dx = tip.X - from.X;
        float dy = tip.Y - from.Y;
        float len = MathF.Sqrt(dx * dx + dy * dy);
        if (len < 0.001f) return;

        float ux = dx / len, uy = dy / len;  // unit vector toward tip
        float px = -uy,      py = ux;         // perpendicular

        float s = size; // logical pixels; scaled to physical when passed to canvas

        using var path = new SKPath();

        switch (type)
        {
            case ArrowHeadType.None:
                return;

            case ArrowHeadType.OpenArrow:
                // Open chevron: two lines from base-left and base-right to tip
                path.MoveTo((tip.X - ux * s + px * s * 0.5f) * PixelScale, (tip.Y - uy * s + py * s * 0.5f) * PixelScale);
                path.LineTo(tip.X * PixelScale, tip.Y * PixelScale);
                path.LineTo((tip.X - ux * s - px * s * 0.5f) * PixelScale, (tip.Y - uy * s - py * s * 0.5f) * PixelScale);
                _canvas.DrawPath(path, _paintCache.GetStrokePaint(stroke));
                break;

            case ArrowHeadType.Diamond:
            case ArrowHeadType.OpenDiamond:
                {
                    float mid = s * 0.8f;
                    path.MoveTo(tip.X * PixelScale, tip.Y * PixelScale);
                    path.LineTo((tip.X - ux * mid + px * mid * 0.5f) * PixelScale, (tip.Y - uy * mid + py * mid * 0.5f) * PixelScale);
                    path.LineTo((tip.X - ux * s)                     * PixelScale, (tip.Y - uy * s)                     * PixelScale);
                    path.LineTo((tip.X - ux * mid - px * mid * 0.5f) * PixelScale, (tip.Y - uy * mid - py * mid * 0.5f) * PixelScale);
                    path.Close();
                    if (type == ArrowHeadType.Diamond && fill.Kind != FillKind.None)
                        _canvas.DrawPath(path, _paintCache.GetFillPaint(fill));
                    _canvas.DrawPath(path, _paintCache.GetStrokePaint(stroke));
                }
                break;

            case ArrowHeadType.Circle:
            case ArrowHeadType.OpenCircle:
                {
                    float r = s * 0.4f;
                    float cx = (tip.X - ux * r) * PixelScale;
                    float cy = (tip.Y - uy * r) * PixelScale;
                    if (type == ArrowHeadType.Circle && fill.Kind != FillKind.None)
                        _canvas.DrawCircle(cx, cy, r, _paintCache.GetFillPaint(fill));
                    _canvas.DrawCircle(cx, cy, r, _paintCache.GetStrokePaint(stroke));
                }
                break;

            case ArrowHeadType.Cross:
                {
                    float hs = s * 0.4f;
                    float bx = (tip.X - ux * hs) * PixelScale;
                    float by = (tip.Y - uy * hs) * PixelScale;
                    _canvas.DrawLine(bx + px * hs, by + py * hs, bx - px * hs, by - py * hs,
                        _paintCache.GetStrokePaint(stroke));
                }
                break;

            // ER crow's-foot markers are rendered as small perpendicular lines
            case ArrowHeadType.ErdOne:
            case ArrowHeadType.ErdMany:
            case ArrowHeadType.ErdZeroOrOne:
            case ArrowHeadType.ErdZeroOrMany:
            case ArrowHeadType.ErdOneOrMany:
                DrawErdMarker(tip, ux, uy, px, py, s, type, stroke);
                break;

            default: // ArrowHeadType.Arrow — filled triangle
                path.MoveTo(tip.X * PixelScale, tip.Y * PixelScale);
                path.LineTo((tip.X - ux * s + px * s * 0.5f) * PixelScale, (tip.Y - uy * s + py * s * 0.5f) * PixelScale);
                path.LineTo((tip.X - ux * s - px * s * 0.5f) * PixelScale, (tip.Y - uy * s - py * s * 0.5f) * PixelScale);
                path.Close();
                if (fill.Kind != FillKind.None)
                    _canvas.DrawPath(path, _paintCache.GetFillPaint(fill));
                _canvas.DrawPath(path, _paintCache.GetStrokePaint(stroke));
                break;
        }
    }

    private void DrawErdMarker(
        MermaidPoint tip,
        float ux, float uy, float px, float py, float s,
        ArrowHeadType type, StrokeStyle stroke)
    {
        var paint = _paintCache.GetStrokePaint(stroke);
        float hs = s * 0.5f;

        // Perpendicular bar at tip
        _canvas.DrawLine(
            (tip.X + px * hs) * PixelScale, (tip.Y + py * hs) * PixelScale,
            (tip.X - px * hs) * PixelScale, (tip.Y - py * hs) * PixelScale,
            paint);

        if (type is ArrowHeadType.ErdMany or ArrowHeadType.ErdZeroOrMany or ArrowHeadType.ErdOneOrMany)
        {
            // Two diverging lines from behind tip
            float bx = tip.X - ux * s;
            float by = tip.Y - uy * s;
            _canvas.DrawLine(tip.X * PixelScale, tip.Y * PixelScale, (bx + px * hs) * PixelScale, (by + py * hs) * PixelScale, paint);
            _canvas.DrawLine(tip.X * PixelScale, tip.Y * PixelScale, (bx - px * hs) * PixelScale, (by - py * hs) * PixelScale, paint);
        }

        if (type is ArrowHeadType.ErdZeroOrOne or ArrowHeadType.ErdZeroOrMany)
        {
            // Small circle for "zero"
            float r = s * 0.25f;
            float cx = (tip.X - ux * (s + r)) * PixelScale;
            float cy = (tip.Y - uy * (s + r)) * PixelScale;
            _canvas.DrawCircle(cx, cy, r, paint);
        }
    }

    // ── Text ────────────────────────────────────────────────────────────────

    /// <inheritdoc/>
    public void DrawText(string text, MermaidPoint position, TextStyle style)
    {
        if (string.IsNullOrEmpty(text)) return;

        var font  = _fontCache.GetFont(style.FontFamily, style.FontSize * PixelScale, style.Bold, style.Italic);
        var paint = _paintCache.GetTextPaint(style);

        float x = position.X * PixelScale;
        float y = position.Y * PixelScale;

        // Adjust y for vertical centering (ascent is negative in SkiaSharp)
        font.GetFontMetrics(out var metrics);
        float textHeight = metrics.Descent - metrics.Ascent;
        y += textHeight / 2 - metrics.Descent;

        // Apply text anchor
        if (style.Anchor != TextAnchor.Start)
        {
            float textWidth = font.MeasureText(text);
            x = style.Anchor == TextAnchor.Middle ? x - textWidth / 2
                                                   : x - textWidth;
        }

        _canvas.DrawText(text, x, y, font, paint);
    }

    /// <inheritdoc/>
    public MermaidSize MeasureText(string text, TextStyle style)
    {
        if (string.IsNullOrEmpty(text)) return MermaidSize.Zero;
        var font = _fontCache.GetFont(style.FontFamily, style.FontSize * PixelScale, style.Bold, style.Italic);
        font.GetFontMetrics(out var metrics);
        float w = font.MeasureText(text) / PixelScale;
        float h = (metrics.Descent - metrics.Ascent + Math.Max(0, metrics.Leading)) / PixelScale;
        return new MermaidSize(w, h);
    }

    // ── Images ──────────────────────────────────────────────────────────────

    /// <inheritdoc/>
    public void DrawImage(ReadOnlySpan<byte> imageBytes, MermaidRect destination)
    {
        using var data   = SKData.CreateCopy(imageBytes);
        using var bitmap = SKBitmap.Decode(data);
        if (bitmap is null) return;
        _canvas.DrawBitmap(bitmap, ToSKRect(destination));
    }

    // ── Utility ─────────────────────────────────────────────────────────────

    /// <inheritdoc/>
    public void Clear(MermaidColor color)
        => _canvas.Clear(ColorConverter.ToSKColor(color));

    // ── Private helpers ──────────────────────────────────────────────────────

    private SKRect ToSKRect(MermaidRect r)
        => new(r.X * PixelScale, r.Y * PixelScale, r.Right * PixelScale, r.Bottom * PixelScale);

    private SKPath BuildPolylinePath(IReadOnlyList<MermaidPoint> points, bool closed)
    {
        var path = new SKPath();
        path.MoveTo(points[0].X * PixelScale, points[0].Y * PixelScale);
        for (int i = 1; i < points.Count; i++)
            path.LineTo(points[i].X * PixelScale, points[i].Y * PixelScale);
        if (closed) path.Close();
        return path;
    }

    private SKPath BuildSKPath(RenderPath renderPath)
    {
        var path = new SKPath();
        foreach (var cmd in renderPath.Commands)
        {
            switch (cmd.Type)
            {
                case PathCommandType.MoveTo:
                    path.MoveTo(cmd.Args[0] * PixelScale, cmd.Args[1] * PixelScale);
                    break;
                case PathCommandType.LineTo:
                    path.LineTo(cmd.Args[0] * PixelScale, cmd.Args[1] * PixelScale);
                    break;
                case PathCommandType.CubicTo:
                    path.CubicTo(
                        cmd.Args[0] * PixelScale, cmd.Args[1] * PixelScale,
                        cmd.Args[2] * PixelScale, cmd.Args[3] * PixelScale,
                        cmd.Args[4] * PixelScale, cmd.Args[5] * PixelScale);
                    break;
                case PathCommandType.QuadTo:
                    path.QuadTo(
                        cmd.Args[0] * PixelScale, cmd.Args[1] * PixelScale,
                        cmd.Args[2] * PixelScale, cmd.Args[3] * PixelScale);
                    break;
                case PathCommandType.Close:
                    path.Close();
                    break;
            }
        }
        return path;
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _paintCache.Dispose();
    }
}
