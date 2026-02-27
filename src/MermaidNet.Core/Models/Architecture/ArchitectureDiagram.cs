using MermaidNet.Core.Models;

namespace MermaidNet.Core.Models.Architecture;

/// <summary>Model produced by parsing an architecture-beta diagram.</summary>
public sealed class ArchitectureDiagram : DiagramModel
{
    public override DiagramType Type => DiagramType.ArchitectureDiagram;
    public Dictionary<string, ArchitectureGroup> Groups { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, ArchitectureService> Services { get; } = new(StringComparer.Ordinal);
    public List<ArchitectureEdge> Edges { get; } = [];
}
