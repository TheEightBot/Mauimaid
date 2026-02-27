using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Quadrant;
using MermaidNet.Core.Parsing.Grammar;

namespace MermaidNet.Core.Parsing.Parsers;

/// <summary>Parses <c>quadrantChart</c> diagrams.</summary>
public sealed class QuadrantParser : IDiagramParser
{
    public DiagramType SupportedType => DiagramType.QuadrantChart;

    public DiagramModel Parse(TokenStream stream)
    {
        var diagram = new QuadrantDiagram();
        stream.SkipTrivia();
        if (stream.Current.Type == TokenType.KwQuadrantChart) stream.Consume();

        while (!stream.IsEnd)
        {
            stream.SkipTrivia();
            if (stream.IsEnd) break;

            string line = stream.ConsumeLine().Trim();
            if (string.IsNullOrWhiteSpace(line)) continue;

            if (line.StartsWith("title", StringComparison.OrdinalIgnoreCase))
            { diagram.Title = line[5..].Trim(); continue; }

            if (line.StartsWith("x-axis", StringComparison.OrdinalIgnoreCase))
            { diagram.XAxisLabel = line[6..].Trim().Trim('"'); continue; }

            if (line.StartsWith("y-axis", StringComparison.OrdinalIgnoreCase))
            { diagram.YAxisLabel = line[6..].Trim().Trim('"'); continue; }

            if (line.StartsWith("quadrant-1", StringComparison.OrdinalIgnoreCase))
            { diagram.QuadrantTopRight = line[10..].Trim(); continue; }

            if (line.StartsWith("quadrant-2", StringComparison.OrdinalIgnoreCase))
            { diagram.QuadrantTopLeft = line[10..].Trim(); continue; }

            if (line.StartsWith("quadrant-3", StringComparison.OrdinalIgnoreCase))
            { diagram.QuadrantBottomLeft = line[10..].Trim(); continue; }

            if (line.StartsWith("quadrant-4", StringComparison.OrdinalIgnoreCase))
            { diagram.QuadrantBottomRight = line[10..].Trim(); continue; }

            // Point: Label: [x, y]
            int colonIdx = line.IndexOf(':');
            int brStart  = line.IndexOf('[');
            int brEnd    = line.IndexOf(']');
            if (colonIdx >= 0 && brStart > colonIdx && brEnd > brStart)
            {
                string label = line[..colonIdx].Trim();
                string coords = line[(brStart + 1)..brEnd];
                var parts = coords.Split(',', StringSplitOptions.TrimEntries);
                if (parts.Length == 2 &&
                    float.TryParse(parts[0], System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out float x) &&
                    float.TryParse(parts[1], System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out float y))
                    diagram.Points.Add(new QuadrantPoint { Label = label, X = x, Y = y });
            }
        }

        return diagram;
    }
}
