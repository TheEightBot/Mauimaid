using MermaidNet.Core.Common;

namespace MermaidNet.Core.Rendering;

/// <summary>
/// Resolves the final <see cref="FillStyle"/> and <see cref="StrokeStyle"/> for a node or edge
/// by merging styles in priority order:
/// <list type="number">
///   <item><description>Theme defaults (lowest priority)</description></item>
///   <item><description><c>classDef</c> overrides from <see cref="ClassDefRegistry"/></description></item>
///   <item><description>Inline <c>style</c> properties (highest priority)</description></item>
/// </list>
/// </summary>
public sealed class StyleOverrideResolver
{
    private readonly ClassDefRegistry _registry;

    /// <param name="registry">The <see cref="ClassDefRegistry"/> populated during parsing.</param>
    public StyleOverrideResolver(ClassDefRegistry registry) =>
        _registry = registry;

    /// <summary>A resolver that applies no overrides (pass-through).</summary>
    public static StyleOverrideResolver Empty { get; } = new(new ClassDefRegistry());

    // ── Public API ────────────────────────────────────────────────────────────

    /// <summary>
    /// Resolves the effective fill for a node.
    /// </summary>
    /// <param name="themeDefault">Fill derived from the current theme.</param>
    /// <param name="classNames">Zero or more <c>class</c> names assigned to the node.</param>
    /// <param name="inlineProps">Optional inline <c>style</c> properties.</param>
    public FillStyle ResolveFill(
        FillStyle                         themeDefault,
        IEnumerable<string>?              classNames  = null,
        IReadOnlyDictionary<string, string>? inlineProps = null)
    {
        var result = themeDefault;

        // Apply classDef overrides
        if (classNames is not null)
        {
            foreach (var name in classNames)
                if (_registry.TryResolveFill(name, out var classDefFill))
                    result = classDefFill;
        }

        // Apply inline style overrides (highest priority)
        if (inlineProps is not null && inlineProps.TryGetValue("fill", out var hex) &&
            MermaidColor.TryParse(hex, out var inlineColor))
        {
            result = new FillStyle { Kind = FillKind.Solid, Color = inlineColor };
        }

        return result;
    }

    /// <summary>
    /// Resolves the effective stroke for a node or edge.
    /// </summary>
    /// <param name="themeDefault">Stroke derived from the current theme.</param>
    /// <param name="classNames">Zero or more <c>class</c> names assigned to the node.</param>
    /// <param name="inlineProps">Optional inline <c>style</c> properties.</param>
    public StrokeStyle ResolveStroke(
        StrokeStyle                       themeDefault,
        IEnumerable<string>?              classNames  = null,
        IReadOnlyDictionary<string, string>? inlineProps = null)
    {
        var result = themeDefault;

        // Apply classDef overrides
        if (classNames is not null)
        {
            foreach (var name in classNames)
                if (_registry.TryResolveStroke(name, out var classDefStroke))
                    result = classDefStroke;
        }

        // Apply inline style overrides (highest priority)
        if (inlineProps is not null)
        {
            var color = result.Color;
            var width = result.Width;
            bool changed = false;

            if (inlineProps.TryGetValue("stroke", out var hex) &&
                MermaidColor.TryParse(hex, out var inlineColor))
            {
                color = inlineColor;
                changed = true;
            }
            if (inlineProps.TryGetValue("stroke-width", out var widthStr) &&
                float.TryParse(widthStr.TrimEnd('p', 'x'), System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture, out var w))
            {
                width = w;
                changed = true;
            }
            if (changed)
                result = new StrokeStyle { Color = color, Width = width };
        }

        return result;
    }

    /// <summary>
    /// Resolves the effective text color for a node label.
    /// CSS property key: <c>color</c>.
    /// </summary>
    public MermaidColor ResolveTextColor(
        MermaidColor                      themeDefault,
        IEnumerable<string>?              classNames  = null,
        IReadOnlyDictionary<string, string>? inlineProps = null)
    {
        var result = themeDefault;

        if (classNames is not null)
        {
            foreach (var name in classNames)
            {
                var props = _registry.Get(name);
                if (props is not null &&
                    props.TryGetValue("color", out var hex) &&
                    MermaidColor.TryParse(hex, out var c))
                    result = c;
            }
        }

        if (inlineProps is not null &&
            inlineProps.TryGetValue("color", out var inlineHex) &&
            MermaidColor.TryParse(inlineHex, out var inlineC))
        {
            result = inlineC;
        }

        return result;
    }
}
