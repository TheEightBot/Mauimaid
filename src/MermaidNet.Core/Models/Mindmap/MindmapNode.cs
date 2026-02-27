namespace MermaidNet.Core.Models.Mindmap;

/// <summary>A node in a mindmap diagram.</summary>
public sealed class MindmapNode
{
    public string Id { get; set; } = string.Empty;
    public string? Label { get; set; }
    public MindmapNodeShape Shape { get; set; }
    public List<string> CssClasses { get; } = [];
    public string? Icon { get; set; }
    public List<MindmapNode> Children { get; } = [];
    public int Depth { get; set; }
}
