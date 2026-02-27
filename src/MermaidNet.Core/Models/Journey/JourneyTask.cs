namespace MermaidNet.Core.Models.Journey;

/// <summary>A single task in a user journey section.</summary>
public sealed class JourneyTask
{
    public string Description { get; set; } = string.Empty;
    public int Score { get; set; } = 3;
    public List<string> Actors { get; } = [];
}
