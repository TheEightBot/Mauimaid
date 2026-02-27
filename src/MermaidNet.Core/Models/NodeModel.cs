namespace MermaidNet.Core.Models;

/// <summary>
/// Represents a node (vertex) in a node-based diagram such as a flowchart, class diagram, or state diagram.
/// </summary>
public class NodeModel
{
    /// <summary>Unique identifier for the node within the diagram.</summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>Display label shown inside the node. May include HTML entities.</summary>
    public string? Label { get; set; }

    /// <summary>Visual shape of the node.</summary>
    public NodeShape Shape { get; set; } = NodeShape.Rectangle;

    /// <summary>Inline style overrides for this node (set via <c>style</c> or <c>classDef</c>).</summary>
    public NodeStyle? Style { get; set; }

    /// <summary>CSS class names applied to this node via <c>:::className</c> or <c>class</c> directive.</summary>
    public List<string> CssClasses { get; } = [];

    /// <summary>User-defined click / callback target (href or function name).</summary>
    public string? ClickTarget { get; set; }

    /// <summary>Tooltip text surfaced on hover.</summary>
    public string? Tooltip { get; set; }

    /// <summary>Additional diagram-type-specific properties.</summary>
    public Dictionary<string, object?> Metadata { get; } = [];
}
