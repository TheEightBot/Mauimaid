using MermaidNet.Core.Common;
using MermaidNet.Core.Models;

namespace MermaidNet.Core.Rendering.Renderers;

/// <summary>
/// Renders a node in the correct shape based on <see cref="NodeShape"/>.
/// All shape variants ultimately delegate to the provided <see cref="IRenderContext"/>.
/// </summary>
public static class NodeShapeRenderer
{
    /// <summary>
    /// Draws the node shape and fills it.
    /// The text label is NOT drawn here — callers should draw labels separately.
    /// </summary>
    public static void Draw(
        IRenderContext context,
        MermaidRect    bounds,
        NodeShape      shape,
        FillStyle      fill,
        StrokeStyle    stroke)
    {
        switch (shape)
        {
            // ── Rounded rectangle / stadium ─────────────────────────────────
            case NodeShape.RoundedRectangle:
                context.DrawRoundRect(bounds, 6f, 6f, fill, stroke);
                break;

            case NodeShape.Stadium:
            {
                float r = bounds.Height / 2f;
                context.DrawRoundRect(bounds, r, r, fill, stroke);
                break;
            }

            // ── Circle / double circle ───────────────────────────────────────
            case NodeShape.Circle:
            case NodeShape.DoubleCircle:
            {
                float rx = bounds.Width  / 2f;
                float ry = bounds.Height / 2f;
                context.DrawEllipse(bounds.Center, rx, ry, fill, stroke);
                if (shape == NodeShape.DoubleCircle)
                {
                    var inner = bounds.Inflate(-6f, -6f);
                    context.DrawEllipse(inner.Center, inner.Width / 2f, inner.Height / 2f,
                        new FillStyle { Kind = FillKind.None }, stroke);
                }
                break;
            }

            // ── Rhombus (diamond) ────────────────────────────────────────────
            case NodeShape.Rhombus:
            {
                float cx = bounds.CenterX, cy = bounds.CenterY;
                var pts = new List<MermaidPoint>
                {
                    new(cx,           bounds.Y),
                    new(bounds.Right, cy),
                    new(cx,           bounds.Bottom),
                    new(bounds.X,     cy),
                };
                context.DrawPolygon(pts, fill, stroke);
                break;
            }

            // ── Hexagon ──────────────────────────────────────────────────────
            case NodeShape.Hexagon:
            {
                float indent = bounds.Height * 0.25f;
                var pts = new List<MermaidPoint>
                {
                    new(bounds.X + indent,          bounds.Y),
                    new(bounds.Right - indent,       bounds.Y),
                    new(bounds.Right,                bounds.CenterY),
                    new(bounds.Right - indent,       bounds.Bottom),
                    new(bounds.X + indent,           bounds.Bottom),
                    new(bounds.X,                    bounds.CenterY),
                };
                context.DrawPolygon(pts, fill, stroke);
                break;
            }

            // ── Parallelogram ────────────────────────────────────────────────
            case NodeShape.Parallelogram:
            case NodeShape.ParallelogramAlt:
            {
                float skew   = bounds.Height * 0.3f;
                bool  altDir = shape == NodeShape.ParallelogramAlt;
                var pts = altDir
                    ? new List<MermaidPoint>
                    {
                        new(bounds.X + skew,   bounds.Y),
                        new(bounds.Right,       bounds.Y),
                        new(bounds.Right - skew, bounds.Bottom),
                        new(bounds.X,           bounds.Bottom),
                    }
                    : new List<MermaidPoint>
                    {
                        new(bounds.X,           bounds.Y),
                        new(bounds.Right - skew, bounds.Y),
                        new(bounds.Right,       bounds.Bottom),
                        new(bounds.X + skew,   bounds.Bottom),
                    };
                context.DrawPolygon(pts, fill, stroke);
                break;
            }

            // ── Trapezoid ────────────────────────────────────────────────────
            case NodeShape.Trapezoid:
            case NodeShape.TrapezoidAlt:
            {
                float flare = bounds.Height * 0.3f;
                bool  alt   = shape == NodeShape.TrapezoidAlt;
                var pts = alt
                    ? new List<MermaidPoint>
                    {
                        new(bounds.X + flare,   bounds.Y),
                        new(bounds.Right - flare, bounds.Y),
                        new(bounds.Right,         bounds.Bottom),
                        new(bounds.X,             bounds.Bottom),
                    }
                    : new List<MermaidPoint>
                    {
                        new(bounds.X,           bounds.Y),
                        new(bounds.Right,        bounds.Y),
                        new(bounds.Right - flare, bounds.Bottom),
                        new(bounds.X + flare,   bounds.Bottom),
                    };
                context.DrawPolygon(pts, fill, stroke);
                break;
            }

            // ── Cylinder (database) ──────────────────────────────────────────
            case NodeShape.Cylinder:
            {
                float ellipseH = bounds.Height * 0.15f;
                var body = new MermaidRect(bounds.X, bounds.Y + ellipseH, bounds.Width,
                    bounds.Height - ellipseH * 2);
                context.DrawRect(body, fill, stroke);
                context.DrawEllipse(
                    new MermaidPoint(bounds.CenterX, bounds.Y + ellipseH),
                    bounds.Width / 2f, ellipseH, fill, stroke);
                context.DrawEllipse(
                    new MermaidPoint(bounds.CenterX, bounds.Bottom - ellipseH),
                    bounds.Width / 2f, ellipseH, fill, stroke);
                break;
            }

            // ── Subroutine (double vertical bars) ────────────────────────────
            case NodeShape.Subroutine:
            {
                context.DrawRect(bounds, fill, stroke);
                float barX1 = bounds.X + 8f;
                float barX2 = bounds.Right - 8f;
                context.DrawLine(new(barX1, bounds.Y), new(barX1, bounds.Bottom), stroke);
                context.DrawLine(new(barX2, bounds.Y), new(barX2, bounds.Bottom), stroke);
                break;
            }

            // ── Asymmetric flag shape ────────────────────────────────────────
            case NodeShape.Asymmetric:
            {
                float notch = bounds.Height * 0.4f;
                var pts = new List<MermaidPoint>
                {
                    new(bounds.X,          bounds.Y),
                    new(bounds.Right,      bounds.Y),
                    new(bounds.Right + notch, bounds.CenterY),
                    new(bounds.Right,      bounds.Bottom),
                    new(bounds.X,          bounds.Bottom),
                };
                context.DrawPolygon(pts, fill, stroke);
                break;
            }

            // ── Rectangle (default) ──────────────────────────────────────────
            default:
                context.DrawRect(bounds, fill, stroke);
                break;
        }
    }
}
