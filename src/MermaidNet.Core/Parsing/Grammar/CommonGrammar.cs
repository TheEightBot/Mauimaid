using MermaidNet.Core.Models;

namespace MermaidNet.Core.Parsing.Grammar;

/// <summary>
/// Reusable grammar helper methods used by all diagram-specific parsers.
/// All methods operate on a <see cref="TokenStream"/> passed as the first parameter.
/// </summary>
public static class CommonGrammar
{
    // ── Identifier / label helpers ───────────────────────────────────────────

    /// <summary>
    /// Reads an identifier or keyword token and returns its string value.
    /// Throws if the current token is not identifier-like.
    /// </summary>
    public static string Identifier(TokenStream stream)
    {
        var tok = stream.Current;
        if (tok.Type == TokenType.Identifier || IsKeyword(tok.Type))
            return stream.Consume().Value;

        throw new ParseException(new ParseError(
            $"Expected identifier but found {tok.Type} ('{tok.Value}')",
            tok.Line, tok.Column, tok.Value));
    }

    /// <summary>
    /// Reads an optional quoted string or unquoted identifier as a label.
    /// </summary>
    public static string? OptionalLabel(TokenStream stream)
    {
        stream.SkipWhitespace();
        return stream.Current.Type switch
        {
            TokenType.QuotedString => stream.Consume().Value,
            TokenType.Identifier   => stream.Consume().Value,
            _                      => null,
        };
    }

    /// <summary>
    /// Reads a colon followed by text to end of line as a label.
    /// Returns <see langword="null"/> when no colon is present.
    /// </summary>
    public static string? ColonLabel(TokenStream stream)
    {
        stream.SkipWhitespace();
        if (stream.Current.Type != TokenType.Colon) return null;
        stream.Consume(); // :
        stream.SkipWhitespace();
        return stream.ConsumeLine().Trim();
    }

    // ── Number ────────────────────────────────────────────────────────────────

    /// <summary>Reads a numeric literal.</summary>
    public static double Number(TokenStream stream)
    {
        var tok = stream.Expect(TokenType.Number);
        return double.Parse(tok.Value, System.Globalization.CultureInfo.InvariantCulture);
    }

    /// <summary>Tries to read a numeric literal; returns <see langword="null"/> if not present.</summary>
    public static double? OptionalNumber(TokenStream stream)
    {
        if (stream.Current.Type != TokenType.Number) return null;
        return double.Parse(stream.Consume().Value, System.Globalization.CultureInfo.InvariantCulture);
    }

    // ── Line / trivia ────────────────────────────────────────────────────────

    /// <summary>Skips all trivia (whitespace, newlines) and returns.</summary>
    public static void SkipTrivia(TokenStream stream) => stream.SkipTrivia();

    /// <summary>Skips to the end of the current logical line.</summary>
    public static void SkipToEndOfLine(TokenStream stream)
    {
        while (stream.Current.Type is not (TokenType.Newline or TokenType.Eof))
            stream.Consume();
    }

    // ── Node shape detection (bracket style) ────────────────────────────────

    /// <summary>
    /// Inspects the token immediately after an identifier to determine the node shape
    /// based on the opening bracket. Returns <see cref="NodeShape.Rectangle"/> as default.
    /// </summary>
    public static NodeShape DetectNodeShape(TokenStream stream)
    {
        return stream.Current.Type switch
        {
            TokenType.OpenDoubleParens  => NodeShape.Circle,
            TokenType.OpenTripleParens  => NodeShape.DoubleCircle,
            TokenType.OpenDoubleBrace   => NodeShape.Hexagon,
            TokenType.OpenDoubleBracket => NodeShape.Subroutine,
            TokenType.OpenParen         => NodeShape.RoundedRectangle,
            TokenType.OpenBracket       => NodeShape.Rectangle,
            TokenType.OpenBrace         => NodeShape.Rhombus,
            TokenType.CloseAngle        => NodeShape.Asymmetric, // > character
            _                           => NodeShape.Rectangle,
        };
    }

    // ── Keyword check ────────────────────────────────────────────────────────

    private static bool IsKeyword(TokenType type) =>
        type is >= TokenType.KwFlowchart and <= TokenType.KwTreemap;
}
