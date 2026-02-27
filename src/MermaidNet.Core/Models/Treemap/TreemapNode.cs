namespace MermaidNet.Core.Models.Treemap;

/// <summary>A node in a treemap diagram.</summary>
public sealed class TreemapNode
{
    public string Label { get; set; } = string.Empty;
    public double Value { get; set; }
    public List<TreemapNode> Children { get; } = [];
}
