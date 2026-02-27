namespace MermaidNet.Core.Common;

/// <summary>A 2D point with float coordinates.</summary>
public readonly struct MermaidPoint : IEquatable<MermaidPoint>
{
    /// <summary>X coordinate.</summary>
    public float X { get; }
    /// <summary>Y coordinate.</summary>
    public float Y { get; }

    /// <summary>Creates a point at the given coordinates.</summary>
    public MermaidPoint(float x, float y) { X = x; Y = y; }

    /// <summary>Origin (0, 0).</summary>
    public static readonly MermaidPoint Zero = new(0, 0);

    /// <summary>Returns the Euclidean distance to another point.</summary>
    public float DistanceTo(MermaidPoint other)
    {
        float dx = X - other.X, dy = Y - other.Y;
        return MathF.Sqrt(dx * dx + dy * dy);
    }

    /// <summary>Returns the midpoint between this and another point.</summary>
    public MermaidPoint MidpointTo(MermaidPoint other)
        => new((X + other.X) / 2f, (Y + other.Y) / 2f);

    /// <summary>Returns a point translated by the given deltas.</summary>
    public MermaidPoint Translate(float dx, float dy) => new(X + dx, Y + dy);

    public bool Equals(MermaidPoint other) => X == other.X && Y == other.Y;
    public override bool Equals(object? obj) => obj is MermaidPoint p && Equals(p);
    public override int GetHashCode() => HashCode.Combine(X, Y);
    public static bool operator ==(MermaidPoint a, MermaidPoint b) => a.Equals(b);
    public static bool operator !=(MermaidPoint a, MermaidPoint b) => !a.Equals(b);
    public override string ToString() => $"({X:F1}, {Y:F1})";
}
