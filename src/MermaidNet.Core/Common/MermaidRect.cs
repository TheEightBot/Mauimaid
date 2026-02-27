namespace MermaidNet.Core.Common;

/// <summary>A 2D axis-aligned rectangle with float coordinates.</summary>
public readonly struct MermaidRect : IEquatable<MermaidRect>
{
    /// <summary>Left edge (minimum X).</summary>
    public float X { get; }
    /// <summary>Top edge (minimum Y).</summary>
    public float Y { get; }
    /// <summary>Width of the rectangle.</summary>
    public float Width { get; }
    /// <summary>Height of the rectangle.</summary>
    public float Height { get; }

    /// <summary>Right edge (X + Width).</summary>
    public float Right => X + Width;
    /// <summary>Bottom edge (Y + Height).</summary>
    public float Bottom => Y + Height;
    /// <summary>Center X coordinate.</summary>
    public float CenterX => X + Width / 2f;
    /// <summary>Center Y coordinate.</summary>
    public float CenterY => Y + Height / 2f;
    /// <summary>Center point of the rectangle.</summary>
    public MermaidPoint Center => new(CenterX, CenterY);

    /// <summary>Creates a rectangle from origin and size.</summary>
    public MermaidRect(float x, float y, float width, float height)
    {
        X = x; Y = y; Width = width; Height = height;
    }

    /// <summary>Creates a rectangle from two corner points.</summary>
    public static MermaidRect FromCorners(MermaidPoint topLeft, MermaidPoint bottomRight)
        => new(topLeft.X, topLeft.Y,
               bottomRight.X - topLeft.X,
               bottomRight.Y - topLeft.Y);

    /// <summary>Creates a rectangle centered at the given point.</summary>
    public static MermaidRect Centered(MermaidPoint center, float width, float height)
        => new(center.X - width / 2f, center.Y - height / 2f, width, height);

    /// <summary>Returns true if the point is within this rectangle.</summary>
    public bool Contains(MermaidPoint p)
        => p.X >= X && p.X <= Right && p.Y >= Y && p.Y <= Bottom;

    /// <summary>Returns true if this rectangle overlaps with another.</summary>
    public bool Intersects(MermaidRect other)
        => X < other.Right && Right > other.X && Y < other.Bottom && Bottom > other.Y;

    /// <summary>Returns a copy inflated by the given amounts on all sides.</summary>
    public MermaidRect Inflate(float dx, float dy)
        => new(X - dx, Y - dy, Width + dx * 2, Height + dy * 2);

    /// <summary>Returns a copy translated by the given deltas.</summary>
    public MermaidRect Translate(float dx, float dy)
        => new(X + dx, Y + dy, Width, Height);

    /// <summary>An empty zero-sized rectangle at the origin.</summary>
    public static readonly MermaidRect Empty = new(0, 0, 0, 0);

    public bool Equals(MermaidRect other) => X == other.X && Y == other.Y && Width == other.Width && Height == other.Height;
    public override bool Equals(object? obj) => obj is MermaidRect r && Equals(r);
    public override int GetHashCode() => HashCode.Combine(X, Y, Width, Height);
    public static bool operator ==(MermaidRect a, MermaidRect b) => a.Equals(b);
    public static bool operator !=(MermaidRect a, MermaidRect b) => !a.Equals(b);
    public override string ToString() => $"[{X:F1},{Y:F1} {Width:F1}×{Height:F1}]";
}
