using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Treemap;
using MermaidNet.Core.Parsing.Grammar;

namespace MermaidNet.Core.Parsing.Parsers;

/// <summary>Parses <c>treemap-beta</c> diagrams.</summary>
public sealed class TreemapParser : IDiagramParser
{
    public DiagramType SupportedType => DiagramType.Treemap;

    public DiagramModel Parse(TokenStream stream)
    {
        var diagram = new TreemapDiagram();
        stream.SkipTrivia();
        if (stream.Current.Type == TokenType.KwTreemap) stream.Consume();

        diagram.Root = ParseNode(stream, 0);
        return diagram;
    }

    private static TreemapNode ParseNode(TokenStream stream, int depth)
    {
        stream.SkipTrivia();
        string line = stream.ConsumeLine().Trim();

        var node = new TreemapNode { Label = line };

        // Parse children until dedent
        while (!stream.IsEnd)
        {
            int indent = 0;
            if (stream.Current.Type == TokenType.Whitespace)
                indent = stream.Current.Value.Replace("\t", "    ").Length;

            if (indent <= depth) break;

            // Try leaf: Label: value
            int saved = stream.Position;
            if (stream.Current.Type == TokenType.Whitespace) stream.Consume();
            string childLine = stream.ConsumeLine().Trim();
            int colonIdx = childLine.LastIndexOf(':');
            if (colonIdx >= 0 &&
                double.TryParse(childLine[(colonIdx + 1)..].Trim(), System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double val))
            {
                node.Children.Add(new TreemapNode { Label = childLine[..colonIdx].Trim(), Value = val });
            }
            else
            {
                node.Children.Add(new TreemapNode { Label = childLine });
            }
        }

        return node;
    }
}
