using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Class;

namespace MermaidNet.Core.Layout.Engines;

/// <summary>Sugiyama-based layout for class diagrams.</summary>
internal sealed class ClassDiagramLayoutEngine : SugiyamaLayoutEngine
{
    public override IReadOnlyList<DiagramType> SupportedTypes { get; } =
        [DiagramType.ClassDiagram];

    private ClassDiagram? _diagram;

    protected override LayoutGraph BuildGraph(DiagramModel diagram)
    {
        var g  = new LayoutGraph();
        _diagram = (ClassDiagram)diagram;

        foreach (var cls in _diagram.Classes.Values) g.AddNode(cls.Id);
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
        return _diagram.Classes.TryGetValue(nodeId, out var cls)
            ? (cls.Label ?? nodeId)
            : null;
    }
}
