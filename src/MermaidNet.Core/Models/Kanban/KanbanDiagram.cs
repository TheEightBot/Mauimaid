using MermaidNet.Core.Models;

namespace MermaidNet.Core.Models.Kanban;

/// <summary>Model produced by parsing a kanban diagram.</summary>
public sealed class KanbanDiagram : DiagramModel
{
    public override DiagramType Type => DiagramType.Kanban;
    public List<KanbanColumn> Columns { get; } = [];
}
