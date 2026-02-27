using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Pie;
using MermaidNet.Core.Parsing.Grammar;

namespace MermaidNet.Core.Parsing.Parsers;

/// <summary>Parses <c>pie</c> diagrams.</summary>
public sealed class PieParser : IDiagramParser
{
    public DiagramType SupportedType => DiagramType.PieChart;

    public DiagramModel Parse(TokenStream stream)
    {
        var diagram = new PieDiagram();
        stream.SkipTrivia();
        if (stream.Current.Type == TokenType.KwPie) stream.Consume();

        stream.SkipWhitespace();
        // Optional showData
        if (stream.Current.Type == TokenType.Identifier &&
            stream.Current.Value.Equals("showData", StringComparison.OrdinalIgnoreCase))
        { diagram.ShowData = true; stream.Consume(); }

        stream.SkipWhitespace();
        // Optional title
        if (stream.Current.Type == TokenType.Identifier &&
            stream.Current.Value.Equals("title", StringComparison.OrdinalIgnoreCase))
        { stream.Consume(); diagram.Title = stream.ConsumeLine().Trim(); }

        while (!stream.IsEnd)
        {
            stream.SkipTrivia();
            if (stream.IsEnd) break;

            string label = string.Empty;
            if (stream.Current.Type == TokenType.QuotedString)
                label = stream.Consume().Value;
            else { stream.ConsumeLine(); continue; }

            stream.SkipWhitespace();
            if (stream.Current.Type != TokenType.Colon) { stream.ConsumeLine(); continue; }
            stream.Consume();
            stream.SkipWhitespace();

            if (stream.Current.Type != TokenType.Number) { stream.ConsumeLine(); continue; }
            double value = double.Parse(stream.Consume().Value, System.Globalization.CultureInfo.InvariantCulture);

            diagram.Sections.Add(new PieSection { Label = label, Value = value });
            stream.ConsumeLine();
        }

        return diagram;
    }
}
