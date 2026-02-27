using MermaidNet.Core.Models;

namespace MermaidNet.Core.Models.State;

/// <summary>Model produced by parsing a stateDiagram or stateDiagram-v2.</summary>
public sealed class StateDiagram : DiagramModel
{
    public override DiagramType Type => IsV2 ? DiagramType.StateDiagramV2 : DiagramType.StateDiagram;
    public bool IsV2 { get; set; }
    public Dictionary<string, StateModel> States { get; } = new(StringComparer.Ordinal);
    public List<StateTransition> Transitions { get; } = [];
}
