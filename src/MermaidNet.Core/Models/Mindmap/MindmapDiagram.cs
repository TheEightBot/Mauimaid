using MermaidNet.Core.Models;

namespace MermaidNet.Core.Models.Mindmap;

/// <summary>Model produced by parsing a mindmap diagram.</summary>
public sealed class MindmapDiagram : DiagramModel
{
    public override DiagramType Type => DiagramType.Mindmap;
    public MindmapNode? Root { get; set; }
}
