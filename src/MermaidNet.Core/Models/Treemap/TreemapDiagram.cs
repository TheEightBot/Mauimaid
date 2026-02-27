using MermaidNet.Core.Models;

namespace MermaidNet.Core.Models.Treemap;

/// <summary>Model produced by parsing a treemap-beta diagram.</summary>
public sealed class TreemapDiagram : DiagramModel
{
    public override DiagramType Type => DiagramType.Treemap;
    public TreemapNode? Root { get; set; }
}
