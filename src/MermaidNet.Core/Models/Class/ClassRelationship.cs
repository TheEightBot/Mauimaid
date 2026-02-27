namespace MermaidNet.Core.Models.Class;

/// <summary>A relationship between two classes in a class diagram.</summary>
public sealed class ClassRelationship
{
    public string FromId { get; set; } = string.Empty;
    public string ToId { get; set; } = string.Empty;
    public ClassRelationshipType RelationshipType { get; set; }
    public string? SourceMultiplicity { get; set; }
    public string? TargetMultiplicity { get; set; }
    public string? Label { get; set; }
    public bool IsReverse { get; set; }
}
