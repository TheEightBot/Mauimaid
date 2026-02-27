using MermaidNet.Core.Rendering;

namespace MermaidNet.Core.Models.Architecture;

/// <summary>An edge between services in an architecture diagram.</summary>
public sealed class ArchitectureEdge
{
    public string SourceId { get; set; } = string.Empty;
    public string TargetId { get; set; } = string.Empty;
    public string? Label { get; set; }
    public ArrowHeadType SourceArrow { get; set; } = ArrowHeadType.None;
    public ArrowHeadType TargetArrow { get; set; } = ArrowHeadType.Arrow;
}
