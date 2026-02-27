namespace MermaidNet.Core.Models.State;

/// <summary>A transition between two states.</summary>
public sealed class StateTransition
{
    public string FromId { get; set; } = string.Empty;
    public string ToId { get; set; } = string.Empty;
    public string? Label { get; set; }
}
