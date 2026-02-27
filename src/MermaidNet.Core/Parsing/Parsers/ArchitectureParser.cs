using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Architecture;
using MermaidNet.Core.Parsing.Grammar;

namespace MermaidNet.Core.Parsing.Parsers;

/// <summary>Parses <c>architecture-beta</c> diagrams.</summary>
public sealed class ArchitectureParser : IDiagramParser
{
    public DiagramType SupportedType => DiagramType.ArchitectureDiagram;

    public DiagramModel Parse(TokenStream stream)
    {
        var diagram = new ArchitectureDiagram();
        stream.SkipTrivia();
        if (stream.Current.Type == TokenType.KwArchitecture) stream.Consume();

        while (!stream.IsEnd)
        {
            stream.SkipTrivia();
            if (stream.IsEnd) break;

            string line = stream.ConsumeLine().Trim();
            if (string.IsNullOrWhiteSpace(line)) continue;

            if (line.StartsWith("group ", StringComparison.OrdinalIgnoreCase))
            {
                ParseGroup(diagram, line[6..].Trim());
                continue;
            }

            if (line.StartsWith("service ", StringComparison.OrdinalIgnoreCase))
            {
                ParseService(diagram, line[8..].Trim());
                continue;
            }

            if (line.Contains("-->") || line.Contains("<--"))
            {
                ParseEdge(diagram, line);
            }
        }

        return diagram;
    }

    private static void ParseGroup(ArchitectureDiagram diagram, string rest)
    {
        // group id(icon)[Label] (in parentGroup)
        string id = ExtractId(rest);
        string? label = ExtractBracketContent(rest);
        diagram.Groups[id] = new ArchitectureGroup { Id = id, Label = label ?? id };
    }

    private static void ParseService(ArchitectureDiagram diagram, string rest)
    {
        // service id(icon)[Label] (in group)
        string id = ExtractId(rest);
        string? label = ExtractBracketContent(rest);
        diagram.Services[id] = new ArchitectureService { Id = id, Label = label ?? id };
    }

    private static void ParseEdge(ArchitectureDiagram diagram, string line)
    {
        // src:port --> dst:port
        var parts = line.Split(["-->", "<--"], StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length < 2) return;
        string src = parts[0].Trim().Split(':')[0];
        string dst = parts[1].Trim().Split(':')[0];
        diagram.Edges.Add(new ArchitectureEdge { SourceId = src, TargetId = dst });
    }

    private static string ExtractId(string text)
    {
        int paren = text.IndexOf('(');
        int space = text.IndexOf(' ');
        int end   = paren >= 0 ? paren : (space >= 0 ? space : text.Length);
        return text[..end].Trim();
    }

    private static string? ExtractBracketContent(string text)
    {
        int s = text.IndexOf('['); int e = text.IndexOf(']');
        return (s >= 0 && e > s) ? text[(s + 1)..e] : null;
    }
}
