namespace MermaidNet.Core.Parsing.Grammar;

/// <summary>
/// A thin wrapper over an <see cref="IReadOnlyList{Token}"/> that provides
/// look-ahead, consume, and back-tracking helpers for diagram-specific parsers.
/// </summary>
public sealed class TokenStream
{
    private readonly IReadOnlyList<Token> _tokens;
    private int _pos;

    /// <summary>Initialises the stream at position 0.</summary>
    public TokenStream(IReadOnlyList<Token> tokens)
    {
        _tokens = tokens ?? throw new ArgumentNullException(nameof(tokens));
        _pos    = 0;
    }

    // ── Position ─────────────────────────────────────────────────────────────

    /// <summary>Current read position (0-based index into the token list).</summary>
    public int Position => _pos;

    /// <summary>Whether all tokens have been consumed (i.e. <see cref="Current"/> is EOF).</summary>
    public bool IsEnd => Current.Type == TokenType.Eof;

    // ── Peek ─────────────────────────────────────────────────────────────────

    /// <summary>The token at the current position without consuming it.</summary>
    public Token Current => _pos < _tokens.Count ? _tokens[_pos] : _tokens[^1]; // always returns Eof at end

    /// <summary>The token <paramref name="offset"/> positions ahead without consuming.</summary>
    public Token LookAhead(int offset = 1)
    {
        int idx = _pos + offset;
        return idx < _tokens.Count ? _tokens[idx] : _tokens[^1];
    }

    // ── Consume ──────────────────────────────────────────────────────────────

    /// <summary>Returns the current token and advances the position.</summary>
    public Token Consume()
    {
        var tok = Current;
        if (_pos < _tokens.Count - 1) _pos++;
        return tok;
    }

    /// <summary>
    /// Consumes the current token if its <see cref="Token.Type"/> matches
    /// <paramref name="expected"/>.
    /// </summary>
    /// <exception cref="ParseException">Thrown when the token type does not match.</exception>
    public Token Expect(TokenType expected)
    {
        var tok = Current;
        if (tok.Type != expected)
        {
            throw new ParseException(new ParseError(
                $"Expected {expected} but found {tok.Type} ('{tok.Value}')",
                tok.Line, tok.Column, tok.Value));
        }
        return Consume();
    }

    /// <summary>Consumes the current token if its type matches; otherwise returns <see langword="null"/>.</summary>
    public Token? TryConsume(TokenType type)
    {
        if (Current.Type == type)
            return Consume();
        return null;
    }

    /// <summary>Skips all whitespace and newline tokens.</summary>
    public void SkipTrivia()
    {
        while (Current.Type is TokenType.Whitespace or TokenType.Newline)
            Consume();
    }

    /// <summary>Skips inline whitespace (but not newlines).</summary>
    public void SkipWhitespace()
    {
        while (Current.Type == TokenType.Whitespace)
            Consume();
    }

    /// <summary>Saves and returns the current position for back-tracking.</summary>
    public int Save() => _pos;

    /// <summary>Restores the position to a previously saved value.</summary>
    public void Restore(int savedPosition) => _pos = savedPosition;

    /// <summary>Consumes tokens until the end of the current line (newline or EOF).</summary>
    /// <returns>The concatenated text of consumed tokens.</returns>
    public string ConsumeLine()
    {
        var sb = new System.Text.StringBuilder();
        while (Current.Type is not (TokenType.Newline or TokenType.Eof))
            sb.Append(Consume().Value);
        return sb.ToString().Trim();
    }
}
