using MermaidNet.Core.Common;
using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Journey;

namespace MermaidNet.Core.Layout.Engines;

/// <summary>Horizontal timeline layout for user journey diagrams.</summary>
internal sealed class JourneyLayoutEngine : ILayoutEngine
{
    public IReadOnlyList<DiagramType> SupportedTypes { get; } =
        [DiagramType.UserJourney];

    public ValueTask<DiagramLayout> ComputeLayoutAsync(
        DiagramModel diagram, LayoutOptions options, CancellationToken cancellationToken = default)
    {
        var jd     = (JourneyDiagram)diagram;
        var layout = new DiagramLayout();

        float nodeW  = MathF.Max(options.MinNodeWidth  + options.NodePaddingX * 2, 100f);
        float nodeH  = MathF.Max(options.MinNodeHeight + options.NodePaddingY * 2,  60f);
        float gapX   = options.NodeSpacingX;
        float x      = 0f;
        int   order  = 0;

        foreach (var section in jd.Sections)
        {
            foreach (var task in section.Tasks)
            {
                var rect = new MermaidRect(x, 0, nodeW, nodeH);
                layout.Nodes[task.Description] = new NodeLayout
                {
                    NodeId        = task.Description,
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
