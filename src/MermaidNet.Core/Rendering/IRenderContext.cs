using MermaidNet.Core.Common;

namespace MermaidNet.Core.Rendering;

/// <summary>
/// Platform-agnostic rendering surface.
/// Implementations wrap either an <c>SKCanvas</c> (MAUI/SkiaSharp) or build an SVG
/// string (Blazor). All coordinates are in logical (CSS/diagram) pixels; platform
/// implementations apply the appropriate DPI scaling.
/// </summary>
public interface IRenderContext
{
    // ── Viewport ────────────────────────────────────────────────────────────

    /// <summary>Total width of the drawing surface in logical pixels.</summary>
    float Width { get; }

    /// <summary>Total height of the drawing surface in logical pixels.</summary>
    float Height { get; }

    // ── Transform ───────────────────────────────────────────────────────────

    /// <summary>Saves the current transform matrix on the stack.</summary>
    void Save();

    /// <summary>Restores the most recently saved transform matrix.</summary>
    void Restore();

    /// <summary>Applies a translation to the current transform.</summary>
    void Translate(float dx, float dy);

    /// <summary>Applies a uniform scale to the current transform.</summary>
    void Scale(float sx, float sy);

    /// <summary>Applies a rotation (in radians) to the current transform.</summary>
    void Rotate(float radians);

    // ── Clipping ────────────────────────────────────────────────────────────

    /// <summary>Intersects the current clip region with the supplied rectangle.</summary>
    void ClipRect(MermaidRect rect);

    // ── Primitives ──────────────────────────────────────────────────────────

    /// <summary>Draws a filled and/or stroked rectangle.</summary>
    void DrawRect(MermaidRect rect, FillStyle fill, StrokeStyle? stroke = null);

    /// <summary>Draws a filled and/or stroked rounded rectangle.</summary>
    void DrawRoundRect(MermaidRect rect, float radiusX, float radiusY, FillStyle fill, StrokeStyle? stroke = null);

    /// <summary>Draws a filled and/or stroked ellipse.</summary>
    void DrawEllipse(MermaidPoint center, float radiusX, float radiusY, FillStyle fill, StrokeStyle? stroke = null);

    /// <summary>Draws a single line segment.</summary>
    void DrawLine(MermaidPoint from, MermaidPoint to, StrokeStyle stroke);

    /// <summary>Draws a polyline (open path through the supplied points).</summary>
    void DrawPolyline(IReadOnlyList<MermaidPoint> points, StrokeStyle stroke);

    /// <summary>Draws a filled and/or stroked polygon (closed path).</summary>
    void DrawPolygon(IReadOnlyList<MermaidPoint> points, FillStyle fill, StrokeStyle? stroke = null);

    /// <summary>Draws a cubic Bézier curve.</summary>
    void DrawBezier(MermaidPoint p0, MermaidPoint p1, MermaidPoint p2, MermaidPoint p3, StrokeStyle stroke);

    /// <summary>Draws a multi-segment path described as a sequence of commands.</summary>
    void DrawPath(RenderPath path, FillStyle fill, StrokeStyle? stroke = null);

    // ── Arrow Heads ──────────────────────────────────────────────────────────

    /// <summary>
    /// Draws an arrow head at <paramref name="tip"/> pointing in the direction from
    /// <paramref name="from"/> to <paramref name="tip"/>.
    /// </summary>
    void DrawArrowHead(MermaidPoint from, MermaidPoint tip, ArrowHeadType type, FillStyle fill, StrokeStyle stroke, float size = 8f);

    // ── Text ────────────────────────────────────────────────────────────────

    /// <summary>Draws a text string at the given anchor point.</summary>
    void DrawText(string text, MermaidPoint position, TextStyle style);

    /// <summary>
    /// Measures the bounding box of the supplied text without rendering it.
    /// Returns <see cref="MermaidSize.Zero"/> when font metrics are unavailable.
    /// </summary>
    MermaidSize MeasureText(string text, TextStyle style);

    // ── Images ──────────────────────────────────────────────────────────────

    /// <summary>
    /// Draws a raster image (PNG/JPEG bytes) into the given destination rectangle.
    /// </summary>
    void DrawImage(ReadOnlySpan<byte> imageBytes, MermaidRect destination);

    // ── Utility ─────────────────────────────────────────────────────────────

    /// <summary>Clears the surface with the given background color.</summary>
    void Clear(MermaidColor color);
}
