using MermaidNet.Core.Common;

namespace MermaidNet.Core.Rendering;

/// <summary>
/// Fully-resolved text style passed to <see cref="IRenderContext"/> text-drawing calls.
/// </summary>
public sealed class TextStyle
{
    /// <summary>Font family name (e.g. <c>"trebuchet ms"</c>).</summary>
    public string FontFamily { get; set; } = "trebuchet ms, verdana, arial, sans-serif";

    /// <summary>Font size in logical pixels.</summary>
    public float FontSize { get; set; } = 14f;

    /// <summary>Whether the text is bold.</summary>
    public bool Bold { get; set; }

    /// <summary>Whether the text is italic.</summary>
    public bool Italic { get; set; }

    /// <summary>Text color.</summary>
    public MermaidColor Color { get; set; } = MermaidColor.Black;

    /// <summary>Horizontal alignment anchor.</summary>
    public TextAnchor Anchor { get; set; } = TextAnchor.Middle;

    /// <summary>Vertical baseline offset in logical pixels (positive = down).</summary>
    public float BaselineOffset { get; set; }

    /// <summary>Maximum width for text wrapping (0 = no wrap).</summary>
    public float MaxWidth { get; set; }

    /// <summary>Line height multiplier (1.0 = single spacing).</summary>
    public float LineHeight { get; set; } = 1.2f;
}
