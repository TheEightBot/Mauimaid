using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Requirement;

namespace MermaidNet.Core.Layout.Engines;

/// <summary>Sugiyama-based layout for requirement diagrams.</summary>
internal sealed class RequirementLayoutEngine : SugiyamaLayoutEngine
{
    public override IReadOnlyList<DiagramType> SupportedTypes { get; } =
        [DiagramType.RequirementDiagram];

    protected override LayoutGraph BuildGraph(DiagramModel diagram)
    {
        var g  = new LayoutGraph();
        var rd = (RequirementDiagram)diagram;

        foreach (var req in rd.Requirements.Values) g.AddNode(req.Id);
        foreach (var rel in rd.Relationships)
        {
            g.AddNode(rel.SourceId);
            g.AddNode(rel.TargetId);
            g.AddEdge(rel.SourceId, rel.TargetId);
        }
        return g;
    }
}
