using MermaidNet.Core.Models;
using MermaidNet.Core.Models.State;
using MermaidNet.Core.Parsing.Grammar;

namespace MermaidNet.Core.Parsing.Parsers;

/// <summary>Parses <c>stateDiagram</c> and <c>stateDiagram-v2</c> diagrams.</summary>
public sealed class StateDiagramParser : IDiagramParser
{
    private readonly bool _defaultIsV2;

    /// <summary>Creates a parser for <c>stateDiagram</c> (v1) by default.</summary>
    public StateDiagramParser() : this(isV2: false) { }

    /// <summary>Creates a parser pre-configured for the given version.</summary>
    public StateDiagramParser(bool isV2) => _defaultIsV2 = isV2;

    public DiagramType SupportedType => _defaultIsV2
        ? DiagramType.StateDiagramV2
        : DiagramType.StateDiagram;

    private TokenStream _stream = null!;

    public DiagramModel Parse(TokenStream stream)
    {
        _stream = stream;
        bool isV2 = _defaultIsV2;
        _stream.SkipTrivia();
        if (_stream.Current.Type == TokenType.KwStateDiagramV2) { isV2 = true; _stream.Consume(); }
        else if (_stream.Current.Type == TokenType.KwStateDiagram) _stream.Consume();

        var diagram = new StateDiagram { IsV2 = isV2 };
        ParseBody(diagram);
        return diagram;
    }

    private void ParseBody(StateDiagram diagram)
    {
        while (!_stream.IsEnd)
        {
            _stream.SkipTrivia();
            if (_stream.IsEnd) break;

            var tok = _stream.Current;
            if (IsKeywordText("end")) { _stream.Consume(); break; }
            if (IsKeywordText("note")) { _stream.ConsumeLine(); continue; }

            if (IsKeywordText("state"))
            {
                ParseStateDeclaration(diagram);
                continue;
            }

            if (!TryParseTransition(diagram))
                _stream.ConsumeLine();
        }
    }

    private void ParseStateDeclaration(StateDiagram diagram)
    {
        _stream.Consume(); // state
        _stream.SkipWhitespace();

        string name = ReadWord();
        if (string.IsNullOrEmpty(name)) { _stream.ConsumeLine(); return; }

        _stream.SkipWhitespace();

        // state X <<fork>> / <<join>> / <<choice>>
        if (_stream.Current.Type == TokenType.OpenAngle && _stream.LookAhead().Type == TokenType.OpenAngle)
        {
            _stream.Consume(); _stream.Consume();
            string specialStr = ReadUntilCloseAngle();
            var specialType = specialStr.Trim().ToLowerInvariant() switch
            {
                "fork"    => StateTransitionType.Fork,
                "join"    => StateTransitionType.Fork,
                "choice"  => StateTransitionType.Choice,
                "end"     => StateTransitionType.End,
                "history" => StateTransitionType.History,
                _         => StateTransitionType.Normal,
            };
            EnsureState(diagram, name).SpecialType = specialType;
            SkipToLineEnd();
            return;
        }

        // Composite: state "Label" as X { ... }
        string? label = null;
        if (_stream.Current.Type == TokenType.QuotedString)
        {
            label = _stream.Consume().Value;
            _stream.SkipWhitespace();
            if (IsKeywordText("as")) { _stream.Consume(); _stream.SkipWhitespace(); name = ReadWord(); }
        }

        _stream.SkipWhitespace();
        if (_stream.Current.Type == TokenType.OpenBrace)
        {
            _stream.Consume();
            var state = EnsureState(diagram, name);
            state.IsComposite = true;
            if (label != null) state.Label = label;
            var region = new StateDiagram { IsV2 = diagram.IsV2 };
            ParseBody(region);
            state.ConcurrentRegions.Add(region);
            return;
        }

        SkipToLineEnd();
    }

    private bool TryParseTransition(StateDiagram diagram)
    {
        int saved = _stream.Position;

        string from = ReadWord();
        if (string.IsNullOrEmpty(from)) return false;

        _stream.SkipWhitespace();
        if (_stream.Current.Type != TokenType.Arrow && _stream.Current.Type != TokenType.Line)
        {
            _stream.Restore(saved); return false;
        }
        _stream.Consume(); // arrow

        _stream.SkipWhitespace();
        string to = ReadWord();
        if (string.IsNullOrEmpty(to)) { _stream.Restore(saved); return false; }

        string? label = null;
        _stream.SkipWhitespace();
        if (_stream.Current.Type == TokenType.Colon) { _stream.Consume(); label = _stream.ConsumeLine().Trim(); }
        else SkipToLineEnd();

        EnsureState(diagram, from == "[*]" ? "[*]" : from);
        EnsureState(diagram, to   == "[*]" ? "[*]" : to);

        diagram.Transitions.Add(new StateTransition { FromId = from, ToId = to, Label = label });
        return true;
    }

    private static StateModel EnsureState(StateDiagram diagram, string id)
    {
        if (!diagram.States.TryGetValue(id, out var s))
        {
            s = new StateModel { Id = id };
            if (id == "[*]") { /* start/end pseudo */ }
            diagram.States[id] = s;
        }
        return s;
    }

    private string ReadWord()
    {
        _stream.SkipWhitespace();
        var tok = _stream.Current;
        // Handle [*] — start/end pseudo-state
        if (tok.Type == TokenType.OpenBracket)
        {
            int saved = _stream.Position;
            _stream.Consume(); // [
            if (_stream.Current.Value == "*") { _stream.Consume(); if (_stream.Current.Type == TokenType.CloseBracket) { _stream.Consume(); return "[*]"; } }
            _stream.Restore(saved);
            return string.Empty;
        }
        if (tok.Type is TokenType.Identifier or TokenType.QuotedString || IsAnyKeyword(tok.Type))
            return _stream.Consume().Value;
        return string.Empty;
    }

    private string ReadUntilCloseAngle()
    {
        var sb = new System.Text.StringBuilder();
        while (!_stream.IsEnd && _stream.Current.Type != TokenType.CloseAngle && _stream.Current.Type != TokenType.Newline)
            sb.Append(_stream.Consume().Value);
        if (_stream.Current.Type == TokenType.CloseAngle) _stream.Consume();
        if (_stream.Current.Type == TokenType.CloseAngle) _stream.Consume();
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
