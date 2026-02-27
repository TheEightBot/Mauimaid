using MermaidNet.Core.Models;

namespace MermaidNet.Core.Models.Er;

/// <summary>Model produced by parsing an erDiagram.</summary>
public sealed class ErDiagram : DiagramModel
{
    public override DiagramType Type => DiagramType.ErDiagram;
    public Dictionary<string, ErEntity> Entities { get; } = new(StringComparer.OrdinalIgnoreCase);
    public List<ErRelationship> Relationships { get; } = [];
}
