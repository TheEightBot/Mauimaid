using MermaidNet.Core.Models;

namespace MermaidNet.Core.Models.Flowchart;

/// <summary>Model produced by parsing a flowchart / graph diagram.</summary>
public sealed class FlowchartDiagram : DiagramModel
{
    public override DiagramType Type => DiagramType.Flowchart;
    public FlowchartDirection Direction { get; set; } = FlowchartDirection.TopDown;
    public Dictionary<string, FlowchartNode> Nodes { get; } = new(StringComparer.Ordinal);
    public List<FlowchartEdge> Edges { get; } = [];
    public Dictionary<string, FlowchartSubgraph> Subgraphs { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, NodeStyle> ClassDefs { get; } = new(StringComparer.OrdinalIgnoreCase);
}
