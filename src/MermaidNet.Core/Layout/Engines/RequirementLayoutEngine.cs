using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Requirement;

namespace MermaidNet.Core.Layout.Engines;

/// <summary>Sugiyama-based layout for requirement diagrams.</summary>
internal sealed class RequirementLayoutEngine : SugiyamaLayoutEngine
{
    public override IReadOnlyList<DiagramType> SupportedTypes { get; } =
        [DiagramType.RequirementDiagram];

    private RequirementDiagram? _diagram;

    protected override LayoutGraph BuildGraph(DiagramModel diagram)
    {
        var g  = new LayoutGraph();
        _diagram = (RequirementDiagram)diagram;

        foreach (var req in _diagram.Requirements.Values) g.AddNode(req.Id);
        foreach (var rel in _diagram.Relationships)
        {
            g.AddNode(rel.SourceId);
            g.AddNode(rel.TargetId);
            g.AddEdge(rel.SourceId, rel.TargetId);
        }
        return g;
    }

    protected override string? GetNodeLabel(string nodeId)
    {
        if (_diagram is null) return null;
        return _diagram.Requirements.TryGetValue(nodeId, out var req)
            ? req.Name
            : null;
    }
}
