namespace MermaidNet.Core.Models.Timeline;

/// <summary>A named section grouping several periods in a timeline.</summary>
public sealed class TimelineSection
{
    public string? Title { get; set; }
    public List<TimelinePeriod> Periods { get; } = [];
}
