using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Radar;
using MermaidNet.Core.Parsing.Grammar;

namespace MermaidNet.Core.Parsing.Parsers;

/// <summary>Parses <c>radar-beta</c> diagrams.</summary>
public sealed class RadarParser : IDiagramParser
{
    public DiagramType SupportedType => DiagramType.RadarChart;

    public DiagramModel Parse(TokenStream stream)
    {
        var diagram = new RadarDiagram();
        stream.SkipTrivia();
        if (stream.Current.Type == TokenType.KwRadar) stream.Consume();

        while (!stream.IsEnd)
        {
            stream.SkipTrivia();
            if (stream.IsEnd) break;

            string line = stream.ConsumeLine().Trim();
            if (string.IsNullOrWhiteSpace(line)) continue;

            if (line.StartsWith("title", StringComparison.OrdinalIgnoreCase))
            { diagram.Title = line[5..].Trim(); continue; }

            // axis: Axis1, Axis2, Axis3
            if (line.StartsWith("axis", StringComparison.OrdinalIgnoreCase))
            {
                string rest = line[4..].Trim();
                foreach (var a in rest.Split(',', StringSplitOptions.TrimEntries))
                    diagram.Axes.Add(a.Trim('"'));
                continue;
            }

            // Dataset: "Label": [v1, v2, v3]
            int colonIdx = line.IndexOf(':');
            int brS = line.IndexOf('['); int brE = line.IndexOf(']');
            if (colonIdx >= 0 && brS > colonIdx && brE > brS)
            {
                string dsLabel = line[..colonIdx].Trim().Trim('"');
                var ds = new RadarDataset { Label = dsLabel };
                foreach (var v in line[(brS + 1)..brE].Split(',', StringSplitOptions.TrimEntries))
                    if (double.TryParse(v, System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out double dv))
                        ds.Values.Add(dv);
                diagram.Datasets.Add(ds);
            }
        }

        return diagram;
    }
}
