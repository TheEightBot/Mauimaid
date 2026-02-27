namespace MermaidNet.Core.Common;

/// <summary>A 2D size with float width and height.</summary>
public readonly struct MermaidSize : IEquatable<MermaidSize>
{
    /// <summary>Width.</summary>
    public float Width { get; }
    /// <summary>Height.</summary>
    public float Height { get; }

    /// <summary>Creates a size from width and height.</summary>
    public MermaidSize(float width, float height) { Width = width; Height = height; }

    /// <summary>Zero size (0 × 0).</summary>
    public static readonly MermaidSize Zero = new(0, 0);

    /// <summary>Returns true if both dimensions are zero or negative.</summary>
    public bool IsEmpty => Width <= 0 || Height <= 0;

    public bool Equals(MermaidSize other) => Width == other.Width && Height == other.Height;
    public override bool Equals(object? obj) => obj is MermaidSize s && Equals(s);
    public override int GetHashCode() => HashCode.Combine(Width, Height);
    public static bool operator ==(MermaidSize a, MermaidSize b) => a.Equals(b);
    public static bool operator !=(MermaidSize a, MermaidSize b) => !a.Equals(b);
    public override string ToString() => $"{Width:F1}×{Height:F1}";
}
