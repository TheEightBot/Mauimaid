using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Sequence;
using MermaidNet.Core.Parsing.Grammar;

namespace MermaidNet.Core.Parsing.Parsers;

/// <summary>
/// Parses <c>sequenceDiagram</c> diagrams.
/// </summary>
public sealed class SequenceDiagramParser : IDiagramParser
{
    public DiagramType SupportedType => DiagramType.SequenceDiagram;

    private SequenceDiagram _diagram = null!;
    private TokenStream _stream = null!;
    private int _participantOrder;

    public DiagramModel Parse(TokenStream stream)
    {
        _diagram          = new SequenceDiagram();
        _stream           = stream;
        _participantOrder = 0;

        _stream.SkipTrivia();
        if (_stream.Current.Type == TokenType.KwSequenceDiagram)
            _stream.Consume();

        ParseBody(_diagram.Elements);
        return _diagram;
    }

    private void ParseBody(List<object> elements)
    {
        while (!_stream.IsEnd)
        {
            _stream.SkipTrivia();
            if (_stream.IsEnd) break;

            var tok = _stream.Current;

            // end keyword exits a fragment scope
            if (IsKeywordText("end"))  { _stream.Consume(); break; }
            if (IsKeywordText("else")) break; // let caller handle else

            if (IsKeywordText("autonumber"))
            {
                _stream.Consume();
                _diagram.AutoNumber = true;
                continue;
            }

            if (IsKeywordText("participant") || IsKeywordText("actor"))
            {
                ParseParticipant();
                continue;
            }

            if (IsKeywordText("note"))
            {
                var note = ParseNote();
                if (note != null) elements.Add(note);
                continue;
            }

            if (IsKeywordText("loop"))   { elements.Add(ParseFragment(FragmentType.Loop));     continue; }
            if (IsKeywordText("alt"))    { elements.Add(ParseFragment(FragmentType.Alt));      continue; }
            if (IsKeywordText("opt"))    { elements.Add(ParseFragment(FragmentType.Opt));      continue; }
            if (IsKeywordText("par"))    { elements.Add(ParseFragment(FragmentType.Par));      continue; }
            if (IsKeywordText("break"))  { elements.Add(ParseFragment(FragmentType.Break));    continue; }
            if (IsKeywordText("critical")){ elements.Add(ParseFragment(FragmentType.Critical)); continue; }

            if (IsKeywordText("activate") || IsKeywordText("deactivate"))
            {
                _stream.ConsumeLine();
                continue;
            }

            // Otherwise try to parse a message: From Arrow To : Label
            var msg = TryParseMessage();
            if (msg != null) { elements.Add(msg); continue; }

            _stream.ConsumeLine(); // skip unrecognized lines
        }
    }

    private void ParseParticipant()
    {
        bool isActor = _stream.Current.Value.Equals("actor", StringComparison.OrdinalIgnoreCase);
        _stream.Consume();
        _stream.SkipWhitespace();

        string id    = ReadWord();
        string? alias = null;

        _stream.SkipWhitespace();
        if (IsKeywordText("as"))
        {
            _stream.Consume();
            _stream.SkipWhitespace();
            alias = _stream.ConsumeLine().Trim();
        }

        if (!_diagram.Participants.Any(p => p.Id == id))
        {
            _diagram.Participants.Add(new SequenceParticipant
            {
                Id      = id,
                Alias   = alias,
                IsActor = isActor,
                Order   = _participantOrder++,
            });
        }
    }

    private SequenceNote? ParseNote()
    {
        _stream.Consume(); // note
        _stream.SkipWhitespace();

        NotePlacement placement = NotePlacement.RightOf;
        if (IsKeywordText("left"))       { _stream.Consume(); _stream.SkipWhitespace(); if (IsKeywordText("of")) _stream.Consume(); placement = NotePlacement.LeftOf; }
        else if (IsKeywordText("right")) { _stream.Consume(); _stream.SkipWhitespace(); if (IsKeywordText("of")) _stream.Consume(); placement = NotePlacement.RightOf; }
        else if (IsKeywordText("over"))  { _stream.Consume(); placement = NotePlacement.Over; }

        _stream.SkipWhitespace();
        string participantId = ReadWord();

        var note = new SequenceNote { Placement = placement, Text = null };
        note.ParticipantIds.Add(participantId);

        _stream.SkipWhitespace();
        if (_stream.Current.Type == TokenType.Colon)
        {
            _stream.Consume();
            note.Text = _stream.ConsumeLine().Trim();
        }
        else
        {
            _stream.ConsumeLine();
        }

        return note;
    }

    private SequenceFragment ParseFragment(FragmentType fragType)
    {
        _stream.Consume(); // keyword
        _stream.SkipWhitespace();
        string label = _stream.ConsumeLine().Trim();

        var fragment = new SequenceFragment { FragmentType = fragType, Label = label };

        // First operand
        var firstOperand = new FragmentOperand();
        ParseBody(firstOperand.Elements);
        fragment.Operands.Add(firstOperand);

        // Alt can have multiple else clauses
        while (fragType == FragmentType.Alt && IsKeywordText("else"))
        {
            _stream.Consume(); // else
            _stream.SkipWhitespace();
            string guard = _stream.ConsumeLine().Trim();
            var op = new FragmentOperand { Guard = guard };
            ParseBody(op.Elements);
            fragment.Operands.Add(op);
        }

        return fragment;
    }

    private SequenceMessage? TryParseMessage()
    {
        int saved = _stream.Position;
        _stream.SkipWhitespace();

        string from = ReadWord();
        if (string.IsNullOrEmpty(from)) { _stream.Restore(saved); return null; }

        _stream.SkipWhitespace();
        if (!IsArrowToken(_stream.Current.Type)) { _stream.Restore(saved); return null; }

        var arrowTok = _stream.Consume();
        MessageArrowType arrowType = MapArrow(arrowTok.Value);

        _stream.SkipWhitespace();
        string to = ReadWord();
        if (string.IsNullOrEmpty(to)) { _stream.Restore(saved); return null; }

        string? label = null;
        _stream.SkipWhitespace();
        if (_stream.Current.Type == TokenType.Colon)
        {
            _stream.Consume();
            label = _stream.ConsumeLine().Trim();
        }

        EnsureParticipant(from);
        EnsureParticipant(to);

        return new SequenceMessage { FromId = from, ToId = to, Label = label, ArrowType = arrowType };
    }

    private void EnsureParticipant(string id)
    {
        if (!_diagram.Participants.Any(p => p.Id == id))
            _diagram.Participants.Add(new SequenceParticipant { Id = id, Order = _participantOrder++ });
    }

    private string ReadWord()
    {
        var tok = _stream.Current;
        if (tok.Type is TokenType.Identifier or TokenType.QuotedString || IsAnyKeyword(tok.Type))
            return _stream.Consume().Value;
        return string.Empty;
    }

    private bool IsKeywordText(string text) =>
        _stream.Current.Value.Equals(text, StringComparison.OrdinalIgnoreCase);

    private static bool IsArrowToken(TokenType t) =>
        t is TokenType.Arrow or TokenType.OpenArrow or TokenType.DotArrow
         or TokenType.Line or TokenType.DotLine or TokenType.CrossEdge or TokenType.CircleEdge;

    private static bool IsAnyKeyword(TokenType t) =>
        t is >= TokenType.KwFlowchart and <= TokenType.KwTreemap;

    private static MessageArrowType MapArrow(string arrow) => arrow switch
    {
        "->>"  => MessageArrowType.SolidOpen,
        "-->>" => MessageArrowType.DashedOpen,
        "->"   => MessageArrowType.SolidFilled,
        "-->"  => MessageArrowType.DashedFilled,
        "-x"   => MessageArrowType.SolidCross,
        "--x"  => MessageArrowType.DashedCross,
        "-)"   => MessageArrowType.SolidPoint,
        "--)"  => MessageArrowType.DashedPoint,
        _      => MessageArrowType.SolidFilled,
    };
}
