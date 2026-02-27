using MermaidNet.Core.Common;
using MermaidNet.Core.Rendering;

namespace MermaidNet.Rendering.Blazor;

/// <summary>
/// Converts <see cref="StrokeStyle"/>, <see cref="FillStyle"/>, and <see cref="TextStyle"/>
/// instances into CSS <c>style=""</c> attribute strings for SVG elements.
/// </summary>
public static class SvgStyleBuilder
{
    /// <summary>Builds a combined SVG style string for fill + stroke.</summary>
    public static string Build(FillStyle fill, StrokeStyle? stroke = null)
    {
        var sb = new System.Text.StringBuilder();
        AppendFill(sb, fill);
        if (stroke is not null) AppendStroke(sb, stroke);
        return sb.ToString();
    }

    /// <summary>Builds a combined SVG style string for stroke only.</summary>
    public static string Build(StrokeStyle stroke)
    {
        var sb = new System.Text.StringBuilder();
        AppendStroke(sb, stroke);
        return sb.ToString();
    }

    /// <summary>Builds an SVG style string for text rendering.</summary>
    public static string Build(TextStyle text)
    {
        var sb = new System.Text.StringBuilder();
        sb.Append($"fill:{ToCss(text.Color)};");
        sb.Append($"font-size:{text.FontSize:F1}px;");
        if (!string.IsNullOrEmpty(text.FontFamily))
            sb.Append($"font-family:{text.FontFamily};");
        if (text.Bold)   sb.Append("font-weight:bold;");
        if (text.Italic) sb.Append("font-style:italic;");
        sb.Append(text.Anchor switch
        {
            TextAnchor.Start  => "text-anchor:start;",
            TextAnchor.End    => "text-anchor:end;",
            _                 => "text-anchor:middle;",
        });
        return sb.ToString();
    }

    private static void AppendFill(System.Text.StringBuilder sb, FillStyle fill)
    {
        sb.Append(fill.Kind == FillKind.None
            ? "fill:none;"
            : $"fill:{ToCss(fill.Color)};");
    }

    private static void AppendStroke(System.Text.StringBuilder sb, StrokeStyle stroke)
    {
        sb.Append($"stroke:{ToCss(stroke.Color)};");
        sb.Append($"stroke-width:{stroke.Width:F1}px;");
        if (stroke.DashPattern is { Length: > 0 })
        {
            var pattern = string.Join(",", stroke.DashPattern.Select(d => d.ToString("F1")));
            sb.Append($"stroke-dasharray:{pattern};");
        }
    }

    private static string ToCss(MermaidColor c)
        => c.A < 1f
            ? $"rgba({(int)(c.R*255)},{(int)(c.G*255)},{(int)(c.B*255)},{c.A:F3})"
            : $"#{(int)(c.R*255):X2}{(int)(c.G*255):X2}{(int)(c.B*255):X2}";
}
