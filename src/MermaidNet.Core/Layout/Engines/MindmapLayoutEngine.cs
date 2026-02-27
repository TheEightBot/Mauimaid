using MermaidNet.Core.Common;
using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Mindmap;

namespace MermaidNet.Core.Layout.Engines;

/// <summary>
/// Radial tree layout for mindmap diagrams (Reingold-Tilford inspired).
/// The root is centered; children are fanned out at increasing radii.
/// </summary>
internal sealed class MindmapLayoutEngine : ILayoutEngine
{
    public IReadOnlyList<DiagramType> SupportedTypes { get; } =
        [DiagramType.Mindmap];

    public ValueTask<DiagramLayout> ComputeLayoutAsync(
        DiagramModel diagram, LayoutOptions options, CancellationToken cancellationToken = default)
    {
        var md     = (MindmapDiagram)diagram;
        var layout = new DiagramLayout();

        if (md.Root == null)
        {
            layout.ContentBounds = MermaidRect.Empty;
            layout.ViewportSize  = new MermaidSize(100f, 100f);
            return ValueTask.FromResult(layout);
        }

        float cx = 400f, cy = 400f;
        PlaceNode(layout, md.Root, cx, cy, 0, 0, Math.PI * 2, options, 0);

        layout.ContentBounds = new MermaidRect(0, 0, cx * 2, cy * 2);
        layout.ViewportSize  = new MermaidSize(cx * 2 + options.NodeSpacingX * 2,
                                               cy * 2 + options.NodeSpacingY * 2);
        return ValueTask.FromResult(layout);
    }

    private static void PlaceNode(
        DiagramLayout layout, MindmapNode node,
        float cx, float cy,
        float angleStart, double angleRange,
        double fullAngle,
        LayoutOptions options, int depth)
    {
        float nodeW = options.MinNodeWidth  + options.NodePaddingX * 2;
        float nodeH = options.MinNodeHeight + options.NodePaddingY * 2;
        float radius = depth == 0 ? 0 : depth * (nodeW + options.NodeSpacingX * 2);

        double midAngle = angleStart + angleRange / 2;
        float  px = cx + (float)(Math.Cos(midAngle) * radius);
        float  py = cy + (float)(Math.Sin(midAngle) * radius);
        var    rect = MermaidRect.Centered(new MermaidPoint(px, py), nodeW, nodeH);

        layout.Nodes[node.Label] = new NodeLayout
        {
            NodeId        = node.Label,
            Bounds        = rect,
            LabelPosition = rect.Center,
            Layer         = depth,
            Order         = 0,
        };

        if (node.Children.Count > 0)
        {
            double childRange = depth == 0 ? fullAngle : angleRange;
            double step       = childRange / node.Children.Count;
            for (int i = 0; i < node.Children.Count; i++)
            {
                double childStart = angleStart + i * step;
                PlaceNode(layout, node.Children[i], cx, cy,
                    (float)childStart, step, fullAngle, options, depth + 1);
            }
        }
    }
}
