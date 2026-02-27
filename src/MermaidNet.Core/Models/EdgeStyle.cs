using MermaidNet.Core.Common;

namespace MermaidNet.Core.Models;

/// <summary>
/// Visual style overrides for an edge / link.
/// A <see langword="null"/> value means "use the theme default".
/// </summary>
public sealed class EdgeStyle
{
    /// <summary>Stroke color of the edge line.</summary>
    public MermaidColor? Stroke { get; set; }

    /// <summary>Stroke width in logical pixels.</summary>
    public float? StrokeWidth { get; set; }

    /// <summary>CSS-like stroke-dasharray value (e.g. <c>"5,5"</c>).</summary>
    public string? StrokeDashArray { get; set; }

    /// <summary>Fill color for arrow heads.</summary>
    public MermaidColor? Fill { get; set; }

    /// <summary>
    /// Additional raw CSS key-value pairs not explicitly modelled above.
    /// </summary>
    public Dictionary<string, string> Extra { get; } = [];
}
