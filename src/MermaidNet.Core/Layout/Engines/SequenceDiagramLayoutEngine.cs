using MermaidNet.Core.Common;
using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Sequence;

namespace MermaidNet.Core.Layout.Engines;

/// <summary>
/// Fixed-column participant layout for sequence diagrams.
/// Participants are evenly spaced horizontally; messages are stacked vertically.
/// </summary>
internal sealed class SequenceDiagramLayoutEngine : ILayoutEngine
{
    public IReadOnlyList<DiagramType> SupportedTypes { get; } =
        [DiagramType.SequenceDiagram];

    public ValueTask<DiagramLayout> ComputeLayoutAsync(
        DiagramModel diagram, LayoutOptions options, CancellationToken cancellationToken = default)
    {
        var sd     = (SequenceDiagram)diagram;
        var layout = new DiagramLayout();

        float colWidth  = MathF.Max(options.MinNodeWidth  + options.NodePaddingX * 2, 120f);
        float rowHeight = MathF.Max(options.MinNodeHeight + options.NodePaddingY * 2,  40f);
        float msgY      = rowHeight + options.NodeSpacingY;

        // Lay out participants (SequenceParticipant.Id is the unique identifier)
        int col = 0;
        foreach (var p in sd.Participants)
        {
            float x = col * (colWidth + options.NodeSpacingX);
            layout.Nodes[p.Id] = new NodeLayout
            {
                NodeId        = p.Id,
                Bounds        = new MermaidRect(x, 0, colWidth, rowHeight),
                LabelPosition = new MermaidPoint(x + colWidth / 2f, rowHeight / 2f),
                Layer         = 0,
                Order         = col,
            };
            col++;
        }

        // Messages are stored as typed objects in sd.Elements
        int row = 0;
        foreach (var element in sd.Elements)
        {
            if (element is not SequenceMessage msg) continue;

            float y   = msgY + row * (rowHeight + options.NodeSpacingY);
            EnsureParticipantNode(layout, msg.FromId, layout.Nodes.Count, colWidth, rowHeight, options);
            EnsureParticipantNode(layout, msg.ToId,   layout.Nodes.Count, colWidth, rowHeight, options);

            if (layout.Nodes.TryGetValue(msg.FromId, out var srcNode) &&
                layout.Nodes.TryGetValue(msg.ToId,   out var dstNode))
            {
                float srcX = srcNode.Bounds.CenterX;
                float dstX = dstNode.Bounds.CenterX;
                var edge = new EdgeLayout
                {
                    SourceId      = msg.FromId,
                    TargetId      = msg.ToId,
                    LabelPosition = new MermaidPoint((srcX + dstX) / 2f, y - 10f),
                };
                edge.Points.Add(new MermaidPoint(srcX, y));
                edge.Points.Add(new MermaidPoint(dstX, y));
                layout.Edges.Add(edge);
            }
            row++;
        }

        float totalW = col * (colWidth + options.NodeSpacingX);
        float totalH = msgY + row * (rowHeight + options.NodeSpacingY);
        layout.ContentBounds = new MermaidRect(0, 0, totalW, totalH);
        layout.ViewportSize  = new MermaidSize(totalW + options.NodeSpacingX * 2,
                                               totalH + options.NodeSpacingY * 2);
        return ValueTask.FromResult(layout);
    }

    private static void EnsureParticipantNode(
        DiagramLayout layout, string id, int colHint,
        float colWidth, float rowHeight, LayoutOptions options)
    {
        if (layout.Nodes.ContainsKey(id)) return;
        float x = colHint * (colWidth + options.NodeSpacingX);
        layout.Nodes[id] = new NodeLayout
        {
            NodeId        = id,
            Bounds        = new MermaidRect(x, 0, colWidth, rowHeight),
            LabelPosition = new MermaidPoint(x + colWidth / 2f, rowHeight / 2f),
            Layer         = 0,
            Order         = colHint,
        };
    }
}
