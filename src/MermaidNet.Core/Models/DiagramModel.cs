using MermaidNet.Core.Common;

namespace MermaidNet.Core.Models;

/// <summary>
/// Abstract base class for all Mermaid diagram models produced by the parser.
/// </summary>
public abstract class DiagramModel
{
    /// <summary>Gets the type discriminator for this diagram.</summary>
    public abstract DiagramType Type { get; }

    /// <summary>Optional title declared in the diagram source.</summary>
    public string? Title { get; set; }

    /// <summary>Front-matter configuration block (YAML between <c>---</c> fences).</summary>
    public FrontMatter? FrontMatter { get; set; }

    /// <summary>Init-block configuration (<c>%%{init: {...}}%%</c>).</summary>
    public DiagramConfig? Config { get; set; }

    /// <summary>
    /// Raw Mermaid source text that was parsed to produce this model.
    /// Preserved for round-trip fidelity and error reporting.
    /// </summary>
    public string? SourceText { get; set; }
}
