using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Timeline;
using MermaidNet.Core.Parsing.Grammar;

namespace MermaidNet.Core.Parsing.Parsers;

/// <summary>Parses <c>timeline</c> diagrams.</summary>
public sealed class TimelineParser : IDiagramParser
{
    public DiagramType SupportedType => DiagramType.Timeline;

    public DiagramModel Parse(TokenStream stream)
    {
        var diagram = new TimelineDiagram();
        stream.SkipTrivia();
        if (stream.Current.Type == TokenType.KwTimeline) stream.Consume();

        TimelineSection? currentSection = null;
        TimelinePeriod?  currentPeriod  = null;

        while (!stream.IsEnd)
        {
            stream.SkipTrivia();
            if (stream.IsEnd) break;

            // Measure indent
            int indent = 0;
            if (stream.Current.Type == TokenType.Whitespace)
            {
                string ws = stream.Consume().Value;
                indent = ws.Replace("\t", "    ").Length;
            }

            string line = stream.ConsumeLine().Trim();
            if (string.IsNullOrWhiteSpace(line)) continue;

            if (line.StartsWith("title", StringComparison.OrdinalIgnoreCase))
            { diagram.Title = line[5..].Trim(); continue; }

            if (line.StartsWith("section", StringComparison.OrdinalIgnoreCase))
            {
                currentSection = new TimelineSection { Title = line[7..].Trim() };
                diagram.Sections.Add(currentSection);
                currentPeriod = null;
                continue;
            }

            if (currentSection == null) { currentSection = new TimelineSection(); diagram.Sections.Add(currentSection); }

            if (indent == 0)
            {
                currentPeriod = new TimelinePeriod { Label = line };
                currentSection.Periods.Add(currentPeriod);
            }
            else
            {
                if (currentPeriod == null) { currentPeriod = new TimelinePeriod(); currentSection.Periods.Add(currentPeriod); }
                currentPeriod.Events.Add(new TimelineEvent { Text = line });
            }
        }

        return diagram;
    }
}
