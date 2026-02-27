using MermaidNet.Core.Common;
using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Treemap;

namespace MermaidNet.Core.Layout.Engines;

/// <summary>
/// Squarified treemap layout — recursively subdivides the canvas proportionally
/// to each node's value (or equal shares for containers with no direct value).
/// </summary>
internal sealed class TreemapLayoutEngine : ILayoutEngine
{
    public IReadOnlyList<DiagramType> SupportedTypes { get; } =
        [DiagramType.Treemap];

    public ValueTask<DiagramLayout> ComputeLayoutAsync(
        DiagramModel diagram, LayoutOptions options, CancellationToken cancellationToken = default)
    {
        var td     = (TreemapDiagram)diagram;
        var layout = new DiagramLayout();

        float w = 600f, h = 400f;
        float pad = 2f;

        if (td.Root != null)
            PlaceNode(layout, td.Root, new MermaidRect(0, 0, w, h), pad, 0);

        layout.ContentBounds = new MermaidRect(0, 0, w, h);
        layout.ViewportSize  = new MermaidSize(w + options.NodeSpacingX * 2,
                                               h + options.NodeSpacingY * 2);
        return ValueTask.FromResult(layout);
    }

    private static void PlaceNode(
        DiagramLayout layout, TreemapNode node,
        MermaidRect   bounds, float pad, int depth)
    {
        layout.Nodes[node.Label] = new NodeLayout
        {
            NodeId        = node.Label,
            Bounds        = bounds,
            LabelPosition = bounds.Center,
            Layer         = depth,
            Order         = 0,
        };

        if (node.Children.Count == 0) return;

        // Sum values (leaf nodes with Value > 0, else equal weight)
        double total = 0;
        foreach (var c in node.Children)
            total += c.Value > 0 ? c.Value : 1;
        if (total <= 0) total = node.Children.Count;

        // Alternate horizontal/vertical splits by depth
        bool horizontal = (depth % 2 == 0);
        float x = bounds.X + pad, y = bounds.Y + pad;
        float availW = bounds.Width  - pad * 2;
        float availH = bounds.Height - pad * 2;
        float cursor = horizontal ? x : y;

        for (int i = 0; i < node.Children.Count; i++)
        {
            double share = (node.Children[i].Value > 0 ? node.Children[i].Value : 1) / total;
            MermaidRect childBounds;

            if (horizontal)
            {
                float cw = (float)(availW * share);
                childBounds = new MermaidRect(cursor, y, cw - pad, availH);
                cursor += cw;
            }
            else
            {
                float ch = (float)(availH * share);
                childBounds = new MermaidRect(x, cursor, availW, ch - pad);
                cursor += ch;
            }

            PlaceNode(layout, node.Children[i], childBounds, pad, depth + 1);
        }
    }
}
