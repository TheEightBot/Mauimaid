using MermaidNet.Core.Common;

namespace MermaidNet.Core.Models;

/// <summary>
/// Inline style overrides that can be applied to a node via the Mermaid <c>style</c> directive.
/// A <see langword="null"/> value means "use the theme default".
/// </summary>
public sealed class NodeStyle
{
    /// <summary>Background fill color.</summary>
    public MermaidColor? Fill { get; set; }

    /// <summary>Border stroke color.</summary>
    public MermaidColor? Stroke { get; set; }

    /// <summary>Border stroke width in logical pixels.</summary>
    public float? StrokeWidth { get; set; }

    /// <summary>Text color.</summary>
    public MermaidColor? Color { get; set; }

    /// <summary>CSS-like stroke-dasharray value (e.g. <c>"5,5"</c>).</summary>
    public string? StrokeDashArray { get; set; }

    /// <summary>Font family override.</summary>
    public string? FontFamily { get; set; }

    /// <summary>Font size override in points.</summary>
    public float? FontSize { get; set; }

    /// <summary>
    /// Additional raw CSS key-value pairs not explicitly modelled above.
    /// </summary>
    public Dictionary<string, string> Extra { get; } = [];
}
