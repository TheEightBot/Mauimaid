using MermaidNet.Core.Common;
using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Timeline;

namespace MermaidNet.Core.Layout.Engines;

/// <summary>Horizontal chronological axis layout for timeline diagrams.</summary>
internal sealed class TimelineLayoutEngine : ILayoutEngine
{
    public IReadOnlyList<DiagramType> SupportedTypes { get; } =
        [DiagramType.Timeline];

    public ValueTask<DiagramLayout> ComputeLayoutAsync(
        DiagramModel diagram, LayoutOptions options, CancellationToken cancellationToken = default)
    {
        var td     = (TimelineDiagram)diagram;
        var layout = new DiagramLayout();

        float nodeW  = MathF.Max(options.MinNodeWidth  + options.NodePaddingX * 2, 100f);
        float nodeH  = MathF.Max(options.MinNodeHeight + options.NodePaddingY * 2,  50f);
        float gapX   = options.NodeSpacingX;
        float x      = 0f;
        int   order  = 0;

        foreach (var section in td.Sections)
        {
            foreach (var period in section.Periods)
            {
                var rect = new MermaidRect(x, 0, nodeW, nodeH);
                layout.Nodes[period.Label] = new NodeLayout
                {
                    NodeId        = period.Label,
                    Bounds        = rect,
                    LabelPosition = rect.Center,
                    Layer         = 0,
                    Order         = order++,
                };
                x += nodeW + gapX;
            }
        }

        layout.ContentBounds = new MermaidRect(0, 0, x, nodeH);
        layout.ViewportSize  = new MermaidSize(x + gapX * 2, nodeH + options.NodeSpacingY * 2);
        return ValueTask.FromResult(layout);
    }
}
