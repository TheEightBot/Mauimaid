using MermaidNet.Core.Models;

namespace MermaidNet.Core.Models.Block;

/// <summary>A block or container in a block diagram.</summary>
public sealed class BlockElement
{
    public string Id { get; set; } = string.Empty;
    public string? Label { get; set; }
    public BlockElementType ElementType { get; set; }
    public NodeShape Shape { get; set; } = NodeShape.Rectangle;
    public int WidthSpan { get; set; } = 1;
    public List<BlockElement> Children { get; } = [];
}
