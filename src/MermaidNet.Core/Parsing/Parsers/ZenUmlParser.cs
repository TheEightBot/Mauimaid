using MermaidNet.Core.Models;
using MermaidNet.Core.Models.ZenUml;
using MermaidNet.Core.Parsing.Grammar;

namespace MermaidNet.Core.Parsing.Parsers;

/// <summary>Parses <c>zenuml</c> diagrams (preserves raw body for JS renderer).</summary>
public sealed class ZenUmlParser : IDiagramParser
{
    public DiagramType SupportedType => DiagramType.ZenUml;

    public DiagramModel Parse(TokenStream stream)
    {
        var diagram = new ZenUmlDiagram();
        stream.SkipTrivia();
        if (stream.Current.Type == TokenType.KwZenUml) stream.Consume();

        // Preserve the entire body as raw text
        var sb = new System.Text.StringBuilder();
        while (!stream.IsEnd)
        {
            var tok = stream.Consume();
            if (tok.Type == TokenType.Eof) break;
            sb.Append(tok.Value);
        }
        diagram.RawBody = sb.ToString();
        return diagram;
    }
}
