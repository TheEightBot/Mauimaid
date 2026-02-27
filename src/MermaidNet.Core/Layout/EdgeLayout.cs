using MermaidNet.Core.Common;

namespace MermaidNet.Core.Layout;

/// <summary>
/// Computed routing path for a single edge after layout.
/// </summary>
public sealed class EdgeLayout
{
    /// <summary>Optional identifier matching <c>EdgeModel.Id</c>.</summary>
    public string? EdgeId { get; set; }

    /// <summary>Source node identifier.</summary>
    public string SourceId { get; set; } = string.Empty;

    /// <summary>Target node identifier.</summary>
    public string TargetId { get; set; } = string.Empty;

    /// <summary>
    /// Ordered list of waypoints defining the routed edge path.
    /// For straight edges this contains only start and end points.
    /// For Bézier splines the list includes cubic control points:
    /// each group of four consecutive points forms one cubic Bézier segment.
    /// </summary>
    public List<MermaidPoint> Points { get; } = [];

    /// <summary>Position of the edge label (mid-point of the path by default).</summary>
    public MermaidPoint? LabelPosition { get; set; }

    /// <summary>
    /// Indicates the points list describes cubic Bézier segments rather than polyline vertices.
    /// When <see langword="true"/>, points must be interpreted in groups of 4.
    /// </summary>
    public bool IsBezier { get; set; }
}
