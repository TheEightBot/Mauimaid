using MermaidNet.Core.Common;
using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Kanban;

namespace MermaidNet.Core.Layout.Engines;

/// <summary>
/// Equal-width vertical column layout for Kanban boards.
/// Each column stacks its cards vertically.
/// </summary>
internal sealed class KanbanLayoutEngine : ILayoutEngine
{
    public IReadOnlyList<DiagramType> SupportedTypes { get; } =
        [DiagramType.Kanban];

    public ValueTask<DiagramLayout> ComputeLayoutAsync(
        DiagramModel diagram, LayoutOptions options, CancellationToken cancellationToken = default)
    {
        var kd     = (KanbanDiagram)diagram;
        var layout = new DiagramLayout();

        float colW   = MathF.Max(options.MinNodeWidth  + options.NodePaddingX * 2, 160f);
        float cardH  = MathF.Max(options.MinNodeHeight + options.NodePaddingY * 2,  50f);
        float hdrH   = cardH + 10f;
        float gapX   = options.NodeSpacingX;
        float gapY   = options.NodeSpacingY;
        float colGap = gapX * 2;

        int colIdx = 0;
        foreach (var col in kd.Columns)
        {
            float x = colIdx * (colW + colGap);

            // Column header node
            string headId = $"__col_{colIdx}";
            var headRect  = new MermaidRect(x, 0, colW, hdrH);
            layout.Nodes[headId] = new NodeLayout
            {
                NodeId        = headId,
                Bounds        = headRect,
                LabelPosition = headRect.Center,
                Layer         = 0,
                Order         = colIdx,
            };

            float y = hdrH + gapY;
            int   cardOrder = 0;
            foreach (var card in col.Cards)
            {
                var rect = new MermaidRect(x, y, colW, cardH);
                layout.Nodes[card.Id] = new NodeLayout
                {
                    NodeId        = card.Id,
                    Bounds        = rect,
                    LabelPosition = rect.Center,
                    Layer         = 1,
                    Order         = cardOrder++,
                };
                y += cardH + gapY;
            }
            colIdx++;
        }

        float totalW = kd.Columns.Count * (colW + colGap) - colGap;
        float maxH   = layout.Nodes.Values.Select(n => n.Bounds.Bottom).DefaultIfEmpty(0).Max();
        layout.ContentBounds = new MermaidRect(0, 0, totalW, maxH);
        layout.ViewportSize  = new MermaidSize(totalW + colGap, maxH + gapY * 2);
        return ValueTask.FromResult(layout);
    }
}
