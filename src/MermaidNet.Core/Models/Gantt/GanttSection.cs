namespace MermaidNet.Core.Models.Gantt;

/// <summary>A section grouping tasks in a Gantt chart.</summary>
public sealed class GanttSection
{
    public string Title { get; set; } = string.Empty;
    public List<GanttTask> Tasks { get; } = [];
}
