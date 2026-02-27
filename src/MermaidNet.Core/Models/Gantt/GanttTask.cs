namespace MermaidNet.Core.Models.Gantt;

/// <summary>A single task in a Gantt chart.</summary>
public sealed class GanttTask
{
    public string? Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public GanttTaskStatus Status { get; set; }
    public string? StartRaw { get; set; }
    public string? DurationRaw { get; set; }
    public DateTimeOffset? Start { get; set; }
    public DateTimeOffset? End { get; set; }
}
