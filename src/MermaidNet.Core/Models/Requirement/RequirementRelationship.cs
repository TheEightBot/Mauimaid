namespace MermaidNet.Core.Models.Requirement;

/// <summary>Relationship type between requirements or elements.</summary>
public enum RequirementRelationshipType { Contains, Copies, Derives, Satisfies, Verifies, Refines, Traces }

/// <summary>A relationship edge in a requirement diagram.</summary>
public sealed class RequirementRelationship
{
    public string SourceId { get; set; } = string.Empty;
    public string TargetId { get; set; } = string.Empty;
    public RequirementRelationshipType RelationshipType { get; set; }
}
