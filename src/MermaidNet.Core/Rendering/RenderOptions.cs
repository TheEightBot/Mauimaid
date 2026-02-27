using MermaidNet.Core.Common;

namespace MermaidNet.Core.Rendering;

/// <summary>
/// Options that control the rendering pipeline for a single diagram.
/// </summary>
public sealed class RenderOptions
{
    /// <summary>
    /// Desired output width in logical pixels.
    /// A value of 0 means "auto-size to diagram content".
    /// </summary>
    public float Width { get; set; }

    /// <summary>
    /// Desired output height in logical pixels.
    /// A value of 0 means "auto-size to diagram content".
    /// </summary>
    public float Height { get; set; }

    /// <summary>Padding around the diagram content in logical pixels.</summary>
    public float Padding { get; set; } = 20f;

    /// <summary>Background fill color. Defaults to transparent.</summary>
    public MermaidColor Background { get; set; } = MermaidColor.Transparent;

    /// <summary>Theme to apply when rendering.</summary>
    public MermaidTheme Theme { get; set; } = MermaidTheme.Default;

    /// <summary>
    /// Optional custom theme variable overrides.
    /// When set, these are merged on top of the resolved <see cref="Theme"/> variables.
    /// </summary>
    public ThemeVariables? ThemeOverride { get; set; }

    /// <summary>
    /// Scale factor applied on top of the logical pixel size.
    /// Use values &gt; 1 for high-DPI output (e.g. <c>2</c> for @2x).
    /// </summary>
    public float Scale { get; set; } = 1f;

    /// <summary>
    /// When <see langword="true"/>, the renderer skips layout and uses
    /// pre-computed positions from a previous layout pass.
    /// </summary>
    public bool SkipLayout { get; set; }

    /// <summary>Returns a default <see cref="RenderOptions"/> instance.</summary>
    public static RenderOptions Default => new();
}
