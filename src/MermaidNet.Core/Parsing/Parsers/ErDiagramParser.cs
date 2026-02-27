using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Er;
using MermaidNet.Core.Parsing.Grammar;

namespace MermaidNet.Core.Parsing.Parsers;

/// <summary>Parses <c>erDiagram</c> diagrams.</summary>
public sealed class ErDiagramParser : IDiagramParser
{
    public DiagramType SupportedType => DiagramType.ErDiagram;
    private ErDiagram _diagram = null!;
    private TokenStream _stream = null!;

    public DiagramModel Parse(TokenStream stream)
    {
        _diagram = new ErDiagram();
        _stream  = stream;
        _stream.SkipTrivia();
        if (_stream.Current.Type == TokenType.KwErDiagram) _stream.Consume();
        ParseBody();
        return _diagram;
    }

    private void ParseBody()
    {
        while (!_stream.IsEnd)
        {
            _stream.SkipTrivia();
            if (_stream.IsEnd) break;

            // Try entity with body: ENTITY { ... }
            string entityName = ReadWord();
            if (string.IsNullOrEmpty(entityName)) { _stream.ConsumeLine(); continue; }

            _stream.SkipWhitespace();

            // Relationship: ENTITY ||--o{ ENTITY2 : label
            if (IsCardinality(_stream.Current))
            {
                ParseRelationship(entityName);
                continue;
            }

            // Entity body: { attributes }
            if (_stream.Current.Type == TokenType.OpenBrace)
            {
                _stream.Consume();
                var entity = EnsureEntity(entityName);
                ParseEntityBody(entity);
                continue;
            }

            EnsureEntity(entityName);
            SkipToLineEnd();
        }
    }

    private void ParseRelationship(string from)
    {
        ErCardinality sourceCard = ParseCardinality();
        _stream.SkipWhitespace();

        // -- / ..
        if (_stream.Current.Type is TokenType.Line or TokenType.DotLine) _stream.Consume();

        ErCardinality targetCard = ParseCardinality();
        _stream.SkipWhitespace();

        string to = ReadWord();
        EnsureEntity(from);
        EnsureEntity(to);

        string? label = null;
        _stream.SkipWhitespace();
        if (_stream.Current.Type == TokenType.Colon) { _stream.Consume(); label = _stream.ConsumeLine().Trim().Trim('"'); }
        else SkipToLineEnd();

        _diagram.Relationships.Add(new ErRelationship
        {
            FromEntity        = from,
            ToEntity          = to,
            SourceCardinality = sourceCard,
            TargetCardinality = targetCard,
            Label             = label,
            IsIdentifying     = true,
        });
    }

    private void ParseEntityBody(ErEntity entity)
    {
        while (!_stream.IsEnd)
        {
            _stream.SkipTrivia();
            if (_stream.Current.Type is TokenType.CloseBrace or TokenType.Eof) { _stream.TryConsume(TokenType.CloseBrace); break; }

            string typePart = ReadWord();
            if (string.IsNullOrEmpty(typePart)) { _stream.ConsumeLine(); continue; }

            _stream.SkipWhitespace();
            string namePart = ReadWord();
            if (string.IsNullOrEmpty(namePart)) { entity.Attributes.Add(new ErAttribute { Name = typePart }); SkipToLineEnd(); continue; }

            var attr = new ErAttribute { Type = typePart, Name = namePart };

            _stream.SkipWhitespace();
            // Optional key qualifiers: PK, FK, UK
            while (_stream.Current.Type == TokenType.Identifier)
            {
                string qualifier = _stream.Current.Value.ToUpperInvariant();
                if (qualifier == "PK") { attr.IsPrimaryKey = true; _stream.Consume(); }
                else if (qualifier == "FK") { attr.IsForeignKey = true; _stream.Consume(); }
                else if (qualifier == "UK") { attr.IsUnique = true; _stream.Consume(); }
                else break;
                _stream.SkipWhitespace();
            }

            // Optional comment
            if (_stream.Current.Type == TokenType.QuotedString)
                attr.Comment = _stream.Consume().Value;

            entity.Attributes.Add(attr);
            SkipToLineEnd();
        }
    }

    private ErCardinality ParseCardinality()
    {
        string raw = ReadCardinalityChars();
        return raw switch
        {
            "||" or "|" => ErCardinality.ExactlyOne,
            "o|" or "|o" => ErCardinality.OneOrZero,
            "o{" or "}o" => ErCardinality.ZeroOrMore,
            "|{" or "}|" => ErCardinality.OneOrMore,
            _ => ErCardinality.ExactlyOne,
        };
    }

    private string ReadCardinalityChars()
    {
        var sb = new System.Text.StringBuilder();
        while (!_stream.IsEnd && _stream.Current.Type is TokenType.Pipe or TokenType.OpenBrace or TokenType.CloseBrace or TokenType.Identifier)
        {
            var tok = _stream.Current;
            if (tok.Type == TokenType.Identifier && tok.Value is not ("o" or "O")) break;
            sb.Append(_stream.Consume().Value);
            if (sb.Length >= 3) break;
        }
        return sb.ToString();
    }

    private static bool IsCardinality(Token tok) =>
        tok.Type is TokenType.Pipe or TokenType.OpenBrace or TokenType.CloseBrace
        || (tok.Type == TokenType.Identifier && tok.Value is "o" or "O");

    private ErEntity EnsureEntity(string name)
    {
        if (!_diagram.Entities.TryGetValue(name, out var e)) { e = new ErEntity { Name = name }; _diagram.Entities[name] = e; }
        return e;
    }

    private string ReadWord()
    {
        var tok = _stream.Current;
        if (tok.Type is TokenType.Identifier or TokenType.QuotedString || IsAnyKeyword(tok.Type))
            return _stream.Consume().Value;
        return string.Empty;
    }

    private void SkipToLineEnd()
    {
        while (!_stream.IsEnd && _stream.Current.Type is not (TokenType.Newline or TokenType.Eof))
            _stream.Consume();
    }

    private static bool IsAnyKeyword(TokenType t) => t is >= TokenType.KwFlowchart and <= TokenType.KwTreemap;
}
