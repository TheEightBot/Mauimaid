using MermaidNet.Core.Models;

namespace MermaidNet.Core.Models.Sankey;

/// <summary>Model produced by parsing a sankey-beta diagram.</summary>
public sealed class SankeyDiagram : DiagramModel
{
    public override DiagramType Type => DiagramType.Sankey;
    public Dictionary<string, SankeyNode> Nodes { get; } = new(StringComparer.OrdinalIgnoreCase);
    public List<SankeyLink> Links { get; } = [];
}
