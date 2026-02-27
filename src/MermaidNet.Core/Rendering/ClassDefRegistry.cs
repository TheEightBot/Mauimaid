using MermaidNet.Core.Common;

namespace MermaidNet.Core.Rendering;

/// <summary>
/// Stores <c>classDef</c> entries parsed from a Mermaid diagram.
/// Each entry maps a class name to a collection of style property overrides.
/// </summary>
public sealed class ClassDefRegistry
{
    private readonly Dictionary<string, Dictionary<string, string>> _defs =
        new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Registers or updates a <c>classDef</c> style entry.
    /// </summary>
    /// <param name="className">The class name (e.g. "myStyle").</param>
    /// <param name="properties">CSS-like property pairs (e.g. "fill" → "#f9f").</param>
    public void Register(string className, IReadOnlyDictionary<string, string> properties)
    {
        if (!_defs.TryGetValue(className, out var dict))
        {
            dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            _defs[className] = dict;
        }
        foreach (var (k, v) in properties)
            dict[k] = v;
    }

    /// <summary>Returns all style properties for a class, or <see langword="null"/> if not found.</summary>
    public IReadOnlyDictionary<string, string>? Get(string className) =>
        _defs.TryGetValue(className, out var d) ? d : null;

    /// <summary>Returns <see langword="true"/> if a class with the given name has been registered.</summary>
    public bool Contains(string className) => _defs.ContainsKey(className);

    /// <summary>All registered class names.</summary>
    public IEnumerable<string> ClassNames => _defs.Keys;

    /// <summary>
    /// Attempts to resolve a <see cref="FillStyle"/> from the registered class.
    /// The CSS property <c>fill</c> is mapped to the fill colour.
    /// </summary>
    public bool TryResolveFill(string className, out FillStyle fill)
    {
        fill = default;
        var props = Get(className);
        if (props is null) return false;

        if (props.TryGetValue("fill", out var hex))
        {
            fill = new FillStyle { Kind = FillKind.Solid, Color = MermaidColor.TryParse(hex, out var c) ? c : MermaidColor.Transparent };
            return true;
        }
        return false;
    }

    /// <summary>
    /// Attempts to resolve a <see cref="StrokeStyle"/> from the registered class.
    /// CSS properties <c>stroke</c> and <c>stroke-width</c> are mapped.
    /// </summary>
    public bool TryResolveStroke(string className, out StrokeStyle stroke)
    {
        stroke = default;
        var props = Get(className);
        if (props is null) return false;

        bool any = false;
        var color = MermaidColor.Black;
        float width = 1f;

        if (props.TryGetValue("stroke", out var strokeHex) &&
            MermaidColor.TryParse(strokeHex, out var sc))
        {
            color = sc;
            any = true;
        }
        if (props.TryGetValue("stroke-width", out var widthStr) &&
            float.TryParse(widthStr.TrimEnd('p', 'x'), System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out var w))
        {
            width = w;
            any = true;
        }

        if (any)
        {
            stroke = new StrokeStyle { Color = color, Width = width };
            return true;
        }
        return false;
    }
}
