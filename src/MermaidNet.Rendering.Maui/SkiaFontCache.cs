using SkiaSharp;

namespace MermaidNet.Rendering.Maui;

/// <summary>
/// Thread-safe cache for <see cref="SKTypeface"/> and <see cref="SKFont"/> instances.
/// Reduces GC pressure during repeated diagram paints.
/// </summary>
public sealed class SkiaFontCache : IDisposable
{
    private readonly Dictionary<string, SKTypeface> _typefaceCache = new();
    private readonly Dictionary<(string Family, float Size, SKFontStyle Style), SKFont> _fontCache = new();
    private bool _disposed;

    /// <summary>
    /// Returns a cached <see cref="SKFont"/> for the specified family, size, and style.
    /// Creates and caches new instances on first access.
    /// </summary>
    public SKFont GetFont(string? family, float size, bool bold = false, bool italic = false)
    {
        var fontStyle = bold && italic ? SKFontStyle.BoldItalic
                      : bold           ? SKFontStyle.Bold
                      : italic         ? SKFontStyle.Italic
                      :                  SKFontStyle.Normal;
        var effectiveFamily = ParseFirstFontFamily(family);
        var key = (effectiveFamily, size, fontStyle);

        if (_fontCache.TryGetValue(key, out var cached)) return cached;

        var typeface = GetTypeface(effectiveFamily, fontStyle);
        var font = new SKFont(typeface, size);
        _fontCache[key] = font;
        return font;
    }

    /// <summary>Extracts the first usable family name from a CSS font-family stack.</summary>
    private static string ParseFirstFontFamily(string? fontFamily)
    {
        if (string.IsNullOrWhiteSpace(fontFamily)) return "sans-serif";
        foreach (var part in fontFamily.Split(','))
        {
            var name = part.Trim().Trim('"', '\'').Trim();
            if (!string.IsNullOrEmpty(name)) return name;
        }
        return "sans-serif";
    }

    private SKTypeface GetTypeface(string family, SKFontStyle style)
    {
        var key = $"{family}|{style.Weight}|{style.Width}|{style.Slant}";
        if (_typefaceCache.TryGetValue(key, out var cached)) return cached;
        var tf = SKTypeface.FromFamilyName(family, style) ?? SKTypeface.Default;
        _typefaceCache[key] = tf;
        return tf;
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        foreach (var f in _fontCache.Values) f.Dispose();
        foreach (var t in _typefaceCache.Values) t.Dispose();
        _fontCache.Clear();
        _typefaceCache.Clear();
    }
}
