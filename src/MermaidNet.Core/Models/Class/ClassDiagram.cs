using MermaidNet.Core.Models;

namespace MermaidNet.Core.Models.Class;

/// <summary>Model produced by parsing a classDiagram.</summary>
public sealed class ClassDiagram : DiagramModel
{
    public override DiagramType Type => DiagramType.ClassDiagram;
    public Dictionary<string, ClassModel> Classes { get; } = new(StringComparer.Ordinal);
    public List<ClassRelationship> Relationships { get; } = [];
    public Dictionary<string, List<string>> Namespaces { get; } = new(StringComparer.Ordinal);
}
