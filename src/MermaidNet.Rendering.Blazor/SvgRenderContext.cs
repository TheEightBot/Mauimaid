using System.Text;
using MermaidNet.Core.Common;
using MermaidNet.Core.Rendering;

namespace MermaidNet.Rendering.Blazor;

/// <summary>
/// <see cref="IRenderContext"/> implementation that builds an SVG document string.
/// Invoke <see cref="ToSvgString"/> after rendering to get the full SVG markup.
/// </summary>
public sealed class SvgRenderContext : IRenderContext
{
    private readonly StringBuilder _sb = new();
    private readonly SvgIdGenerator _ids = new();
    private readonly Stack<string> _groupStack = new();
    private MermaidColor _background = MermaidColor.Transparent;

    // ── Viewport ─────────────────────────────────────────────────────────────

    /// <inheritdoc/>
    public float Width  { get; }

    /// <inheritdoc/>
    public float Height { get; }

    public SvgRenderContext(float width, float height)
    {
        Width  = width;
        Height = height;
    }

    // ── Transform ────────────────────────────────────────────────────────────

    /// <inheritdoc/>
    public void Save()    => OpenGroup();

    /// <inheritdoc/>
    public void Restore() => CloseGroup();

    /// <inheritdoc/>
    public void Translate(float dx, float dy)
        => OpenGroup($"translate({F(dx)},{F(dy)})");

    /// <inheritdoc/>
    public void Scale(float sx, float sy)
        => OpenGroup($"scale({F(sx)},{F(sy)})");

    /// <inheritdoc/>
    public void Rotate(float radians)
        => OpenGroup($"rotate({F(radians * 180f / MathF.PI)})");

    // ── Clipping ─────────────────────────────────────────────────────────────

    /// <inheritdoc/>
    public void ClipRect(MermaidRect rect)
    {
        var id = _ids.Next();
        _sb.Append($"<defs><clipPath id=\"{id}\"><rect x=\"{F(rect.X)}\" y=\"{F(rect.Y)}\" width=\"{F(rect.Width)}\" height=\"{F(rect.Height)}\"/></clipPath></defs>");
        OpenGroup(null, $"clip-path=\"url(#{id})\"");
    }

    // ── Primitives ────────────────────────────────────────────────────────────

    /// <inheritdoc/>
    public void DrawRect(MermaidRect rect, FillStyle fill, StrokeStyle? stroke = null)
        => _sb.Append($"<rect x=\"{F(rect.X)}\" y=\"{F(rect.Y)}\" width=\"{F(rect.Width)}\" height=\"{F(rect.Height)}\" style=\"{SvgStyleBuilder.Build(fill, stroke)}\"/>");

    /// <inheritdoc/>
    public void DrawRoundRect(MermaidRect rect, float radiusX, float radiusY, FillStyle fill, StrokeStyle? stroke = null)
        => _sb.Append($"<rect x=\"{F(rect.X)}\" y=\"{F(rect.Y)}\" width=\"{F(rect.Width)}\" height=\"{F(rect.Height)}\" rx=\"{F(radiusX)}\" ry=\"{F(radiusY)}\" style=\"{SvgStyleBuilder.Build(fill, stroke)}\"/>");

    /// <inheritdoc/>
    public void DrawEllipse(MermaidPoint center, float radiusX, float radiusY, FillStyle fill, StrokeStyle? stroke = null)
        => _sb.Append($"<ellipse cx=\"{F(center.X)}\" cy=\"{F(center.Y)}\" rx=\"{F(radiusX)}\" ry=\"{F(radiusY)}\" style=\"{SvgStyleBuilder.Build(fill, stroke)}\"/>");

    /// <inheritdoc/>
    public void DrawLine(MermaidPoint from, MermaidPoint to, StrokeStyle stroke)
        => _sb.Append($"<line x1=\"{F(from.X)}\" y1=\"{F(from.Y)}\" x2=\"{F(to.X)}\" y2=\"{F(to.Y)}\" style=\"{SvgStyleBuilder.Build(stroke)}\"/>");

    /// <inheritdoc/>
    public void DrawPolyline(IReadOnlyList<MermaidPoint> points, StrokeStyle stroke)
    {
        if (points.Count < 2) return;
        var pts = PointsString(points);
        _sb.Append($"<polyline points=\"{pts}\" style=\"{SvgStyleBuilder.Build(FillStyle.None, stroke)}\"/>");
    }

    /// <inheritdoc/>
    public void DrawPolygon(IReadOnlyList<MermaidPoint> points, FillStyle fill, StrokeStyle? stroke = null)
    {
        if (points.Count < 2) return;
        var pts = PointsString(points);
        _sb.Append($"<polygon points=\"{pts}\" style=\"{SvgStyleBuilder.Build(fill, stroke)}\"/>");
    }

    /// <inheritdoc/>
    public void DrawBezier(MermaidPoint p0, MermaidPoint p1, MermaidPoint p2, MermaidPoint p3, StrokeStyle stroke)
        => _sb.Append($"<path d=\"M{F(p0.X)},{F(p0.Y)} C{F(p1.X)},{F(p1.Y)} {F(p2.X)},{F(p2.Y)} {F(p3.X)},{F(p3.Y)}\" style=\"{SvgStyleBuilder.Build(FillStyle.None, stroke)}\"/>");

    /// <inheritdoc/>
    public void DrawPath(RenderPath path, FillStyle fill, StrokeStyle? stroke = null)
    {
        var d = BuildPathData(path);
        _sb.Append($"<path d=\"{d}\" style=\"{SvgStyleBuilder.Build(fill, stroke)}\"/>");
    }

    // ── Arrow Heads ───────────────────────────────────────────────────────────

    /// <inheritdoc/>
    public void DrawArrowHead(
        MermaidPoint from, MermaidPoint tip,
        ArrowHeadType type,
        FillStyle fill, StrokeStyle stroke,
        float size = 8f)
    {
        if (type == ArrowHeadType.None) return;

        float dx = tip.X - from.X;
        float dy = tip.Y - from.Y;
        float len = MathF.Sqrt(dx * dx + dy * dy);
        if (len < 0.001f) return;

        float ux = dx / len, uy = dy / len;
        float px = -uy,      py =  ux;

        switch (type)
        {
            case ArrowHeadType.OpenArrow:
                {
                    float bx1 = tip.X - ux * size + px * size * 0.5f;
                    float by1 = tip.Y - uy * size + py * size * 0.5f;
                    float bx2 = tip.X - ux * size - px * size * 0.5f;
                    float by2 = tip.Y - uy * size - py * size * 0.5f;
                    _sb.Append($"<polyline points=\"{F(bx1)},{F(by1)} {F(tip.X)},{F(tip.Y)} {F(bx2)},{F(by2)}\" style=\"{SvgStyleBuilder.Build(FillStyle.None, stroke)}\"/>");
                }
                break;

            case ArrowHeadType.Diamond:
            case ArrowHeadType.OpenDiamond:
                {
                    float mid = size * 0.8f;
                    var pts = $"{F(tip.X)},{F(tip.Y)} {F(tip.X-ux*mid+px*mid*0.5f)},{F(tip.Y-uy*mid+py*mid*0.5f)} {F(tip.X-ux*size)},{F(tip.Y-uy*size)} {F(tip.X-ux*mid-px*mid*0.5f)},{F(tip.Y-uy*mid-py*mid*0.5f)}";
                    var diamondFill = type == ArrowHeadType.Diamond ? fill : FillStyle.None;
                    _sb.Append($"<polygon points=\"{pts}\" style=\"{SvgStyleBuilder.Build(diamondFill, stroke)}\"/>");
                }
                break;

            case ArrowHeadType.Circle:
            case ArrowHeadType.OpenCircle:
                {
                    float r   = size * 0.4f;
                    float cx  = tip.X - ux * r;
                    float cy  = tip.Y - uy * r;
                    var circleFill = type == ArrowHeadType.Circle ? fill : FillStyle.None;
                    _sb.Append($"<circle cx=\"{F(cx)}\" cy=\"{F(cy)}\" r=\"{F(r)}\" style=\"{SvgStyleBuilder.Build(circleFill, stroke)}\"/>");
                }
                break;

            default: // Arrow — filled triangle
                {
                    float bx1 = tip.X - ux * size + px * size * 0.5f;
                    float by1 = tip.Y - uy * size + py * size * 0.5f;
                    float bx2 = tip.X - ux * size - px * size * 0.5f;
                    float by2 = tip.Y - uy * size - py * size * 0.5f;
                    _sb.Append($"<polygon points=\"{F(tip.X)},{F(tip.Y)} {F(bx1)},{F(by1)} {F(bx2)},{F(by2)}\" style=\"{SvgStyleBuilder.Build(fill, stroke)}\"/>");
                }
                break;
        }
    }

    // ── Text ─────────────────────────────────────────────────────────────────

    /// <inheritdoc/>
    public void DrawText(string text, MermaidPoint position, TextStyle style)
    {
        if (string.IsNullOrEmpty(text)) return;
        var escaped = System.Security.SecurityElement.Escape(text) ?? text;
        _sb.Append($"<text x=\"{F(position.X)}\" y=\"{F(position.Y)}\" dominant-baseline=\"middle\" style=\"{SvgStyleBuilder.Build(style)}\">{escaped}</text>");
    }

    /// <inheritdoc/>
    public MermaidSize MeasureText(string text, TextStyle style)
    {
        if (string.IsNullOrEmpty(text)) return MermaidSize.Zero;
        // Heuristic: average character width ≈ 60% of font size
        float w = text.Length * style.FontSize * 0.6f;
        float h = style.FontSize * 1.2f;
        return new MermaidSize(w, h);
    }

    // ── Images ───────────────────────────────────────────────────────────────

    /// <inheritdoc/>
    public void DrawImage(ReadOnlySpan<byte> imageBytes, MermaidRect destination)
    {
        var base64 = Convert.ToBase64String(imageBytes);
        _sb.Append($"<image href=\"data:image/png;base64,{base64}\" x=\"{F(destination.X)}\" y=\"{F(destination.Y)}\" width=\"{F(destination.Width)}\" height=\"{F(destination.Height)}\"/>");
    }

    // ── Utility ───────────────────────────────────────────────────────────────

    /// <inheritdoc/>
    public void Clear(MermaidColor color) => _background = color;

    /// <summary>
    /// Returns the completed SVG document as a string.
    /// Wraps all accumulated elements in an <c>&lt;svg&gt;</c> root.
    /// </summary>
    public string ToSvgString()
    {
        // Close any unclosed groups
        while (_groupStack.Count > 0) { _sb.Append("</g>"); _groupStack.Pop(); }

        var bgAttr = _background.A > 0
            ? $" style=\"background:{SvgColorCss(_background)}\""
            : "";

        return $"<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 {F(Width)} {F(Height)}\" width=\"{F(Width)}\" height=\"{F(Height)}\"{bgAttr}>{_sb}</svg>";
    }

    // ── Private helpers ───────────────────────────────────────────────────────

    private void OpenGroup(string? transform = null, string? extra = null)
    {
        var id = _ids.Next();
        var tf = transform is not null ? $" transform=\"{transform}\"" : "";
        var ex = extra is not null ? $" {extra}" : "";
        _sb.Append($"<g id=\"{id}\"{tf}{ex}>");
        _groupStack.Push(id);
    }

    private void CloseGroup()
    {
        if (_groupStack.Count > 0)
        {
            _sb.Append("</g>");
            _groupStack.Pop();
        }
    }

    private static string PointsString(IReadOnlyList<MermaidPoint> points)
        => string.Join(" ", points.Select(p => $"{F(p.X)},{F(p.Y)}"));

    private static string BuildPathData(RenderPath path)
    {
        var sb = new StringBuilder();
        foreach (var cmd in path.Commands)
        {
            switch (cmd.Type)
            {
                case PathCommandType.MoveTo:
                    sb.Append($"M{F(cmd.Args[0])},{F(cmd.Args[1])} ");
                    break;
                case PathCommandType.LineTo:
                    sb.Append($"L{F(cmd.Args[0])},{F(cmd.Args[1])} ");
                    break;
                case PathCommandType.CubicTo:
                    sb.Append($"C{F(cmd.Args[0])},{F(cmd.Args[1])} {F(cmd.Args[2])},{F(cmd.Args[3])} {F(cmd.Args[4])},{F(cmd.Args[5])} ");
                    break;
                case PathCommandType.QuadTo:
                    sb.Append($"Q{F(cmd.Args[0])},{F(cmd.Args[1])} {F(cmd.Args[2])},{F(cmd.Args[3])} ");
                    break;
                case PathCommandType.Close:
                    sb.Append("Z ");
                    break;
            }
        }
        return sb.ToString().TrimEnd();
    }

    private static string F(float v) => v.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);

    private static string SvgColorCss(MermaidColor c) =>
        c.A < 1f
            ? $"rgba({(int)(c.R*255)},{(int)(c.G*255)},{(int)(c.B*255)},{c.A:F3})"
            : $"#{(int)(c.R*255):X2}{(int)(c.G*255):X2}{(int)(c.B*255):X2}";
}
