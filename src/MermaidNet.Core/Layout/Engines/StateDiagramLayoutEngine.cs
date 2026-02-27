using MermaidNet.Core.Models;
using MermaidNet.Core.Models.State;

namespace MermaidNet.Core.Layout.Engines;

/// <summary>Sugiyama-based layout for state diagrams.</summary>
internal sealed class StateDiagramLayoutEngine : SugiyamaLayoutEngine
{
    public override IReadOnlyList<DiagramType> SupportedTypes { get; } =
        [DiagramType.StateDiagram, DiagramType.StateDiagramV2];

    protected override LayoutGraph BuildGraph(DiagramModel diagram)
    {
        var g  = new LayoutGraph();
        var sd = (StateDiagram)diagram;

        foreach (var s in sd.States.Values) g.AddNode(s.Id);
        foreach (var t in sd.Transitions)
        {
            g.AddNode(t.FromId);
            g.AddNode(t.ToId);
            g.AddEdge(t.FromId, t.ToId);
        }
        return g;
    }
}
