using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Sankey;
using MermaidNet.Core.Parsing.Grammar;

namespace MermaidNet.Core.Parsing.Parsers;

/// <summary>Parses <c>sankey-beta</c> diagrams (CSV format: source,target,value).</summary>
public sealed class SankeyParser : IDiagramParser
{
    public DiagramType SupportedType => DiagramType.Sankey;

    public DiagramModel Parse(TokenStream stream)
    {
        var diagram = new SankeyDiagram();
        stream.SkipTrivia();
        if (stream.Current.Type == TokenType.KwSankey) stream.Consume();

        while (!stream.IsEnd)
        {
            stream.SkipTrivia();
            if (stream.IsEnd) break;

            string line = stream.ConsumeLine().Trim();
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith("//")) continue;

            var parts = line.Split(',', StringSplitOptions.TrimEntries);
            if (parts.Length < 3) continue;

            string src = parts[0].Trim('"');
            string tgt = parts[1].Trim('"');
            if (!double.TryParse(parts[2], System.Globalization.NumberStyles.Any,
                                 System.Globalization.CultureInfo.InvariantCulture, out double val)) continue;

            if (!diagram.Nodes.ContainsKey(src)) diagram.Nodes[src] = new SankeyNode { Id = src };
            if (!diagram.Nodes.ContainsKey(tgt)) diagram.Nodes[tgt] = new SankeyNode { Id = tgt };
            diagram.Links.Add(new SankeyLink { SourceId = src, TargetId = tgt, Value = val });
        }

        return diagram;
    }
}
