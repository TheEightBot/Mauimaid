using MermaidNet.Core.Common;
using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Sankey;

namespace MermaidNet.Core.Layout.Engines;

/// <summary>
/// Columnar flow layout for Sankey diagrams.
/// Nodes are placed in columns determined by connectivity;
/// flows are proportional bands between adjacent columns.
/// </summary>
internal sealed class SankeyLayoutEngine : ILayoutEngine
{
    public IReadOnlyList<DiagramType> SupportedTypes { get; } =
        [DiagramType.Sankey];

    public ValueTask<DiagramLayout> ComputeLayoutAsync(
        DiagramModel diagram, LayoutOptions options, CancellationToken cancellationToken = default)
    {
        var sd     = (SankeyDiagram)diagram;
        var layout = new DiagramLayout();

        // Build a graph to find column depth
        var g = new LayoutGraph();
        foreach (var link in sd.Links)
        {
            g.AddNode(link.SourceId);
            g.AddNode(link.TargetId);
            g.AddEdge(link.SourceId, link.TargetId);
        }
        var layers = LayerAssignment.Assign(g);

        float nodeW  = MathF.Max(options.MinNodeWidth  + options.NodePaddingX * 2, 20f);
        float nodeH  = MathF.Max(options.MinNodeHeight + options.NodePaddingY * 2, 40f);
        float colGap = MathF.Max(options.NodeSpacingX, 80f);
        float rowGap = MathF.Max(options.NodeSpacingY, 10f);

        // Group nodes by layer
        var byLayer = new Dictionary<int, List<string>>();
        foreach (var (id, l) in layers)
        {
            if (!byLayer.TryGetValue(l, out var list)) byLayer[l] = list = [];
            list.Add(id);
        }

        int order = 0;
        foreach (var (l, nodes) in byLayer.OrderBy(kv => kv.Key))
        {
            float x = l * (nodeW + colGap);
            float y = 0;
            foreach (var id in nodes)
            {
                var rect = new MermaidRect(x, y, nodeW, nodeH);
                layout.Nodes[id] = new NodeLayout
                {
                    NodeId        = id,
                    Bounds        = rect,
                    LabelPosition = rect.Center,
                    Layer         = l,
                    Order         = order++,
                };
                y += nodeH + rowGap;
            }
        }

        // Route edges
        foreach (var link in sd.Links)
        {
            if (layout.Nodes.TryGetValue(link.SourceId, out var srcN) &&
                layout.Nodes.TryGetValue(link.TargetId, out var dstN))
            {
                var edge = new EdgeLayout
                {
                    SourceId      = link.SourceId,
                    TargetId      = link.TargetId,
                    LabelPosition = srcN.Bounds.Center.MidpointTo(dstN.Bounds.Center),
                };
                edge.Points.AddRange(EdgeRouter.Straight(srcN.Bounds, dstN.Bounds));
                layout.Edges.Add(edge);
            }
        }

        float totalW = (byLayer.Keys.DefaultIfEmpty(0).Max() + 1) * (nodeW + colGap);
        float totalH = byLayer.Values.Select(v => v.Count).DefaultIfEmpty(0).Max() * (nodeH + rowGap);
        layout.ContentBounds = new MermaidRect(0, 0, totalW, totalH);
        layout.ViewportSize  = new MermaidSize(totalW + colGap, totalH + rowGap);
        return ValueTask.FromResult(layout);
    }
}
