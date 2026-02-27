using MermaidNet.Core.Rendering;

namespace MermaidNet.Core.Models;

/// <summary>
/// Represents a directed or undirected edge (link) between two nodes.
/// </summary>
public class EdgeModel
{
    /// <summary>Optional identifier for the edge (used in <c>linkStyle</c> directives).</summary>
    public string? Id { get; set; }

    /// <summary>Id of the source node.</summary>
    public string SourceId { get; set; } = string.Empty;

    /// <summary>Id of the target node.</summary>
    public string TargetId { get; set; } = string.Empty;

    /// <summary>Label displayed along the edge.</summary>
    public string? Label { get; set; }

    /// <summary>Directional semantics of the edge.</summary>
    public EdgeType EdgeType { get; set; } = EdgeType.Directed;

    /// <summary>Arrow-head style at the source end.</summary>
    public ArrowHeadType SourceArrow { get; set; } = ArrowHeadType.None;

    /// <summary>Arrow-head style at the target end.</summary>
    public ArrowHeadType TargetArrow { get; set; } = ArrowHeadType.Arrow;

    /// <summary>Line / stroke style for this edge.</summary>
    public StrokeKind StrokeKind { get; set; } = StrokeKind.Solid;

    /// <summary>Inline style overrides.</summary>
    public EdgeStyle? Style { get; set; }

    /// <summary>
    /// Explicit waypoints that force the edge to route through specific coordinates.
    /// Layout engines will honour these when provided.
    /// </summary>
    public List<Common.MermaidPoint> Waypoints { get; } = [];
}
