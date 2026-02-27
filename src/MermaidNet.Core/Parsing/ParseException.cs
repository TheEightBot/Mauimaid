namespace MermaidNet.Core.Parsing;

/// <summary>
/// Thrown by <see cref="MermaidParser.Parse"/> when a fatal parse error is encountered.
/// </summary>
public sealed class ParseException : Exception
{
    /// <summary>Structured error information.</summary>
    public ParseError Error { get; }

    /// <inheritdoc cref="ParseException"/>
    public ParseException(ParseError error) : base(error.ToString())
    {
        Error = error;
    }
}
