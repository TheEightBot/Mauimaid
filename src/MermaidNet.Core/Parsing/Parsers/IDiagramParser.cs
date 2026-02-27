using MermaidNet.Core.Models;
using MermaidNet.Core.Parsing.Grammar;

namespace MermaidNet.Core.Parsing.Parsers;

/// <summary>
/// Implemented by each diagram-type-specific parser.
/// The <see cref="MermaidParser"/> selects the correct implementation via
/// <see cref="SupportedType"/> matching.
/// </summary>
public interface IDiagramParser
{
    /// <summary>The diagram type this parser handles.</summary>
    DiagramType SupportedType { get; }

    /// <summary>
    /// Parses the supplied token stream (positioned after the diagram-type keyword)
    /// into a fully populated <see cref="DiagramModel"/>.
    /// </summary>
    DiagramModel Parse(TokenStream stream);
}
