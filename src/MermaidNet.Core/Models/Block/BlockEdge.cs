using MermaidNet.Core.Rendering;

namespace MermaidNet.Core.Models.Block;

/// <summary>An edge between block elements.</summary>
public sealed class BlockEdge
{
    public string SourceId { get; set; } = string.Empty;
    public string TargetId { get; set; } = string.Empty;
    public string? Label { get; set; }
    public ArrowHeadType SourceArrow { get; set; } = ArrowHeadType.None;
    public ArrowHeadType TargetArrow { get; set; } = ArrowHeadType.Arrow;
}
