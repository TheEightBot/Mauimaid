using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Flowchart;

namespace MermaidNet.Core.Layout.Engines;

/// <summary>Sugiyama-based layout for flowchart diagrams.</summary>
internal sealed class FlowchartLayoutEngine : SugiyamaLayoutEngine
{
    public override IReadOnlyList<DiagramType> SupportedTypes { get; } =
        [DiagramType.Flowchart];

    protected override LayoutGraph BuildGraph(DiagramModel diagram)
    {
        var g   = new LayoutGraph();
        var fc  = (FlowchartDiagram)diagram;

        foreach (var node in fc.Nodes.Values) g.AddNode(node.Id);
        foreach (var edge in fc.Edges)        g.AddEdge(edge.SourceId, edge.TargetId);
        return g;
    }
}
