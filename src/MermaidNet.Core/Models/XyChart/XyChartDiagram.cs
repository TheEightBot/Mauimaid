using MermaidNet.Core.Models;

namespace MermaidNet.Core.Models.XyChart;

/// <summary>Model produced by parsing an xychart-beta diagram.</summary>
public sealed class XyChartDiagram : DiagramModel
{
    public override DiagramType Type => DiagramType.XyChart;
    public bool IsHorizontal { get; set; }
    public string? XAxisLabel { get; set; }
    public List<string> XAxisCategories { get; } = [];
    public string? YAxisLabel { get; set; }
    public double? YAxisMin { get; set; }
    public double? YAxisMax { get; set; }
    public List<XyChartSeries> Series { get; } = [];
}
