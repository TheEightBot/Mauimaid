namespace MermaidNet.Core.Rendering;

/// <summary>
/// Defines the dash pattern of a stroke / edge line.
/// </summary>
public enum StrokeKind
{
    /// <summary>Continuous solid line.</summary>
    Solid,

    /// <summary>Dashed line (– – –).</summary>
    Dashed,

    /// <summary>Dotted line (· · ·).</summary>
    Dotted,

    /// <summary>Thick solid line.</summary>
    Thick,

    /// <summary>Invisible / hidden line (used for layout constraints).</summary>
    Invisible,
}
