using MermaidNet.Core.Models;

namespace MermaidNet.Core.Models.Requirement;

/// <summary>Model produced by parsing a requirementDiagram.</summary>
public sealed class RequirementDiagram : DiagramModel
{
    public override DiagramType Type => DiagramType.RequirementDiagram;
    public Dictionary<string, RequirementModel> Requirements { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, string> Elements { get; } = new(StringComparer.Ordinal);
    public List<RequirementRelationship> Relationships { get; } = [];
}
