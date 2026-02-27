using MermaidNet.Core.Common;
using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Gantt;

namespace MermaidNet.Core.Layout.Engines;

/// <summary>
/// Horizontal timeline layout for Gantt diagrams.
/// Each task occupies one row; the x-axis represents date/duration.
/// Without real date parsing, tasks are laid out with equal widths.
/// </summary>
internal sealed class GanttLayoutEngine : ILayoutEngine
{
    public IReadOnlyList<DiagramType> SupportedTypes { get; } =
        [DiagramType.GanttChart];

    public ValueTask<DiagramLayout> ComputeLayoutAsync(
        DiagramModel diagram, LayoutOptions options, CancellationToken cancellationToken = default)
    {
        var gd     = (GanttDiagram)diagram;
        var layout = new DiagramLayout();

        float rowH    = MathF.Max(options.MinNodeHeight + options.NodePaddingY * 2, 30f);
        float taskW   = MathF.Max(options.MinNodeWidth  + options.NodePaddingX * 2, 120f);
        float gutter  = options.NodeSpacingY;
        float labelW  = 140f; // left gutter for labels
        float y       = 0f;
        int   order   = 0;

        foreach (var section in gd.Sections)
        {
            foreach (var task in section.Tasks)
            {
                string id = task.Description;
                var rect  = new MermaidRect(labelW, y, taskW, rowH);
                layout.Nodes[id] = new NodeLayout
                {
                    NodeId        = id,
                    Bounds        = rect,
                    LabelPosition = rect.Center,
                    Layer         = 0,
                    Order         = order++,
                };
                y += rowH + gutter;
            }
        }

        float totalH = y;
        float totalW = labelW + taskW + options.NodeSpacingX * 2;
        layout.ContentBounds = new MermaidRect(0, 0, totalW, totalH);
        layout.ViewportSize  = new MermaidSize(totalW + options.NodeSpacingX * 2,
                                               totalH + options.NodeSpacingY * 2);
        return ValueTask.FromResult(layout);
    }
}
