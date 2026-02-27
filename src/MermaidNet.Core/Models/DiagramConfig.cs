using MermaidNet.Core.Common;

namespace MermaidNet.Core.Models;

/// <summary>
/// Represents the <c>%%{init: { ... }}%%</c> configuration directive embedded in a Mermaid diagram.
/// </summary>
public sealed class DiagramConfig
{
    /// <summary>Requested theme override (e.g. "dark", "forest").</summary>
    public string? Theme { get; set; }

    /// <summary>Logical look-and-feel variant ("default" | "handDrawn").</summary>
    public string? Look { get; set; }

    /// <summary>Render font family override.</summary>
    public string? FontFamily { get; set; }

    /// <summary>Font size override in points.</summary>
    public float? FontSize { get; set; }

    /// <summary>
    /// Theme variables overriding specific CSS-variable equivalents.
    /// Keys match the camelCase CSS variable name without the leading <c>--</c>.
    /// </summary>
    public Dictionary<string, string> ThemeVariables { get; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Diagram-type-specific configuration keys (e.g. <c>flowchart.curve</c>).
    /// Keys are in the form <c>sectionName.propertyName</c>.
    /// </summary>
    public Dictionary<string, string> DiagramOptions { get; } = new(StringComparer.OrdinalIgnoreCase);
}
