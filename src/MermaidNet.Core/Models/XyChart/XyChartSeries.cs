namespace MermaidNet.Core.Models.XyChart;

/// <summary>A data series in an XY chart.</summary>
public sealed class XyChartSeries
{
    public string? Label { get; set; }
    public XyChartType ChartType { get; set; }
    public List<double> Data { get; } = [];
}
