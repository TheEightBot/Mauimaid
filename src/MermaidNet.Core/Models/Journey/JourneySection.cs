namespace MermaidNet.Core.Models.Journey;

/// <summary>A section grouping tasks in a user journey.</summary>
public sealed class JourneySection
{
    public string Title { get; set; } = string.Empty;
    public List<JourneyTask> Tasks { get; } = [];
}
