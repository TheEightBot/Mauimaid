using MermaidNet.Core.Common;
using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Block;

namespace MermaidNet.Core.Layout.Engines;

/// <summary>
/// Column-grid placement layout for block diagrams.
/// Elements are placed row by row respecting the declared column count.
/// </summary>
internal sealed class BlockDiagramLayoutEngine : ILayoutEngine
{
    public IReadOnlyList<DiagramType> SupportedTypes { get; } =
        [DiagramType.BlockDiagram];

    public ValueTask<DiagramLayout> ComputeLayoutAsync(
        DiagramModel diagram, LayoutOptions options, CancellationToken cancellationToken = default)
    {
        var bd     = (BlockDiagram)diagram;
        var layout = new DiagramLayout();

        int cols    = bd.Columns > 0 ? bd.Columns : 3;
        float nodeW = MathF.Max(options.MinNodeWidth  + options.NodePaddingX * 2, 80f);
        float nodeH = MathF.Max(options.MinNodeHeight + options.NodePaddingY * 2, 50f);
        float gapX  = options.NodeSpacingX;
        float gapY  = options.NodeSpacingY;

        int order = 0;
        foreach (var el in bd.Elements)
        {
            int col = order % cols;
            int row = order / cols;
            float x = col * (nodeW + gapX);
            float y = row * (nodeH + gapY);
            var   rect = new MermaidRect(x, y, nodeW, nodeH);
            layout.Nodes[el.Id] = new NodeLayout
            {
                NodeId        = el.Id,
                Bounds        = rect,
                LabelPosition = rect.Center,
                Layer         = row,
                Order         = col,
            };
            order++;
        }

        // Route edges
        foreach (var edge in bd.Edges)
        {
            if (layout.Nodes.TryGetValue(edge.SourceId, out var src) &&
                layout.Nodes.TryGetValue(edge.TargetId, out var dst))
            {
                var el = new EdgeLayout
                {
                    SourceId      = edge.SourceId,
                    TargetId      = edge.TargetId,
                    LabelPosition = src.Bounds.Center.MidpointTo(dst.Bounds.Center),
                };
                el.Points.AddRange(EdgeRouter.Straight(src.Bounds, dst.Bounds));
                layout.Edges.Add(el);
            }
        }

        int totalRows = (order + cols - 1) / cols;
        float totalW  = cols * (nodeW + gapX) - gapX;
        float totalH  = totalRows * (nodeH + gapY) - gapY;
        layout.ContentBounds = new MermaidRect(0, 0, totalW, totalH);
        layout.ViewportSize  = new MermaidSize(totalW + gapX * 2, totalH + gapY * 2);
        return ValueTask.FromResult(layout);
    }
}
