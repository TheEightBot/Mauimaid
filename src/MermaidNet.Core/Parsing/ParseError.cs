namespace MermaidNet.Core.Parsing;

/// <summary>
/// Carries structured parse error information produced by <see cref="MermaidParser"/>.
/// </summary>
public sealed class ParseError
{
    /// <summary>Human-readable error description.</summary>
    public string Message { get; }

    /// <summary>1-based line number where the error was detected.</summary>
    public int Line { get; }

    /// <summary>1-based column number where the error was detected.</summary>
    public int Column { get; }

    /// <summary>A short excerpt of source text around the error location.</summary>
    public string SourceSnippet { get; }

    /// <inheritdoc cref="ParseError"/>
    public ParseError(string message, int line, int column, string sourceSnippet = "")
    {
        Message       = message;
        Line          = line;
        Column        = column;
        SourceSnippet = sourceSnippet;
    }

    /// <inheritdoc/>
    public override string ToString() => $"Parse error at {Line}:{Column}: {Message}";
}
