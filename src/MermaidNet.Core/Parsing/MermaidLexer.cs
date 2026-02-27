using System.Text;

namespace MermaidNet.Core.Parsing;

/// <summary>
/// Converts raw Mermaid source text into a flat list of <see cref="Token"/> objects.
/// The lexer is a single-pass, character-by-character scanner that is intentionally
/// lenient — unknown character sequences are emitted as <see cref="TokenType.Identifier"/>
/// tokens rather than throwing, giving diagram-specific parsers the opportunity to
/// interpret them.
/// </summary>
public sealed class MermaidLexer
{
    // ── Keyword table ────────────────────────────────────────────────────────
    private static readonly Dictionary<string, TokenType> _keywords =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["flowchart"]          = TokenType.KwFlowchart,
            ["graph"]              = TokenType.KwFlowchart,
            ["sequencediagram"]    = TokenType.KwSequenceDiagram,
            ["classdiagram"]       = TokenType.KwClassDiagram,
            ["statediagram"]       = TokenType.KwStateDiagram,
            ["statediagram-v2"]    = TokenType.KwStateDiagramV2,
            ["erdiagram"]          = TokenType.KwErDiagram,
            ["journey"]            = TokenType.KwJourney,
            ["gantt"]              = TokenType.KwGantt,
            ["pie"]                = TokenType.KwPie,
            ["quadrantchart"]      = TokenType.KwQuadrantChart,
            ["requirementdiagram"] = TokenType.KwRequirementDiagram,
            ["gitgraph"]           = TokenType.KwGitGraph,
            ["c4context"]          = TokenType.KwC4Context,
            ["c4container"]        = TokenType.KwC4Container,
            ["c4component"]        = TokenType.KwC4Component,
            ["c4dynamic"]          = TokenType.KwC4Dynamic,
            ["c4deployment"]       = TokenType.KwC4Deployment,
            ["mindmap"]            = TokenType.KwMindmap,
            ["timeline"]           = TokenType.KwTimeline,
            ["zenuml"]             = TokenType.KwZenUml,
            ["sankey-beta"]        = TokenType.KwSankey,
            ["xychart-beta"]       = TokenType.KwXyChart,
            ["block-beta"]         = TokenType.KwBlock,
            ["packet-beta"]        = TokenType.KwPacket,
            ["kanban"]             = TokenType.KwKanban,
            ["architecture-beta"]  = TokenType.KwArchitecture,
            ["radar-beta"]         = TokenType.KwRadar,
            ["treemap-beta"]       = TokenType.KwTreemap,
        };

    private readonly string _source;
    private int _pos;
    private int _line;
    private int _column;

    private MermaidLexer(string source)
    {
        _source = source;
        _pos    = 0;
        _line   = 1;
        _column = 1;
    }

    // ── Public API ───────────────────────────────────────────────────────────

    /// <summary>
    /// Tokenizes <paramref name="source"/> and returns an immutable token list.
    /// The list always ends with a single <see cref="TokenType.Eof"/> token.
    /// </summary>
    public static IReadOnlyList<Token> Tokenize(string source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return new MermaidLexer(source).ScanAll();
    }

    // ── Scanning ─────────────────────────────────────────────────────────────

    private List<Token> ScanAll()
    {
        var tokens = new List<Token>();

        while (_pos < _source.Length)
        {
            var tok = ScanNext();
            if (tok.HasValue)
                tokens.Add(tok.Value);
        }

        tokens.Add(new Token(TokenType.Eof, string.Empty, _line, _column));
        return tokens;
    }

    private Token? ScanNext()
    {
        char c = Peek();

        // Front-matter fence ---
        if (c == '-' && PeekAt(1) == '-' && PeekAt(2) == '-' && (_pos == 0 || IsStartOfLine()))
            return ScanFrontMatterFence();

        // %% comment or directive
        if (c == '%' && PeekAt(1) == '%')
            return ScanPercentComment();

        // Newline
        if (c == '\r' || c == '\n')
            return ScanNewline();

        // Whitespace (inline)
        if (c == ' ' || c == '\t')
            return ScanWhitespace();

        // Quoted string
        if (c == '"')
            return ScanQuotedString();

        // Number
        if (char.IsDigit(c) || (c == '-' && char.IsDigit(PeekAt(1))))
            return ScanNumber();

        // Arrow / edge sequences starting with dashes or equals
        if (c == '-' || c == '=' || c == '~' || c == '.')
            return ScanArrowOrLine();

        // Identifiers / keywords (word chars + hyphen for compound keywords like sankey-beta)
        if (char.IsLetter(c) || c == '_')
            return ScanIdentifier();

        // Single-character punctuation
        return ScanPunctuation();
    }

    private Token ScanFrontMatterFence()
    {
        int startLine = _line, startCol = _column;
        Advance(); Advance(); Advance(); // consume ---
        return new Token(TokenType.FrontMatterFence, "---", startLine, startCol);
    }

    private Token ScanPercentComment()
    {
        int startLine = _line, startCol = _column;
        Advance(); Advance(); // consume %%

        // Check for directive %%{ ... }%%
        if (Peek() == '{')
        {
            var sb = new StringBuilder("%%");
            while (_pos < _source.Length)
            {
                if (Peek() == '}' && PeekAt(1) == '%' && PeekAt(2) == '%')
                {
                    sb.Append(Advance()); // }
                    sb.Append(Advance()); // %
                    sb.Append(Advance()); // %
                    break;
                }
                sb.Append(Advance());
            }
            return new Token(TokenType.Directive, sb.ToString(), startLine, startCol);
        }

        // Regular %% comment — consume to end of line
        var comment = new StringBuilder("%%");
        while (_pos < _source.Length && Peek() != '\r' && Peek() != '\n')
            comment.Append(Advance());

        return new Token(TokenType.Comment, comment.ToString(), startLine, startCol);
    }

    private Token ScanNewline()
    {
        int startLine = _line, startCol = _column;
        char c = Advance();
        if (c == '\r' && Peek() == '\n')
            Advance(); // consume \r\n as one newline
        return new Token(TokenType.Newline, "\n", startLine, startCol);
    }

    private Token ScanWhitespace()
    {
        int startLine = _line, startCol = _column;
        var sb = new StringBuilder();
        while (_pos < _source.Length && (Peek() == ' ' || Peek() == '\t'))
            sb.Append(Advance());
        return new Token(TokenType.Whitespace, sb.ToString(), startLine, startCol);
    }

    private Token ScanQuotedString()
    {
        int startLine = _line, startCol = _column;
        Advance(); // opening "
        var sb = new StringBuilder();
        while (_pos < _source.Length && Peek() != '"')
        {
            if (Peek() == '\\' && _pos + 1 < _source.Length)
            {
                Advance(); // skip backslash
                sb.Append(Advance());
            }
            else
            {
                sb.Append(Advance());
            }
        }
        if (Peek() == '"') Advance(); // closing "
        return new Token(TokenType.QuotedString, sb.ToString(), startLine, startCol);
    }

    private Token ScanNumber()
    {
        int startLine = _line, startCol = _column;
        var sb = new StringBuilder();
        if (Peek() == '-') sb.Append(Advance());
        while (_pos < _source.Length && (char.IsDigit(Peek()) || Peek() == '.'))
            sb.Append(Advance());
        return new Token(TokenType.Number, sb.ToString(), startLine, startCol);
    }

    private Token ScanIdentifier()
    {
        int startLine = _line, startCol = _column;
        var sb = new StringBuilder();
        // Allow letters, digits, underscore, and hyphens (for compound keywords like sankey-beta)
        while (_pos < _source.Length && (char.IsLetterOrDigit(Peek()) || Peek() == '_' || Peek() == '-'))
            sb.Append(Advance());

        string word = sb.ToString();

        // Keyword lookup
        if (_keywords.TryGetValue(word, out var kwType))
            return new Token(kwType, word, startLine, startCol);

        return new Token(TokenType.Identifier, word, startLine, startCol);
    }

    private Token ScanArrowOrLine()
    {
        int startLine = _line, startCol = _column;
        var sb = new StringBuilder();

        // Consume a run of -, =, ~, ., > < o x characters that make up arrows
        while (_pos < _source.Length)
        {
            char c = Peek();
            if (c is '-' or '=' or '~' or '.' or '>' or '<' or 'o' or 'x')
                sb.Append(Advance());
            else
                break;
        }

        string arrow = sb.ToString();
        TokenType type = arrow switch
        {
            "-->" or "->>"  => TokenType.Arrow,
            "-->>" or "->>" => TokenType.OpenArrow,
            "-.>" or "-.->" => TokenType.DotArrow,
            "==>" or "===>" => TokenType.ThickArrow,
            "--o"           => TokenType.CircleEdge,
            "--x"           => TokenType.CrossEdge,
            "<-->" or "<->" => TokenType.BidirectionalArrow,
            "---" or "--"   => TokenType.Line,
            "-.-"           => TokenType.DotLine,
            "===" or "=="   => TokenType.ThickLine,
            "~~~"           => TokenType.InvisibleEdge,
            _               => TokenType.Identifier,
        };

        return new Token(type, arrow, startLine, startCol);
    }

    private Token? ScanPunctuation()
    {
        int startLine = _line, startCol = _column;
        char c = Advance();

        // Handle doubled brackets: (( )) {{ }} [[ ]]
        if (c == '(' && Peek() == '(')
        {
            Advance();
            if (Peek() == '(') { Advance(); return new Token(TokenType.OpenTripleParens, "(((", startLine, startCol); }
            return new Token(TokenType.OpenDoubleParens, "((", startLine, startCol);
        }
        if (c == ')' && Peek() == ')')
        {
            Advance();
            if (Peek() == ')') { Advance(); return new Token(TokenType.CloseTripleParens, ")))", startLine, startCol); }
            return new Token(TokenType.CloseDoubleParens, "))", startLine, startCol);
        }
        if (c == '{' && Peek() == '{') { Advance(); return new Token(TokenType.OpenDoubleBrace, "{{", startLine, startCol); }
        if (c == '}' && Peek() == '}') { Advance(); return new Token(TokenType.CloseDoubleBrace, "}}", startLine, startCol); }
        if (c == '[' && Peek() == '[') { Advance(); return new Token(TokenType.OpenDoubleBracket, "[[", startLine, startCol); }
        if (c == ']' && Peek() == ']') { Advance(); return new Token(TokenType.CloseDoubleBracket, "]]", startLine, startCol); }

        TokenType type = c switch
        {
            ':' => TokenType.Colon,
            ';' => TokenType.Semicolon,
            ',' => TokenType.Comma,
            '=' => TokenType.Equals,
            '|' => TokenType.Pipe,
            '@' => TokenType.At,
            '#' => TokenType.Hash,
            '.' => TokenType.Dot,
            '&' => TokenType.Ampersand,
            '/' => TokenType.Slash,
            '\\' => TokenType.Backslash,
            '~' => TokenType.Tilde,
            '+' => TokenType.Plus,
            '-' => TokenType.Minus,
            '*' => TokenType.Star,
            '!' => TokenType.ExclamationMark,
            '?' => TokenType.QuestionMark,
            '(' => TokenType.OpenParen,
            ')' => TokenType.CloseParen,
            '[' => TokenType.OpenBracket,
            ']' => TokenType.CloseBracket,
            '{' => TokenType.OpenBrace,
            '}' => TokenType.CloseBrace,
            '<' => TokenType.OpenAngle,
            '>' => TokenType.CloseAngle,
            _   => TokenType.Identifier,
        };

        return new Token(type, c.ToString(), startLine, startCol);
    }

    // ── Helpers ──────────────────────────────────────────────────────────────

    private char Peek() => _pos < _source.Length ? _source[_pos] : '\0';
    private char PeekAt(int offset)
    {
        int i = _pos + offset;
        return i < _source.Length ? _source[i] : '\0';
    }

    private char Advance()
    {
        char c = _source[_pos++];
        if (c == '\n') { _line++; _column = 1; }
        else { _column++; }
        return c;
    }

    private bool IsStartOfLine()
    {
        // True when the character before _pos is a newline (or we're at pos 0)
        if (_pos == 0) return true;
        char prev = _source[_pos - 1];
        return prev == '\n' || prev == '\r';
    }
}
