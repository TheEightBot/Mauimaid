using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Block;
using MermaidNet.Core.Parsing.Grammar;

namespace MermaidNet.Core.Parsing.Parsers;

/// <summary>Parses <c>block-beta</c> diagrams.</summary>
public sealed class BlockDiagramParser : IDiagramParser
{
    public DiagramType SupportedType => DiagramType.BlockDiagram;

    public DiagramModel Parse(TokenStream stream)
    {
        var diagram = new BlockDiagram();
        stream.SkipTrivia();
        if (stream.Current.Type == TokenType.KwBlock) stream.Consume();

        while (!stream.IsEnd)
        {
            stream.SkipTrivia();
            if (stream.IsEnd) break;

            string line = stream.ConsumeLine().Trim();
            if (string.IsNullOrWhiteSpace(line)) continue;

            if (line.StartsWith("columns", StringComparison.OrdinalIgnoreCase))
            {
                var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 2 && int.TryParse(parts[1], out int cols)) diagram.Columns = cols;
                continue;
            }

            // Edge: src --> dst
            if (line.Contains("-->"))
            {
                var parts = line.Split("-->", 2, StringSplitOptions.TrimEntries);
                if (parts.Length == 2)
                    diagram.Edges.Add(new BlockEdge { SourceId = parts[0], TargetId = parts[1] });
                continue;
            }

            // Block: id["Label"] or space
            string id    = line;
            string? label = null;
            int brS = line.IndexOf('['); int brE = line.IndexOf(']');
            if (brS >= 0 && brE > brS) { id = line[..brS].Trim(); label = line[(brS + 1)..brE].Trim('"'); }

            diagram.Elements.Add(new BlockElement { Id = id, Label = label ?? id });
        }

        return diagram;
    }
}
