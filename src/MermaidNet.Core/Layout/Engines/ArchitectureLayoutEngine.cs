using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Architecture;

namespace MermaidNet.Core.Layout.Engines;

/// <summary>Sugiyama-based layout for architecture diagrams.</summary>
internal sealed class ArchitectureLayoutEngine : SugiyamaLayoutEngine
{
    public override IReadOnlyList<DiagramType> SupportedTypes { get; } =
        [DiagramType.ArchitectureDiagram];

    protected override LayoutGraph BuildGraph(DiagramModel diagram)
    {
        var g  = new LayoutGraph();
        var ad = (ArchitectureDiagram)diagram;

        foreach (var svc in ad.Services.Values)  g.AddNode(svc.Id);
        foreach (var grp in ad.Groups.Values)    g.AddNode(grp.Id);
        foreach (var edge in ad.Edges)           g.AddEdge(edge.SourceId, edge.TargetId);
        return g;
    }
}
