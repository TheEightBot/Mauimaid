using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Mindmap;
using MermaidNet.Core.Parsing.Grammar;

namespace MermaidNet.Core.Parsing.Parsers;

/// <summary>Parses <c>mindmap</c> diagrams (indentation-based tree).</summary>
public sealed class MindmapParser : IDiagramParser
{
    public DiagramType SupportedType => DiagramType.Mindmap;

    public DiagramModel Parse(TokenStream stream)
    {
        var diagram = new MindmapDiagram();
        stream.SkipTrivia();
        if (stream.Current.Type == TokenType.KwMindmap) stream.Consume();

        // Collect remaining source and parse indentation-based tree
        var lines = new List<(int Indent, string Text)>();
        while (!stream.IsEnd)
        {
            if (stream.Current.Type == TokenType.Newline) { stream.Consume(); continue; }
            if (stream.Current.Type == TokenType.Eof) break;

            // Count leading whitespace
            int indent = 0;
            if (stream.Current.Type == TokenType.Whitespace)
            {
                string ws = stream.Consume().Value;
                indent = ws.Replace("\t", "    ").Length;
            }

            string text = stream.ConsumeLine().Trim();
            if (!string.IsNullOrWhiteSpace(text))
                lines.Add((indent, text));
        }

        if (lines.Count == 0) return diagram;

        diagram.Root = BuildTree(lines, 0, lines.Count, 0).node;
        return diagram;
    }

    private static (MindmapNode node, int consumed) BuildTree(
        List<(int Indent, string Text)> lines, int start, int end, int depth)
    {
        var node = CreateNode(lines[start].Text, depth);
        int i = start + 1;
        int parentIndent = lines[start].Indent;

        while (i < end)
        {
            int childIndent = lines[i].Indent;
            if (childIndent <= parentIndent) break;

            var (child, consumed) = BuildTree(lines, i, end, depth + 1);
            node.Children.Add(child);
            i += consumed;
        }

        return (node, i - start);
    }

    private static MindmapNode CreateNode(string text, int depth)
    {
        var node = new MindmapNode { Depth = depth };
        // Detect shape from brackets: ((circle)), (rounded), [square], {hexagon}, ))bang((, )cloud(
        if (text.StartsWith("((") && text.EndsWith("))"))
        { node.Shape = MindmapNodeShape.Circle; node.Label = text[2..^2]; }
        else if (text.StartsWith('(') && text.EndsWith(')'))
        { node.Shape = MindmapNodeShape.RoundedSquare; node.Label = text[1..^1]; }
        else if (text.StartsWith('[') && text.EndsWith(']'))
        { node.Shape = MindmapNodeShape.Square; node.Label = text[1..^1]; }
        else if (text.StartsWith('{') && text.EndsWith('}'))
        { node.Shape = MindmapNodeShape.Hexagon; node.Label = text[1..^1]; }
        else
        { node.Shape = MindmapNodeShape.Default; node.Label = text; }

        node.Id = node.Label ?? text;
        return node;
    }
}
