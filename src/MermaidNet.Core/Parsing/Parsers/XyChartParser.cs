using MermaidNet.Core.Models;
using MermaidNet.Core.Models.XyChart;
using MermaidNet.Core.Parsing.Grammar;

namespace MermaidNet.Core.Parsing.Parsers;

/// <summary>Parses <c>xychart-beta</c> diagrams.</summary>
public sealed class XyChartParser : IDiagramParser
{
    public DiagramType SupportedType => DiagramType.XyChart;

    public DiagramModel Parse(TokenStream stream)
    {
        var diagram = new XyChartDiagram();
        stream.SkipTrivia();
        if (stream.Current.Type == TokenType.KwXyChart) stream.Consume();

        // Optional horizontal
        stream.SkipWhitespace();
        if (stream.Current.Type == TokenType.Identifier &&
            stream.Current.Value.Equals("horizontal", StringComparison.OrdinalIgnoreCase))
        { diagram.IsHorizontal = true; stream.Consume(); }

        stream.ConsumeLine();

        while (!stream.IsEnd)
        {
            stream.SkipTrivia();
            if (stream.IsEnd) break;

            string line = stream.ConsumeLine().Trim();
            if (string.IsNullOrWhiteSpace(line)) continue;

            if (line.StartsWith("title", StringComparison.OrdinalIgnoreCase))
            { diagram.Title = line[5..].Trim().Trim('"'); continue; }

            if (line.StartsWith("x-axis", StringComparison.OrdinalIgnoreCase))
            {
                string rest = line[6..].Trim();
                // x-axis "Label" [cat1, cat2] or x-axis min --> max
                int brStart = rest.IndexOf('[');
                int brEnd   = rest.IndexOf(']');
                if (brStart >= 0 && brEnd > brStart)
                {
                    diagram.XAxisLabel = rest[..brStart].Trim().Trim('"');
                    string cats = rest[(brStart + 1)..brEnd];
                    foreach (var c in cats.Split(',', StringSplitOptions.TrimEntries))
                        diagram.XAxisCategories.Add(c.Trim('"'));
                }
                else { diagram.XAxisLabel = rest.Trim('"'); }
                continue;
            }

            if (line.StartsWith("y-axis", StringComparison.OrdinalIgnoreCase))
            {
                string rest = line[6..].Trim();
                int arrowIdx = rest.IndexOf("-->", StringComparison.Ordinal);
                if (arrowIdx >= 0)
                {
                    if (double.TryParse(rest[..arrowIdx].Trim(), System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out double minV)) diagram.YAxisMin = minV;
                    if (double.TryParse(rest[(arrowIdx + 3)..].Trim(), System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out double maxV)) diagram.YAxisMax = maxV;
                }
                else { diagram.YAxisLabel = rest.Trim('"'); }
                continue;
            }

            if (line.StartsWith("bar", StringComparison.OrdinalIgnoreCase) ||
                line.StartsWith("line", StringComparison.OrdinalIgnoreCase))
            {
                var seriesType = line.StartsWith("bar") ? XyChartType.Bar : XyChartType.Line;
                var series = new XyChartSeries { ChartType = seriesType };
                int brS = line.IndexOf('['); int brE = line.IndexOf(']');
                if (brS >= 0 && brE > brS)
                    foreach (var v in line[(brS + 1)..brE].Split(',', StringSplitOptions.TrimEntries))
                        if (double.TryParse(v, System.Globalization.NumberStyles.Any,
                            System.Globalization.CultureInfo.InvariantCulture, out double dv))
                            series.Data.Add(dv);
                diagram.Series.Add(series);
                continue;
            }
        }

        return diagram;
    }
}
