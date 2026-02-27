using MermaidNet.Core.Common;

namespace MermaidNet.Core.Rendering;

/// <summary>
/// Fully-resolved fill style passed to <see cref="IRenderContext"/> shape-drawing calls.
/// </summary>
public sealed class FillStyle
{
    /// <summary>Solid fill color (used when <see cref="Kind"/> is <see cref="FillKind.Solid"/>).</summary>
    public MermaidColor Color { get; set; } = MermaidColor.Transparent;

    /// <summary>Fill kind (solid, gradient, none).</summary>
    public FillKind Kind { get; set; } = FillKind.Solid;

    /// <summary>Secondary color used for gradient fills.</summary>
    public MermaidColor? GradientEndColor { get; set; }

    /// <summary>Gradient direction in degrees (0 = left-to-right, 90 = top-to-bottom).</summary>
    public float GradientAngle { get; set; } = 90f;

    /// <summary>Returns a solid fill with the given color.</summary>
    public static FillStyle Solid(MermaidColor color) => new() { Color = color, Kind = FillKind.Solid };

    /// <summary>Returns a transparent (no-fill) style.</summary>
    public static readonly FillStyle None = new() { Kind = FillKind.None };
}

/// <summary>Determines how a shape is filled.</summary>
public enum FillKind
{
    /// <summary>Solid single-color fill.</summary>
    Solid,

    /// <summary>Linear gradient between <see cref="FillStyle.Color"/> and <see cref="FillStyle.GradientEndColor"/>.</summary>
    LinearGradient,

    /// <summary>No fill (transparent interior).</summary>
    None,
}
