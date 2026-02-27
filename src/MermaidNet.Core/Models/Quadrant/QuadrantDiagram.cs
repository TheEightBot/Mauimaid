using MermaidNet.Core.Models;

namespace MermaidNet.Core.Models.Quadrant;

/// <summary>Model produced by parsing a quadrantChart.</summary>
public sealed class QuadrantDiagram : DiagramModel
{
    public override DiagramType Type => DiagramType.QuadrantChart;
    public string? XAxisLabel { get; set; }
    public string? YAxisLabel { get; set; }
    public string? QuadrantTopLeft { get; set; }
    public string? QuadrantTopRight { get; set; }
    public string? QuadrantBottomLeft { get; set; }
    public string? QuadrantBottomRight { get; set; }
    public List<QuadrantPoint> Points { get; } = [];
}
