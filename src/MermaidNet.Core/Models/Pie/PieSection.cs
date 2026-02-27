namespace MermaidNet.Core.Models.Pie;

/// <summary>A single slice in a pie chart.</summary>
public sealed class PieSection
{
    public string Label { get; set; } = string.Empty;
    public double Value { get; set; }
}
