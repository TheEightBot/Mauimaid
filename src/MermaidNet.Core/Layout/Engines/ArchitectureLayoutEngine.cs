using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Architecture;

namespace MermaidNet.Core.Layout.Engines;

/// <summary>Sugiyama-based layout for architecture diagrams.</summary>
internal sealed class ArchitectureLayoutEngine : SugiyamaLayoutEngine
{
    public override IReadOnlyList<DiagramType> SupportedTypes { get; } =
        [DiagramType.ArchitectureDiagram];

    private ArchitectureDiagram? _diagram;

    protected override LayoutGraph BuildGraph(DiagramModel diagram)
    {
        var g  = new LayoutGraph();
        _diagram = (ArchitectureDiagram)diagram;

        foreach (var svc in _diagram.Services.Values)  g.AddNode(svc.Id);
        foreach (var grp in _diagram.Groups.Values)    g.AddNode(grp.Id);
        foreach (var edge in _diagram.Edges)           g.AddEdge(edge.SourceId, edge.TargetId);
        return g;
    }

    protected override string? GetNodeLabel(string nodeId)
    {
        if (_diagram is null) return null;
        if (_diagram.Services.TryGetValue(nodeId, out var svc)) return svc.Label ?? nodeId;
        if (_diagram.Groups.TryGetValue(nodeId, out var grp))   return grp.Label ?? nodeId;
        return null;
    }
}
