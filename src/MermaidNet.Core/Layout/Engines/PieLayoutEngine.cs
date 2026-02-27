using MermaidNet.Core.Common;
using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Pie;

namespace MermaidNet.Core.Layout.Engines;

/// <summary>
/// Circular sector layout for pie charts.
/// Each section gets a node positioned at the arc centroid.
/// </summary>
internal sealed class PieLayoutEngine : ILayoutEngine
{
    public IReadOnlyList<DiagramType> SupportedTypes { get; } =
        [DiagramType.PieChart];

    public ValueTask<DiagramLayout> ComputeLayoutAsync(
        DiagramModel diagram, LayoutOptions options, CancellationToken cancellationToken = default)
    {
        var pd     = (PieDiagram)diagram;
        var layout = new DiagramLayout();

        float radius = 200f;
        float cx = radius + options.NodeSpacingX;
        float cy = radius + options.NodeSpacingY;
        float nodeW = options.MinNodeWidth + options.NodePaddingX * 2;
        float nodeH = options.MinNodeHeight + options.NodePaddingY * 2;

        double total = 0;
        foreach (var s in pd.Sections) total += s.Value;
        if (total <= 0) total = 1;

        double angle = -Math.PI / 2; // start at top
        int order = 0;
        foreach (var s in pd.Sections)
        {
            double span = 2 * Math.PI * s.Value / total;
            double mid  = angle + span / 2;
            float  lx   = cx + (float)(Math.Cos(mid) * (radius * 0.7));
            float  ly   = cy + (float)(Math.Sin(mid) * (radius * 0.7));
            var    rect = MermaidRect.Centered(new MermaidPoint(lx, ly), nodeW, nodeH);

            layout.Nodes[s.Label] = new NodeLayout
            {
                NodeId        = s.Label,
                Bounds        = rect,
                LabelPosition = rect.Center,
                Layer         = 0,
                Order         = order++,
            };
            angle += span;
        }

        float diam = radius * 2 + options.NodeSpacingX * 2;
        layout.ContentBounds = new MermaidRect(0, 0, diam, diam);
        layout.ViewportSize  = new MermaidSize(diam, diam);
        return ValueTask.FromResult(layout);
    }
}
