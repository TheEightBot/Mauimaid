using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Packet;
using MermaidNet.Core.Parsing.Grammar;

namespace MermaidNet.Core.Parsing.Parsers;

/// <summary>Parses <c>packet-beta</c> diagrams.</summary>
public sealed class PacketParser : IDiagramParser
{
    public DiagramType SupportedType => DiagramType.PacketDiagram;

    public DiagramModel Parse(TokenStream stream)
    {
        var diagram = new PacketDiagram();
        stream.SkipTrivia();
        if (stream.Current.Type == TokenType.KwPacket) stream.Consume();

        while (!stream.IsEnd)
        {
            stream.SkipTrivia();
            if (stream.IsEnd) break;

            string line = stream.ConsumeLine().Trim();
            if (string.IsNullOrWhiteSpace(line)) continue;

            // Format: start-end: "Label"  or  bit: "Label"
            int colonIdx = line.IndexOf(':');
            if (colonIdx < 0) continue;

            string range = line[..colonIdx].Trim();
            string label = line[(colonIdx + 1)..].Trim().Trim('"');

            int dashIdx = range.IndexOf('-');
            if (dashIdx >= 0 &&
                int.TryParse(range[..dashIdx], out int start) &&
                int.TryParse(range[(dashIdx + 1)..], out int end))
            {
                diagram.Fields.Add(new PacketField { Start = start, End = end, Label = label });
            }
            else if (int.TryParse(range, out int bit))
            {
                diagram.Fields.Add(new PacketField { Start = bit, End = bit, Label = label });
            }
        }

        return diagram;
    }
}
