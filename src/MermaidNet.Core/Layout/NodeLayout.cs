using MermaidNet.Core.Common;

namespace MermaidNet.Core.Layout;

/// <summary>
/// Computed position and size for a single node after layout.
/// </summary>
public sealed class NodeLayout
{
    /// <summary>The node identifier this layout entry belongs to.</summary>
    public string NodeId { get; set; } = string.Empty;

    /// <summary>Bounding rectangle of the node in diagram coordinates.</summary>
    public MermaidRect Bounds { get; set; }

    /// <summary>Computed Bézier control point for the label (centre of the node by default).</summary>
    public MermaidPoint LabelPosition { get; set; }

    /// <summary>Layout rank / layer index in hierarchical layouts (Sugiyama).</summary>
    public int Layer { get; set; }

    /// <summary>Position within the layer (used for ordering).</summary>
    public int Order { get; set; }
}
