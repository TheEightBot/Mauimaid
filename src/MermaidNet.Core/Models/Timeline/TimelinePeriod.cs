namespace MermaidNet.Core.Models.Timeline;

/// <summary>A time period label in a timeline diagram.</summary>
public sealed class TimelinePeriod
{
    public string Label { get; set; } = string.Empty;
    public List<TimelineEvent> Events { get; } = [];
}
