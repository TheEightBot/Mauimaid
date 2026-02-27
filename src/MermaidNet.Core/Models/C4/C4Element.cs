namespace MermaidNet.Core.Models.C4;

/// <summary>An element (box) in a C4 diagram.</summary>
public sealed class C4Element
{
    public string Id { get; set; } = string.Empty;
    public string? Label { get; set; }
    public string? Technology { get; set; }
    public string? Description { get; set; }
    public C4ElementType ElementType { get; set; }
    public string? ParentId { get; set; }
}
