namespace MermaidNet.Core.Models.Flowchart;

/// <summary>A node in a flowchart diagram.</summary>
public sealed class FlowchartNode : NodeModel
{
    public string? RawLabel { get; set; }
    public bool IsHtmlLabel { get; set; }
}
