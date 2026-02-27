using MermaidNet.Core.Models;
using MermaidNet.Core.Models.C4;

namespace MermaidNet.Core.Layout.Engines;

/// <summary>Sugiyama-based layout for all C4 diagram variants.</summary>
internal sealed class C4LayoutEngine : SugiyamaLayoutEngine
{
    public override IReadOnlyList<DiagramType> SupportedTypes { get; } =
    [
        DiagramType.C4Context, DiagramType.C4Container,
        DiagramType.C4Component, DiagramType.C4Dynamic, DiagramType.C4Deployment,
    ];

    protected override LayoutGraph BuildGraph(DiagramModel diagram)
    {
        var g  = new LayoutGraph();
        var c4 = (C4Diagram)diagram;

        foreach (var el in c4.Elements.Values) g.AddNode(el.Id);
        foreach (var rel in c4.Relationships)
        {
            g.AddNode(rel.FromId);
            g.AddNode(rel.ToId);
            g.AddEdge(rel.FromId, rel.ToId);
        }
        return g;
    }
}
