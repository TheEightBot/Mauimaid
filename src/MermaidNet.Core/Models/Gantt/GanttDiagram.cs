using MermaidNet.Core.Models;

namespace MermaidNet.Core.Models.Gantt;

/// <summary>Model produced by parsing a gantt diagram.</summary>
public sealed class GanttDiagram : DiagramModel
{
    public override DiagramType Type => DiagramType.GanttChart;
    public string? DateFormat { get; set; }
    public string? AxisFormat { get; set; }
    public string? TickInterval { get; set; }
    public bool ExcludeWeekends { get; set; }
    public List<GanttSection> Sections { get; } = [];
}
