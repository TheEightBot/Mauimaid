using MermaidNet.Core.Common;

namespace MermaidNet.Core.Layout;

/// <summary>
/// The result produced by an <see cref="ILayoutEngine"/> run.
/// Contains the computed positions for every node and the routed paths for every edge.
/// </summary>
public sealed class DiagramLayout
{
    /// <summary>Computed node positions, keyed by node identifier.</summary>
    public Dictionary<string, NodeLayout> Nodes { get; } = new(StringComparer.Ordinal);

    /// <summary>
    /// Computed edge paths in the same order as the input edges.
    /// </summary>
    public List<EdgeLayout> Edges { get; } = [];

    /// <summary>
    /// Total bounding rectangle that encloses all laid-out content.
    /// Renderers use this to auto-size the drawing surface.
    /// </summary>
    public MermaidRect ContentBounds { get; set; }

    /// <summary>
    /// Suggested viewport size (content bounds + padding).
    /// </summary>
    public MermaidSize ViewportSize { get; set; }

    /// <summary>Gets the <see cref="NodeLayout"/> for the specified node id, or <see langword="null"/>.</summary>
    public NodeLayout? GetNode(string id) => Nodes.TryGetValue(id, out var n) ? n : null;
}
