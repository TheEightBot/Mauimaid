using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Er;

namespace MermaidNet.Core.Layout.Engines;

/// <summary>Sugiyama-based layout for ER diagrams.</summary>
internal sealed class ErDiagramLayoutEngine : SugiyamaLayoutEngine
{
    public override IReadOnlyList<DiagramType> SupportedTypes { get; } =
        [DiagramType.ErDiagram];

    protected override LayoutGraph BuildGraph(DiagramModel diagram)
    {
        var g  = new LayoutGraph();
        var er = (ErDiagram)diagram;

        foreach (var entity in er.Entities.Values) g.AddNode(entity.Name);
        foreach (var rel in er.Relationships)
        {
            g.AddNode(rel.FromEntity);
            g.AddNode(rel.ToEntity);
            g.AddEdge(rel.FromEntity, rel.ToEntity);
        }
        return g;
    }

    // For ER diagrams the entity Name IS the node ID and display label.
    protected override string? GetNodeLabel(string nodeId) => nodeId;
}
