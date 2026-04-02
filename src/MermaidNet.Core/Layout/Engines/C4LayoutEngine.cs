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

    private C4Diagram? _diagram;

    protected override LayoutGraph BuildGraph(DiagramModel diagram)
    {
        var g  = new LayoutGraph();
        _diagram = (C4Diagram)diagram;

        foreach (var el in _diagram.Elements.Values) g.AddNode(el.Id);
        foreach (var rel in _diagram.Relationships)
        {
            g.AddNode(rel.FromId);
            g.AddNode(rel.ToId);
            g.AddEdge(rel.FromId, rel.ToId);
        }
        return g;
    }

    protected override string? GetNodeLabel(string nodeId)
    {
        if (_diagram is null) return null;
        return _diagram.Elements.TryGetValue(nodeId, out var el)
            ? (el.Label ?? nodeId)
            : null;
    }
}
