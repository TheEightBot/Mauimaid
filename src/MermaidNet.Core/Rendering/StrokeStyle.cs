using MermaidNet.Core.Common;

namespace MermaidNet.Core.Rendering;

/// <summary>
/// Fully-resolved stroke style passed to <see cref="IRenderContext"/> draw calls.
/// </summary>
public sealed class StrokeStyle
{
    /// <summary>Stroke color.</summary>
    public MermaidColor Color { get; set; } = MermaidColor.Black;

    /// <summary>Line width in logical pixels.</summary>
    public float Width { get; set; } = 1f;

    /// <summary>Dash pattern of the line.</summary>
    public StrokeKind Kind { get; set; } = StrokeKind.Solid;

    /// <summary>
    /// Custom dash pattern as repeating on/off lengths in logical pixels.
    /// Only used when <see cref="Kind"/> is <see cref="StrokeKind.Dashed"/> or <see cref="StrokeKind.Dotted"/>.
    /// </summary>
    public float[]? DashPattern { get; set; }

    /// <summary>Line cap style.</summary>
    public LineCap Cap { get; set; } = LineCap.Round;

    /// <summary>Line join style.</summary>
    public LineJoin Join { get; set; } = LineJoin.Round;

    /// <summary>Returns a solid black stroke with the given width.</summary>
    public static StrokeStyle Solid(MermaidColor color, float width = 1f) =>
        new() { Color = color, Width = width, Kind = StrokeKind.Solid };

    /// <summary>Returns a dashed stroke with default pattern.</summary>
    public static StrokeStyle Dashed(MermaidColor color, float width = 1f) =>
        new() { Color = color, Width = width, Kind = StrokeKind.Dashed };
}

/// <summary>Line cap style for strokes.</summary>
public enum LineCap { Butt, Round, Square }

/// <summary>Line join style for strokes.</summary>
public enum LineJoin { Miter, Round, Bevel }
