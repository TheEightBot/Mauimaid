namespace MermaidNet.Core.Models;

/// <summary>
/// Represents the YAML front-matter block that can appear at the top of a Mermaid diagram
/// between triple-dash (<c>---</c>) fences.
/// </summary>
public sealed class FrontMatter
{
    /// <summary>Diagram title from the <c>title:</c> key.</summary>
    public string? Title { get; set; }

    /// <summary>Display configuration from the <c>config:</c> key (arbitrary key-value pairs).</summary>
    public Dictionary<string, string> Config { get; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>All other raw key-value pairs that were not explicitly mapped.</summary>
    public Dictionary<string, string> ExtraProperties { get; } = new(StringComparer.OrdinalIgnoreCase);
}
