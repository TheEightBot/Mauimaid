namespace MermaidNet.Core.Models.Sankey;

/// <summary>A flow link between two Sankey nodes.</summary>
public sealed class SankeyLink
{
    public string SourceId { get; set; } = string.Empty;
    public string TargetId { get; set; } = string.Empty;
    public double Value { get; set; }
}
