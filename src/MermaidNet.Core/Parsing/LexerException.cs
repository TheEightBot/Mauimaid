namespace MermaidNet.Core.Parsing;

/// <summary>
/// Thrown by <see cref="MermaidLexer"/> when it encounters a character sequence
/// that cannot be tokenized.
/// </summary>
public sealed class LexerException : Exception
{
    /// <summary>1-based line where the error occurred.</summary>
    public int Line { get; }

    /// <summary>1-based column where the error occurred.</summary>
    public int Column { get; }

    /// <summary>Up to 40 characters of source context around the error.</summary>
    public string SourceSnippet { get; }

    /// <inheritdoc cref="LexerException"/>
    public LexerException(string message, int line, int column, string sourceSnippet)
        : base($"Lexer error at {line}:{column}: {message}\n  > {sourceSnippet}")
    {
        Line          = line;
        Column        = column;
        SourceSnippet = sourceSnippet;
    }
}
