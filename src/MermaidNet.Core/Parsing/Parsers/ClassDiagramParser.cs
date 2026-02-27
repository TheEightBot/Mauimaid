using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Class;
using MermaidNet.Core.Parsing.Grammar;

namespace MermaidNet.Core.Parsing.Parsers;

/// <summary>Parses <c>classDiagram</c> diagrams.</summary>
public sealed class ClassDiagramParser : IDiagramParser
{
    public DiagramType SupportedType => DiagramType.ClassDiagram;

    private ClassDiagram _diagram = null!;
    private TokenStream _stream = null!;

    public DiagramModel Parse(TokenStream stream)
    {
        _diagram = new ClassDiagram();
        _stream  = stream;

        _stream.SkipTrivia();
        if (_stream.Current.Type == TokenType.KwClassDiagram) _stream.Consume();

        ParseBody();
        return _diagram;
    }

    private void ParseBody()
    {
        while (!_stream.IsEnd)
        {
            _stream.SkipTrivia();
            if (_stream.IsEnd) break;

            var tok = _stream.Current;

            if (IsKeywordText("class"))    { ParseClassDeclaration(); continue; }
            if (IsKeywordText("namespace")){ ParseNamespace(); continue; }
            if (IsKeywordText("note"))     { _stream.ConsumeLine(); continue; }
            if (IsKeywordText("direction")){ _stream.ConsumeLine(); continue; }

            // Try relationship: ClassName <|-- ClassName : label
            if (!TryParseRelationship())
                _stream.ConsumeLine();
        }
    }

    private void ParseClassDeclaration()
    {
        _stream.Consume(); // class
        _stream.SkipWhitespace();
        string className = ReadWord();
        if (string.IsNullOrEmpty(className)) { _stream.ConsumeLine(); return; }

        var cls = EnsureClass(className);

        _stream.SkipWhitespace();

        // Optional alias: class Foo["Display Name"]
        if (_stream.Current.Type == TokenType.OpenBracket)
        {
            _stream.Consume();
            var sb = new System.Text.StringBuilder();
            while (!_stream.IsEnd && _stream.Current.Type != TokenType.CloseBracket && _stream.Current.Type != TokenType.Newline)
                sb.Append(_stream.Consume().Value);
            if (_stream.Current.Type == TokenType.CloseBracket) _stream.Consume();
            cls.Label = sb.ToString().Trim('"', ' ');
        }

        _stream.SkipWhitespace();

        // Classifier: <<interface>>, <<abstract>>, <<enumeration>>
        if (_stream.Current.Type == TokenType.OpenAngle && _stream.LookAhead().Type == TokenType.OpenAngle)
        {
            _stream.Consume(); _stream.Consume(); // <<
            string classifier = ReadUntil(TokenType.CloseAngle);
            if (_stream.Current.Type == TokenType.CloseAngle) _stream.Consume();
            if (_stream.Current.Type == TokenType.CloseAngle) _stream.Consume();
            cls.Classifier = classifier.Trim();
            if (cls.Classifier.Equals("interface", StringComparison.OrdinalIgnoreCase)) cls.IsInterface = true;
            if (cls.Classifier.Equals("abstract", StringComparison.OrdinalIgnoreCase))  cls.IsAbstract  = true;
        }

        _stream.SkipWhitespace();

        // Class body in braces
        if (_stream.Current.Type == TokenType.OpenBrace)
        {
            _stream.Consume(); // {
            ParseClassBody(cls);
        }
        else
        {
            SkipToLineEnd();
        }
    }

    private void ParseClassBody(ClassModel cls)
    {
        while (!_stream.IsEnd)
        {
            _stream.SkipTrivia();
            if (_stream.Current.Type is TokenType.CloseBrace or TokenType.Eof) { _stream.TryConsume(TokenType.CloseBrace); break; }

            string line = _stream.ConsumeLine().Trim();
            if (string.IsNullOrWhiteSpace(line)) continue;

            cls.Members.Add(ParseMember(line));
        }
    }

    private static ClassMember ParseMember(string line)
    {
        var member = new ClassMember();

        // Visibility prefix: +, -, #, ~
        if (line.Length > 0 && line[0] is '+' or '-' or '#' or '~')
        {
            member.Visibility = line[0] switch
            {
                '+' => ClassMemberVisibility.Public,
                '-' => ClassMemberVisibility.Private,
                '#' => ClassMemberVisibility.Protected,
                '~' => ClassMemberVisibility.Package,
                _   => ClassMemberVisibility.None,
            };
            line = line[1..].Trim();
        }

        // Method vs field (presence of parentheses)
        int parenIdx = line.IndexOf('(');
        if (parenIdx >= 0)
        {
            member.IsMethod = true;
            int closeIdx = line.IndexOf(')', parenIdx);
            member.Parameters = closeIdx > parenIdx ? line[(parenIdx + 1)..closeIdx] : string.Empty;
            member.Name = line[..parenIdx].Trim();
            if (closeIdx >= 0 && closeIdx + 1 < line.Length)
                member.Type = line[(closeIdx + 1)..].Trim().TrimStart(':').Trim();
        }
        else
        {
            // Type + Name or Name only
            var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2)
            {
                member.Type = parts[0];
                member.Name = parts[1];
            }
            else
            {
                member.Name = line;
            }
        }

        // Static / abstract suffix: $ / *
        if (member.Name.EndsWith('$')) { member.Name = member.Name[..^1]; member.IsStatic = true; }
        if (member.Name.EndsWith('*')) { member.Name = member.Name[..^1]; member.IsAbstract = true; }

        return member;
    }

    private bool TryParseRelationship()
    {
        int saved = _stream.Position;
        _stream.SkipWhitespace();

        string from = ReadWord();
        if (string.IsNullOrEmpty(from)) return false;

        _stream.SkipWhitespace();

        // Try to detect a relationship arrow
        var (relType, arrowStr) = PeekRelationship();
        if (relType == null) { _stream.Restore(saved); return false; }

        // Consume the arrow tokens
        ConsumeArrowText(arrowStr!);

        _stream.SkipWhitespace();
        string to = ReadWord();
        if (string.IsNullOrEmpty(to)) { _stream.Restore(saved); return false; }

        string? label = null;
        _stream.SkipWhitespace();
        if (_stream.Current.Type == TokenType.Colon)
        {
            _stream.Consume();
            label = _stream.ConsumeLine().Trim();
        }
        else SkipToLineEnd();

        EnsureClass(from);
        EnsureClass(to);

        _diagram.Relationships.Add(new ClassRelationship
        {
            FromId           = from,
            ToId             = to,
            RelationshipType = relType!.Value,
            Label            = label,
        });
        return true;
    }

    private (ClassRelationshipType?, string?) PeekRelationship()
    {
        // Look ahead for relationship arrow patterns
        // Pattern strings: <|-- --> *-- o-- <.. ..> ..|> --|>
        var sb = new System.Text.StringBuilder();
        int saved = _stream.Position;
        while (!_stream.IsEnd && _stream.Current.Type is not (TokenType.Newline or TokenType.Eof or TokenType.Whitespace or TokenType.Identifier or TokenType.QuotedString or TokenType.Colon))
            sb.Append(_stream.Consume().Value);
        string arrow = sb.ToString();
        _stream.Restore(saved);

        if (string.IsNullOrEmpty(arrow)) return (null, null);

        ClassRelationshipType rel = arrow switch
        {
            "<|--" or "--|>" => ClassRelationshipType.Inheritance,
            "*--" or "--*"   => ClassRelationshipType.Composition,
            "o--" or "--o"   => ClassRelationshipType.Aggregation,
            "-->"            => ClassRelationshipType.Association,
            "--"             => ClassRelationshipType.Link,
            "..>"            => ClassRelationshipType.Dependency,
            "..|>"           => ClassRelationshipType.Realization,
            _                => ClassRelationshipType.Link,
        };

        return (rel, arrow);
    }

    private void ConsumeArrowText(string arrow)
    {
        // Re-consume the same character sequence as the arrow
        int remaining = arrow.Length;
        while (remaining > 0 && !_stream.IsEnd)
        {
            string val = _stream.Current.Value;
            if (remaining >= val.Length)
            {
                _stream.Consume();
                remaining -= val.Length;
            }
            else break;
        }
    }

    private void ParseNamespace()
    {
        _stream.Consume(); // namespace
        _stream.SkipWhitespace();
        string nsName = ReadWord();
        SkipToLineEnd();

        var classIds = new List<string>();
        _stream.SkipTrivia();

        if (_stream.Current.Type == TokenType.OpenBrace)
        {
            _stream.Consume();
            while (!_stream.IsEnd && _stream.Current.Type != TokenType.CloseBrace)
            {
                _stream.SkipTrivia();
                if (_stream.Current.Type == TokenType.CloseBrace) break;
                string line = _stream.ConsumeLine().Trim();
                if (!string.IsNullOrWhiteSpace(line)) classIds.Add(line);
            }
            _stream.TryConsume(TokenType.CloseBrace);
        }

        _diagram.Namespaces[nsName] = classIds;
    }

    // ── Helpers ──────────────────────────────────────────────────────────────

    private ClassModel EnsureClass(string id)
    {
        if (!_diagram.Classes.TryGetValue(id, out var cls))
        {
            cls = new ClassModel { Id = id };
            _diagram.Classes[id] = cls;
        }
        return cls;
    }

    private string ReadWord()
    {
        var tok = _stream.Current;
        if (tok.Type is TokenType.Identifier or TokenType.QuotedString || IsAnyKeyword(tok.Type))
            return _stream.Consume().Value;
        return string.Empty;
    }

    private string ReadUntil(TokenType stopType)
    {
        var sb = new System.Text.StringBuilder();
        while (!_stream.IsEnd && _stream.Current.Type != stopType && _stream.Current.Type != TokenType.Newline)
            sb.Append(_stream.Consume().Value);
        return sb.ToString();
    }

    private void SkipToLineEnd()
    {
        while (!_stream.IsEnd && _stream.Current.Type is not (TokenType.Newline or TokenType.Eof))
            _stream.Consume();
    }

    private bool IsKeywordText(string text) =>
        _stream.Current.Value.Equals(text, StringComparison.OrdinalIgnoreCase);

    private static bool IsAnyKeyword(TokenType t) =>
        t is >= TokenType.KwFlowchart and <= TokenType.KwTreemap;
}
