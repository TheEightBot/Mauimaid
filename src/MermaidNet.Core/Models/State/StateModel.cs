namespace MermaidNet.Core.Models.State;

/// <summary>A state in a state diagram.</summary>
public sealed class StateModel
{
    public string Id { get; set; } = string.Empty;
    public string? Label { get; set; }
    public string? Note { get; set; }
    public bool IsComposite { get; set; }
    public List<StateDiagram> ConcurrentRegions { get; } = [];
    public StateTransitionType SpecialType { get; set; } = StateTransitionType.Normal;
}
