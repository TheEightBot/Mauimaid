using MermaidNet.Core.Models;

namespace MermaidNet.Core.Models.Radar;

/// <summary>Model produced by parsing a radar-beta diagram.</summary>
public sealed class RadarDiagram : DiagramModel
{
    public override DiagramType Type => DiagramType.RadarChart;
    public List<string> Axes { get; } = [];
    public List<RadarDataset> Datasets { get; } = [];
}
