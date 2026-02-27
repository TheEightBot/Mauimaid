using MermaidNet.Core.Common;

namespace MermaidNet.Core.Layout;

/// <summary>
/// Computes waypoints for edges given source and target node bounding boxes.
/// </summary>
internal static class EdgeRouter
{
    /// <summary>
    /// Returns a list of waypoints for a straight edge (just the two centre points).
    /// </summary>
    public static List<MermaidPoint> Straight(MermaidRect src, MermaidRect dst)
        => [src.Center, dst.Center];

    /// <summary>
    /// Returns orthogonal waypoints: exits the source node vertically/horizontally,
    /// routes to the target with a mid-point bend.
    /// </summary>
    public static List<MermaidPoint> Orthogonal(
        MermaidRect     src,
        MermaidRect     dst,
        LayoutDirection direction)
    {
        if (direction is LayoutDirection.TopDown or LayoutDirection.BottomUp)
        {
            // Exit bottom of src, enter top of dst
            float srcExit = direction == LayoutDirection.TopDown
                ? src.Bottom : src.Y;
            float dstEnter = direction == LayoutDirection.TopDown
                ? dst.Y : dst.Bottom;
            float midY = (srcExit + dstEnter) / 2f;
            return
            [
                new MermaidPoint(src.CenterX, srcExit),
                new MermaidPoint(src.CenterX, midY),
                new MermaidPoint(dst.CenterX, midY),
                new MermaidPoint(dst.CenterX, dstEnter),
            ];
        }
        else
        {
            // Exit right of src, enter left of dst
            float srcExit  = direction == LayoutDirection.LeftRight
                ? src.Right : src.X;
            float dstEnter = direction == LayoutDirection.LeftRight
                ? dst.X    : dst.Right;
            float midX = (srcExit + dstEnter) / 2f;
            return
            [
                new MermaidPoint(srcExit,  src.CenterY),
                new MermaidPoint(midX,     src.CenterY),
                new MermaidPoint(midX,     dst.CenterY),
                new MermaidPoint(dstEnter, dst.CenterY),
            ];
        }
    }

    /// <summary>
    /// Returns cubic Bézier control points for a curved edge.
    /// </summary>
    public static List<MermaidPoint> Spline(
        MermaidRect     src,
        MermaidRect     dst,
        LayoutDirection direction)
    {
        var pts = Orthogonal(src, dst, direction);
        if (pts.Count < 2) return pts;
        // Convert polyline to a simple cubic Bézier (P0 C1 C2 P3)
        var p0 = pts[0];
        var p3 = pts[^1];
        float t = 0.4f;
        var c1 = direction is LayoutDirection.TopDown or LayoutDirection.BottomUp
            ? new MermaidPoint(p0.X, p0.Y + t * (p3.Y - p0.Y))
            : new MermaidPoint(p0.X + t * (p3.X - p0.X), p0.Y);
        var c2 = direction is LayoutDirection.TopDown or LayoutDirection.BottomUp
            ? new MermaidPoint(p3.X, p3.Y - t * (p3.Y - p0.Y))
            : new MermaidPoint(p3.X - t * (p3.X - p0.X), p3.Y);
        return [p0, c1, c2, p3];
    }

    /// <summary>
    /// Convenience: routes an edge using the given <see cref="EdgeRouting"/> style.
    /// </summary>
    public static List<MermaidPoint> Route(
        MermaidRect     src,
        MermaidRect     dst,
        EdgeRouting     routing,
        LayoutDirection direction)
    => routing switch
    {
        EdgeRouting.Straight     => Straight(src, dst),
        EdgeRouting.Spline
            or EdgeRouting.BasisSpline => Spline(src, dst, direction),
        _                        => Orthogonal(src, dst, direction),
    };
}
