namespace MermaidNet.Core.Models.C4;

/// <summary>A relationship between C4 elements.</summary>
public sealed class C4Relationship
{
    public string FromId { get; set; } = string.Empty;
    public string ToId { get; set; } = string.Empty;
    public string? Label { get; set; }
    public string? Technology { get; set; }
    public string? Description { get; set; }
    public bool IsBidirectional { get; set; }
}
