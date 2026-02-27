namespace MermaidNet.Core.Parsing;

/// <summary>
/// A single lexeme produced by <see cref="MermaidLexer"/>.
/// Tokens are immutable value objects.
/// </summary>
public readonly struct Token : IEquatable<Token>
{
    /// <summary>Token classification.</summary>
    public TokenType Type { get; }

    /// <summary>
    /// Raw text value of the token as it appears in the source.
    /// For <see cref="TokenType.Eof"/> this is an empty string.
    /// </summary>
    public string Value { get; }

    /// <summary>1-based line number in the source text.</summary>
    public int Line { get; }

    /// <summary>1-based column number of the first character in this token.</summary>
    public int Column { get; }

    /// <summary>Initializes a new <see cref="Token"/>.</summary>
    public Token(TokenType type, string value, int line, int column)
    {
        Type   = type;
        Value  = value;
        Line   = line;
        Column = column;
    }

    /// <summary>Returns <see langword="true"/> when the token is not meaningful whitespace / EOF.</summary>
    public bool IsTrivia => Type is TokenType.Whitespace or TokenType.Comment or TokenType.Newline or TokenType.Eof;

    /// <inheritdoc/>
    public bool Equals(Token other) =>
        Type == other.Type && Value == other.Value && Line == other.Line && Column == other.Column;

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is Token t && Equals(t);

    /// <inheritdoc/>
    public override int GetHashCode() => HashCode.Combine(Type, Value, Line, Column);

    /// <inheritdoc/>
    public override string ToString() => $"[{Type} \"{Value}\" {Line}:{Column}]";

    public static bool operator ==(Token left, Token right) => left.Equals(right);
    public static bool operator !=(Token left, Token right) => !left.Equals(right);
}
