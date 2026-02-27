using MermaidNet.Core.Models;
using MermaidNet.Core.Models.C4;
using MermaidNet.Core.Parsing.Grammar;

namespace MermaidNet.Core.Parsing.Parsers;

/// <summary>Parses C4 diagram variants (C4Context, C4Container, C4Component, C4Dynamic, C4Deployment).</summary>
public sealed class C4DiagramParser : IDiagramParser
{
    private readonly DiagramType _type;

    public C4DiagramParser(DiagramType type) => _type = type;
    public DiagramType SupportedType => _type;

    public DiagramModel Parse(TokenStream stream)
    {
        var diagram = new C4Diagram
        {
            Kind = _type switch
            {
                DiagramType.C4Container  => C4DiagramKind.Container,
                DiagramType.C4Component  => C4DiagramKind.Component,
                DiagramType.C4Dynamic    => C4DiagramKind.Dynamic,
                DiagramType.C4Deployment => C4DiagramKind.Deployment,
                _                        => C4DiagramKind.Context,
            }
        };

        stream.SkipTrivia();
        // Consume keyword token
        stream.Consume();

        while (!stream.IsEnd)
        {
            stream.SkipTrivia();
            if (stream.IsEnd) break;
            // Consume line-by-line: each C4 macro call
            string line = stream.ConsumeLine().Trim();
            if (string.IsNullOrWhiteSpace(line)) continue;
            ParseC4Line(diagram, line);
        }

        return diagram;
    }

    private static void ParseC4Line(C4Diagram diagram, string line)
    {
        // Simplified: extract macro name and first argument as element id
        int parenIdx = line.IndexOf('(');
        if (parenIdx < 0) return;

        string macro = line[..parenIdx].Trim();
        string args  = line[(parenIdx + 1)..].TrimEnd(')');

        var parts = SplitArgs(args);
        if (parts.Count == 0) return;

        string id = parts[0].Trim('"');

        C4ElementType elementType = macro.ToUpperInvariant() switch
        {
            "PERSON" or "PERSON_EXT" => C4ElementType.Person,
            "SYSTEM" or "SYSTEM_EXT" => C4ElementType.System,
            "SYSTEMDB" or "SYSTEMDB_EXT" => C4ElementType.SystemDb,
            "CONTAINER" or "CONTAINERDB" => C4ElementType.Container,
            "COMPONENT" or "COMPONENTDB" => C4ElementType.Component,
            "BOUNDARY" or "ENTERPRISE_BOUNDARY" or "SYSTEM_BOUNDARY" or "CONTAINER_BOUNDARY" => C4ElementType.Boundary,
            _ => C4ElementType.System,
        };

        if (macro.Contains("Rel", StringComparison.OrdinalIgnoreCase) || macro.StartsWith("Rel", StringComparison.OrdinalIgnoreCase))
        {
            if (parts.Count >= 2)
                diagram.Relationships.Add(new C4Relationship
                {
                    FromId = parts[0].Trim('"'),
                    ToId   = parts[1].Trim('"'),
                    Label  = parts.Count >= 3 ? parts[2].Trim('"') : null,
                });
            return;
        }

        diagram.Elements[id] = new C4Element
        {
            Id          = id,
            Label       = parts.Count >= 2 ? parts[1].Trim('"') : id,
            Description = parts.Count >= 3 ? parts[2].Trim('"') : null,
            ElementType = elementType,
        };
    }

    private static List<string> SplitArgs(string args)
    {
        var result = new List<string>();
        int depth = 0;
        var current = new System.Text.StringBuilder();
        bool inQuote = false;
        foreach (char c in args)
        {
            if (c == '"') inQuote = !inQuote;
            if (!inQuote && c == '(') depth++;
            if (!inQuote && c == ')') depth--;
            if (!inQuote && c == ',' && depth == 0) { result.Add(current.ToString().Trim()); current.Clear(); continue; }
            current.Append(c);
        }
        if (current.Length > 0) result.Add(current.ToString().Trim());
        return result;
    }
}
