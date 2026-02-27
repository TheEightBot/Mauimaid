namespace MermaidNet.Core.Models.Kanban;

/// <summary>A column (swimlane) in a Kanban board.</summary>
public sealed class KanbanColumn
{
    public string Id { get; set; } = string.Empty;
    public string? Label { get; set; }
    public List<KanbanCard> Cards { get; } = [];
}
