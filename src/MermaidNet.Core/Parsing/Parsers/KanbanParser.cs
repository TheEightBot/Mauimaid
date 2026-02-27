using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Kanban;
using MermaidNet.Core.Parsing.Grammar;

namespace MermaidNet.Core.Parsing.Parsers;

/// <summary>Parses <c>kanban</c> diagrams.</summary>
public sealed class KanbanParser : IDiagramParser
{
    public DiagramType SupportedType => DiagramType.Kanban;

    public DiagramModel Parse(TokenStream stream)
    {
        var diagram = new KanbanDiagram();
        stream.SkipTrivia();
        if (stream.Current.Type == TokenType.KwKanban) stream.Consume();

        KanbanColumn? currentColumn = null;

        while (!stream.IsEnd)
        {
            stream.SkipTrivia();
            if (stream.IsEnd) break;

            int indent = 0;
            if (stream.Current.Type == TokenType.Whitespace)
            { string ws = stream.Consume().Value; indent = ws.Replace("\t", "  ").Length; }

            string line = stream.ConsumeLine().Trim();
            if (string.IsNullOrWhiteSpace(line)) continue;

            if (indent == 0)
            {
                // Column header: id[Label] or id
                string colId    = line;
                string? colLabel = null;
                int brS = line.IndexOf('['); int brE = line.IndexOf(']');
                if (brS >= 0 && brE > brS)
                { colId = line[..brS].Trim(); colLabel = line[(brS + 1)..brE]; }

                currentColumn = new KanbanColumn { Id = colId, Label = colLabel ?? colId };
                diagram.Columns.Add(currentColumn);
            }
            else if (currentColumn != null)
            {
                // Card: id[Text] or just text
                string cardId    = line;
                string? cardText = null;
                int brS = line.IndexOf('['); int brE = line.IndexOf(']');
                if (brS >= 0 && brE > brS)
                { cardId = line[..brS].Trim(); cardText = line[(brS + 1)..brE]; }

                currentColumn.Cards.Add(new KanbanCard { Id = cardId, Text = cardText ?? line });
            }
        }

        return diagram;
    }
}
