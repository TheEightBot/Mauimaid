namespace MermaidNet.Core.Models.Radar;

/// <summary>A dataset (series) in a radar chart.</summary>
public sealed class RadarDataset
{
    public string? Label { get; set; }
    public List<double> Values { get; } = [];
}
