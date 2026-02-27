namespace MermaidNet.Core.Models.Flowchart;

/// <summary>A subgraph cluster within a flowchart.</summary>
public sealed class FlowchartSubgraph
{
    public string Id { get; set; } = string.Empty;
    public string? Label { get; set; }
    public FlowchartDirection? Direction { get; set; }
    public List<string> NodeIds { get; } = [];
    public List<string> ChildSubgraphIds { get; } = [];
}
