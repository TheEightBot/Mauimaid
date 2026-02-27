using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Class;

namespace MermaidNet.Core.Layout.Engines;

/// <summary>Sugiyama-based layout for class diagrams.</summary>
internal sealed class ClassDiagramLayoutEngine : SugiyamaLayoutEngine
{
    public override IReadOnlyList<DiagramType> SupportedTypes { get; } =
        [DiagramType.ClassDiagram];

    protected override LayoutGraph BuildGraph(DiagramModel diagram)
    {
        var g  = new LayoutGraph();
        var cd = (ClassDiagram)diagram;

        foreach (var cls in cd.Classes.Values) g.AddNode(cls.Id);
        foreach (var rel in cd.Relationships)
        {
            g.AddNode(rel.FromId);
            g.AddNode(rel.ToId);
            g.AddEdge(rel.FromId, rel.ToId);
        }
        return g;
    }
}
