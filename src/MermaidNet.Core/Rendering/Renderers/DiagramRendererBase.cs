using MermaidNet.Core.Common;
using MermaidNet.Core.Layout;
using MermaidNet.Core.Models;

namespace MermaidNet.Core.Rendering.Renderers;

/// <summary>
/// Abstract base class for <see cref="IDiagramRenderer"/> implementations.
/// Provides common drawing helpers shared across all diagram renderers.
/// </summary>
public abstract class DiagramRendererBase : IDiagramRenderer
{
    /// <inheritdoc/>
    public abstract DiagramType DiagramType { get; }

    /// <inheritdoc/>
    public abstract ValueTask<DiagramLayout> RenderAsync(
        DiagramModel       diagram,
        IRenderContext     context,
        RenderOptions      options,
        CancellationToken  cancellationToken = default);

    // ── Protected drawing helpers ────────────────────────────────────────────

    /// <summary>Draws a rectangular node box with the given fill and stroke.</summary>
    protected static void DrawNodeBox(
        IRenderContext context,
        MermaidRect    bounds,
        float          cornerRadius,
        FillStyle      fill,
        StrokeStyle    stroke)
    {
        if (cornerRadius > 0)
            context.DrawRoundRect(bounds, cornerRadius, cornerRadius, fill, stroke);
        else
            context.DrawRect(bounds, fill, stroke);
    }

    /// <summary>Draws a text label centred in the given bounds.</summary>
    protected static void DrawLabel(
        IRenderContext context,
        string         text,
        MermaidRect    bounds,
        TextStyle      style)
    {
        if (string.IsNullOrEmpty(text)) return;
        var center = bounds.Center;
        context.DrawText(text, center, style);
    }

    /// <summary>
    /// Draws a polyline edge and its label using the given <see cref="EdgeLayout"/>.
    /// </summary>
    protected static void DrawEdge(
        IRenderContext context,
        EdgeLayout     edge,
        StrokeStyle    stroke,
        TextStyle?     labelStyle = null)
    {
        if (edge.Points.Count < 2) return;

        if (edge.IsBezier && edge.Points.Count >= 4)
            context.DrawBezier(edge.Points[0], edge.Points[1], edge.Points[2], edge.Points[3], stroke);
        else
            context.DrawPolyline(edge.Points, stroke);

        if (edge.LabelPosition.HasValue && labelStyle != null &&
            !string.IsNullOrEmpty(edge.EdgeId))
            context.DrawText(edge.EdgeId, edge.LabelPosition.Value, labelStyle);
    }

    /// <summary>Resolves a default fill style from the given theme.</summary>
    protected static FillStyle DefaultFill(ThemeVariables theme) =>
        new() { Kind = FillKind.Solid, Color = theme.MainBkg };

    /// <summary>Resolves a default stroke style from the given theme.</summary>
    protected static StrokeStyle DefaultStroke(ThemeVariables theme) =>
        new() { Color = theme.PrimaryBorderColor, Width = theme.LineWidth };

    /// <summary>Resolves a default text style from the given theme.</summary>
    protected static TextStyle DefaultText(ThemeVariables theme) =>
        new()
        {
            Color      = theme.PrimaryTextColor,
            FontSize   = theme.FontSize,
            FontFamily = ParseFirstFontFamily(theme.FontFamily),
        };

    /// <summary>Resolves theme variables from <see cref="RenderOptions"/>, applying any override.</summary>
    protected static ThemeVariables ResolveTheme(RenderOptions options) =>
        options.ThemeOverride ?? ThemeManager.GetTheme(options.Theme);

    /// <summary>Extracts the first usable family name from a CSS font-family stack.</summary>
    private static string ParseFirstFontFamily(string fontFamily)
    {
        if (string.IsNullOrWhiteSpace(fontFamily)) return "sans-serif";
        foreach (var part in fontFamily.Split(','))
        {
            var name = part.Trim().Trim('"', '\'').Trim();
            if (!string.IsNullOrEmpty(name)) return name;
        }
        return "sans-serif";
    }
}
