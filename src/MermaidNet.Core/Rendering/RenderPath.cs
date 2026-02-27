using MermaidNet.Core.Common;

namespace MermaidNet.Core.Rendering;

/// <summary>
/// A lightweight, platform-agnostic representation of a 2-D vector path.
/// Commands are added via the fluent API and then passed to
/// <see cref="IRenderContext.DrawPath"/>.
/// </summary>
public sealed class RenderPath
{
    private readonly List<PathCommand> _commands = [];

    /// <summary>Moves the current point without drawing.</summary>
    public RenderPath MoveTo(float x, float y) { _commands.Add(new PathCommand(PathCommandType.MoveTo, x, y)); return this; }

    /// <inheritdoc cref="MoveTo(float, float)"/>
    public RenderPath MoveTo(MermaidPoint p) => MoveTo(p.X, p.Y);

    /// <summary>Draws a straight line from the current point.</summary>
    public RenderPath LineTo(float x, float y) { _commands.Add(new PathCommand(PathCommandType.LineTo, x, y)); return this; }

    /// <inheritdoc cref="LineTo(float, float)"/>
    public RenderPath LineTo(MermaidPoint p) => LineTo(p.X, p.Y);

    /// <summary>Draws a cubic Bézier curve.</summary>
    public RenderPath CubicTo(float cx1, float cy1, float cx2, float cy2, float ex, float ey)
    {
        _commands.Add(new PathCommand(PathCommandType.CubicTo, cx1, cy1, cx2, cy2, ex, ey));
        return this;
    }

    /// <summary>Draws a quadratic Bézier curve.</summary>
    public RenderPath QuadTo(float cx, float cy, float ex, float ey)
    {
        _commands.Add(new PathCommand(PathCommandType.QuadTo, cx, cy, ex, ey));
        return this;
    }

    /// <summary>Closes the current sub-path.</summary>
    public RenderPath Close() { _commands.Add(new PathCommand(PathCommandType.Close)); return this; }

    /// <summary>Read-only view of the path commands.</summary>
    public IReadOnlyList<PathCommand> Commands => _commands;

    /// <summary>Returns <see langword="true"/> when the path contains no commands.</summary>
    public bool IsEmpty => _commands.Count == 0;
}

/// <summary>A single command within a <see cref="RenderPath"/>.</summary>
public readonly struct PathCommand(PathCommandType type, params float[] args)
{
    public PathCommandType Type { get; } = type;
    public float[] Args { get; } = args;
}

/// <summary>Discriminates path command types.</summary>
public enum PathCommandType { MoveTo, LineTo, CubicTo, QuadTo, Close }
