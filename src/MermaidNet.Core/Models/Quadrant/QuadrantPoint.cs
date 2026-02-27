namespace MermaidNet.Core.Models.Quadrant;

/// <summary>A data point in a quadrant chart.</summary>
public sealed class QuadrantPoint
{
    public string Label { get; set; } = string.Empty;
    public float X { get; set; }
    public float Y { get; set; }
}
