using MermaidNet.Core.Models;

namespace MermaidNet.Core.Models.Timeline;

/// <summary>Model produced by parsing a timeline diagram.</summary>
public sealed class TimelineDiagram : DiagramModel
{
    public override DiagramType Type => DiagramType.Timeline;
    public List<TimelineSection> Sections { get; } = [];
}
