namespace MermaidNet.Core.Models.Architecture;

/// <summary>A logical group (boundary) containing services in an architecture diagram.</summary>
public sealed class ArchitectureGroup
{
    public string Id { get; set; } = string.Empty;
    public string? Label { get; set; }
    public string? Icon { get; set; }
    public string? ParentGroupId { get; set; }
}
