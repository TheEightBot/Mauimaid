using MermaidNet.Core.Models;
using MermaidNet.Core.Models.State;

namespace MermaidNet.Core.Layout.Engines;

/// <summary>Sugiyama-based layout for state diagrams.</summary>
internal sealed class StateDiagramLayoutEngine : SugiyamaLayoutEngine
{
    public override IReadOnlyList<DiagramType> SupportedTypes { get; } =
        [DiagramType.StateDiagram, DiagramType.StateDiagramV2];

    private StateDiagram? _diagram;

    protected override LayoutGraph BuildGraph(DiagramModel diagram)
    {
        var g  = new LayoutGraph();
        _diagram = (StateDiagram)diagram;

        foreach (var s in _diagram.States.Values) g.AddNode(s.Id);
        foreach (var t in _diagram.Transitions)
        {
            g.AddNode(t.FromId);
            g.AddNode(t.ToId);
            g.AddEdge(t.FromId, t.ToId);
        }
        return g;
    }

    protected override string? GetNodeLabel(string nodeId)
    {
        if (_diagram is null) return null;
        return _diagram.States.TryGetValue(nodeId, out var state)
            ? (state.Label ?? nodeId)
            : null;
    }
}
