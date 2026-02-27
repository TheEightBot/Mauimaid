namespace MermaidNet.Core.Models.Flowchart;

/// <summary>An edge (link) in a flowchart diagram.</summary>
public sealed class FlowchartEdge : EdgeModel
{
    public int LinkIndex { get; set; }
    public bool IsHtmlLabel { get; set; }
}
