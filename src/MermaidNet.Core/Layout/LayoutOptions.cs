using MermaidNet.Core.Common;

namespace MermaidNet.Core.Layout;

/// <summary>
/// Controls how the layout engine positions nodes and routes edges.
/// </summary>
public sealed class LayoutOptions
{
    // ── Text measurement ─────────────────────────────────────────────────────

    /// <summary>
    /// Optional delegate that measures the rendered size of a text string.
    /// When supplied, node sizes are expanded to fit their label text (plus
    /// <see cref="NodePaddingX"/>/<see cref="NodePaddingY"/>).
    /// When <see langword="null"/>, nodes use the fixed minimum sizes.
    /// </summary>
    public Func<string, MermaidSize>? TextMeasurer { get; set; }

    // ── Spacing ─────────────────────────────────────────────────────────────

    /// <summary>Minimum horizontal distance between adjacent nodes in logical pixels.</summary>
    public float NodeSpacingX { get; set; } = 50f;

    /// <summary>Minimum vertical distance between adjacent nodes in logical pixels.</summary>
    public float NodeSpacingY { get; set; } = 50f;

    /// <summary>Padding added inside each node bounding box (applied to label text measurement).</summary>
    public float NodePaddingX { get; set; } = 16f;

    /// <summary>Padding added inside each node bounding box (applied to label text measurement).</summary>
    public float NodePaddingY { get; set; } = 12f;

    // ── Direction ───────────────────────────────────────────────────────────

    /// <summary>Overall flow direction for hierarchical layouts.</summary>
    public LayoutDirection Direction { get; set; } = LayoutDirection.TopDown;

    // ── Edge routing ────────────────────────────────────────────────────────

    /// <summary>Edge routing style.</summary>
    public EdgeRouting EdgeRouting { get; set; } = EdgeRouting.Orthogonal;

    /// <summary>
    /// When <see langword="true"/>, the layout engine attempts to minimise
    /// edge crossings (Sugiyama layer-crossing minimisation).
    /// </summary>
    public bool MinimizeCrossings { get; set; } = true;

    // ── Minimum node size ────────────────────────────────────────────────────

    /// <summary>Minimum node width in logical pixels.</summary>
    public float MinNodeWidth { get; set; } = 40f;

    /// <summary>Minimum node height in logical pixels.</summary>
    public float MinNodeHeight { get; set; } = 30f;

    /// <summary>Returns a default <see cref="LayoutOptions"/> instance.</summary>
    public static LayoutOptions Default => new();
}

/// <summary>Overall flow direction for hierarchical graph layouts.</summary>
public enum LayoutDirection
{
    /// <summary>Top → bottom (TB).</summary>
    TopDown,

    /// <summary>Bottom → top (BT).</summary>
    BottomUp,

    /// <summary>Left → right (LR).</summary>
    LeftRight,

    /// <summary>Right → left (RL).</summary>
    RightLeft,
}

/// <summary>Specifies how edges are routed between nodes.</summary>
public enum EdgeRouting
{
    /// <summary>Straight direct lines.</summary>
    Straight,

    /// <summary>Orthogonal (only horizontal and vertical segments).</summary>
    Orthogonal,

    /// <summary>Curved splines.</summary>
    Spline,

    /// <summary>Curved basis splines (smoother than regular splines).</summary>
    BasisSpline,
}
