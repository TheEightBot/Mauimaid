namespace MermaidNet.Core.Common;

/// <summary>Platform-agnostic RGBA color, each component 0.0–1.0.</summary>
public readonly struct MermaidColor : IEquatable<MermaidColor>
{
    /// <summary>Red component (0.0–1.0).</summary>
    public float R { get; }
    /// <summary>Green component (0.0–1.0).</summary>
    public float G { get; }
    /// <summary>Blue component (0.0–1.0).</summary>
    public float B { get; }
    /// <summary>Alpha component (0.0–1.0). 1.0 = fully opaque.</summary>
    public float A { get; }

    /// <summary>Creates a fully opaque color from RGB components (0.0–1.0).</summary>
    public MermaidColor(float r, float g, float b) : this(r, g, b, 1f) { }

    /// <summary>Creates a color from RGBA components (0.0–1.0).</summary>
    public MermaidColor(float r, float g, float b, float a)
    {
        R = Math.Clamp(r, 0f, 1f);
        G = Math.Clamp(g, 0f, 1f);
        B = Math.Clamp(b, 0f, 1f);
        A = Math.Clamp(a, 0f, 1f);
    }

    /// <summary>Creates a color from 0–255 byte components.</summary>
    public static MermaidColor FromBytes(byte r, byte g, byte b, byte a = 255)
        => new(r / 255f, g / 255f, b / 255f, a / 255f);

    /// <summary>Parses a hex color string (#RGB, #RRGGBB, #RRGGBBAA).</summary>
    public static MermaidColor Parse(string hex)
    {
        if (string.IsNullOrWhiteSpace(hex)) return Transparent;
        var s = hex.TrimStart('#');
        return s.Length switch
        {
            3 => FromBytes(
                    (byte)(Convert.ToByte(s[0..1] + s[0..1], 16)),
                    (byte)(Convert.ToByte(s[1..2] + s[1..2], 16)),
                    (byte)(Convert.ToByte(s[2..3] + s[2..3], 16))),
            6 => FromBytes(
                    Convert.ToByte(s[0..2], 16),
                    Convert.ToByte(s[2..4], 16),
                    Convert.ToByte(s[4..6], 16)),
            8 => FromBytes(
                    Convert.ToByte(s[0..2], 16),
                    Convert.ToByte(s[2..4], 16),
                    Convert.ToByte(s[4..6], 16),
                    Convert.ToByte(s[6..8], 16)),
            _ => Transparent
        };
    }

    /// <summary>
    /// Tries to parse a hex color string (#RGB, #RRGGBB, #RRGGBBAA).
    /// Returns <see langword="false"/> for empty or unrecognised strings.
    /// </summary>
    public static bool TryParse(string? hex, out MermaidColor color)
    {
        color = Transparent;
        if (string.IsNullOrWhiteSpace(hex)) return false;
        try
        {
            var s = hex.TrimStart('#');
            if (s.Length is not (3 or 6 or 8)) return false;
            color = Parse(hex);
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>Returns the color as a #RRGGBB hex string.</summary>
    public string ToHex()
    {
        var r = (byte)(R * 255);
        var g = (byte)(G * 255);
        var b = (byte)(B * 255);
        return $"#{r:X2}{g:X2}{b:X2}";
    }

    /// <summary>Returns the color as a CSS rgba() string.</summary>
    public string ToCssRgba()
        => $"rgba({(int)(R * 255)},{(int)(G * 255)},{(int)(B * 255)},{A:F2})";

    /// <summary>Returns a copy with a new alpha value.</summary>
    public MermaidColor WithAlpha(float alpha) => new(R, G, B, alpha);

    // --- Named colors ---
    public static readonly MermaidColor Transparent = new(0, 0, 0, 0);
    public static readonly MermaidColor Black       = FromBytes(0, 0, 0);
    public static readonly MermaidColor White       = FromBytes(255, 255, 255);
    public static readonly MermaidColor Red         = FromBytes(255, 0, 0);
    public static readonly MermaidColor Green       = FromBytes(0, 128, 0);
    public static readonly MermaidColor Blue        = FromBytes(0, 0, 255);
    public static readonly MermaidColor Gray        = FromBytes(128, 128, 128);
    public static readonly MermaidColor LightGray   = FromBytes(211, 211, 211);
    public static readonly MermaidColor DarkGray    = FromBytes(64, 64, 64);

    public bool Equals(MermaidColor other) => R == other.R && G == other.G && B == other.B && A == other.A;
    public override bool Equals(object? obj) => obj is MermaidColor c && Equals(c);
    public override int GetHashCode() => HashCode.Combine(R, G, B, A);
    public static bool operator ==(MermaidColor a, MermaidColor b) => a.Equals(b);
    public static bool operator !=(MermaidColor a, MermaidColor b) => !a.Equals(b);
    public override string ToString() => ToCssRgba();
}
