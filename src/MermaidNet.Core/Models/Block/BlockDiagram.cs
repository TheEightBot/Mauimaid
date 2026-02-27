using MermaidNet.Core.Models;

namespace MermaidNet.Core.Models.Block;

/// <summary>Model produced by parsing a block-beta diagram.</summary>
public sealed class BlockDiagram : DiagramModel
{
    public override DiagramType Type => DiagramType.BlockDiagram;
    public int Columns { get; set; } = 1;
    public List<BlockElement> Elements { get; } = [];
    public List<BlockEdge> Edges { get; } = [];
}
