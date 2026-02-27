namespace MermaidNet.Rendering.Blazor;

/// <summary>
/// Generates unique, stable IDs for SVG elements such as
/// <c>&lt;defs&gt;</c>, <c>&lt;clipPath&gt;</c>, and <c>&lt;marker&gt;</c>.
/// </summary>
public sealed class SvgIdGenerator
{
    private int _counter;
    private readonly string _prefix;

    /// <param name="prefix">Short prefix to make IDs human-readable (e.g. "clip", "mk").</param>
    public SvgIdGenerator(string prefix = "mn")
        => _prefix = prefix;

    /// <summary>Returns the next unique ID string.</summary>
    public string Next() => $"{_prefix}{++_counter}";
}
