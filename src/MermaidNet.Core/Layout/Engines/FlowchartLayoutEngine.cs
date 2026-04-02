using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Flowchart;

namespace MermaidNet.Core.Layout.Engines;

/// <summary>Sugiyama-based layout for flowchart diagrams.</summary>
internal sealed class FlowchartLayoutEngine : SugiyamaLayoutEngine
{
    public override IReadOnlyList<DiagramType> SupportedTypes { get; } =
        [DiagramType.Flowchart];

    // Retained across BuildGraph → NodeSize calls so GetNodeLabel can look up labels.
    private FlowchartDiagram? _diagram;

    protected override LayoutGraph BuildGraph(DiagramModel diagram)
    {
        _diagram = (FlowchartDiagram)diagram;
        var g    = new LayoutGraph();

        foreach (var node in _diagram.Nodes.Values) g.AddNode(node.Id);
        foreach (var edge in _diagram.Edges)        g.AddEdge(edge.SourceId, edge.TargetId);
        return g;
    }

    /// <summary>
    /// Returns the display label for a flowchart node (falls back to the node
    /// ID when no explicit label was parsed).
    /// </summary>
    protected override string? GetNodeLabel(string nodeId)
    {
        if (_diagram is null) return null;
        return _diagram.Nodes.TryGetValue(nodeId, out var node)
            ? (node.Label ?? nodeId)
            : null;
    }
}
