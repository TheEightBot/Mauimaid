namespace MermaidNet.Core.Models.Kanban;

/// <summary>A card in a Kanban column.</summary>
public sealed class KanbanCard
{
    public string Id { get; set; } = string.Empty;
    public string? Text { get; set; }
    public string? Assigned { get; set; }
    public string? Ticket { get; set; }
    public string? Priority { get; set; }
}
