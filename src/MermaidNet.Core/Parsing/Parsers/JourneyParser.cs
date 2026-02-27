using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Journey;
using MermaidNet.Core.Parsing.Grammar;

namespace MermaidNet.Core.Parsing.Parsers;

/// <summary>Parses user <c>journey</c> diagrams.</summary>
public sealed class JourneyParser : IDiagramParser
{
    public DiagramType SupportedType => DiagramType.UserJourney;

    public DiagramModel Parse(TokenStream stream)
    {
        var diagram = new JourneyDiagram();
        stream.SkipTrivia();
        if (stream.Current.Type == TokenType.KwJourney) stream.Consume();

        JourneySection? currentSection = null;

        while (!stream.IsEnd)
        {
            stream.SkipTrivia();
            if (stream.IsEnd) break;

            string line = stream.ConsumeLine().Trim();
            if (string.IsNullOrWhiteSpace(line)) continue;

            if (line.StartsWith("title", StringComparison.OrdinalIgnoreCase))
            { diagram.Title = line[5..].Trim(); continue; }

            if (line.StartsWith("section", StringComparison.OrdinalIgnoreCase))
            {
                currentSection = new JourneySection { Title = line[7..].Trim() };
                diagram.Sections.Add(currentSection);
                continue;
            }

            // Task: description: score: actor1, actor2
            int colonIdx = line.IndexOf(':');
            if (colonIdx < 0) continue;
            string desc  = line[..colonIdx].Trim();
            string rest  = line[(colonIdx + 1)..].Trim();

            var task = new JourneyTask { Description = desc };
            var parts = rest.Split(':', 2, StringSplitOptions.TrimEntries);
            if (parts.Length >= 1 && int.TryParse(parts[0], out int score))
                task.Score = score;
            if (parts.Length >= 2)
                foreach (var actor in parts[1].Split(',', StringSplitOptions.TrimEntries))
                {
                    task.Actors.Add(actor);
                    if (!diagram.Actors.Contains(actor)) diagram.Actors.Add(actor);
                }

            if (currentSection == null) { currentSection = new JourneySection(); diagram.Sections.Add(currentSection); }
            currentSection.Tasks.Add(task);
        }

        return diagram;
    }
}
