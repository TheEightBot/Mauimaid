using MermaidNet.Core.Common;
using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Packet;

namespace MermaidNet.Core.Layout.Engines;

/// <summary>
/// Horizontal bit-field row layout for packet diagrams.
/// Each field is placed proportionally based on bit width; rows wrap after 32 bits.
/// </summary>
internal sealed class PacketLayoutEngine : ILayoutEngine
{
    public IReadOnlyList<DiagramType> SupportedTypes { get; } =
        [DiagramType.PacketDiagram];

    public ValueTask<DiagramLayout> ComputeLayoutAsync(
        DiagramModel diagram, LayoutOptions options, CancellationToken cancellationToken = default)
    {
        var pd      = (PacketDiagram)diagram;
        var layout  = new DiagramLayout();

        const int  bitsPerRow = 32;
        float      rowH       = MathF.Max(options.MinNodeHeight + options.NodePaddingY * 2, 40f);
        float      totalW     = 640f; // fixed row width
        float      bitW       = totalW / bitsPerRow;
        float      gapY       = options.NodeSpacingY;

        int  curBit = 0;
        int  order  = 0;

        foreach (var field in pd.Fields)
        {
            int bits  = field.End - field.Start + 1;
            int rowStart = curBit / bitsPerRow;
            int colStart = curBit % bitsPerRow;

            float x   = colStart * bitW;
            float y   = rowStart * (rowH + gapY);
            float w   = Math.Min(bits, bitsPerRow - colStart) * bitW;

            var rect  = new MermaidRect(x, y, w, rowH);
            string id = field.Label;
            layout.Nodes[id] = new NodeLayout
            {
                NodeId        = id,
                Bounds        = rect,
                LabelPosition = rect.Center,
                Layer         = rowStart,
                Order         = order++,
            };

            curBit += bits;
        }

        int totalRows = (curBit + bitsPerRow - 1) / bitsPerRow;
        float totalH  = Math.Max(totalRows, 1) * (rowH + gapY) - gapY;
        layout.ContentBounds = new MermaidRect(0, 0, totalW, totalH);
        layout.ViewportSize  = new MermaidSize(totalW + options.NodeSpacingX * 2,
                                               totalH + gapY * 2);
        return ValueTask.FromResult(layout);
    }
}
