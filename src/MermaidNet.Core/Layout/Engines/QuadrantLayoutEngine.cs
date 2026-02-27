using MermaidNet.Core.Common;
using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Quadrant;

namespace MermaidNet.Core.Layout.Engines;

/// <summary>
/// 2×2 grid layout for quadrant charts.
/// Data points are mapped from normalized [0,1] coordinates to pixel space.
/// </summary>
internal sealed class QuadrantLayoutEngine : ILayoutEngine
{
    public IReadOnlyList<DiagramType> SupportedTypes { get; } =
        [DiagramType.QuadrantChart];

    public ValueTask<DiagramLayout> ComputeLayoutAsync(
        DiagramModel diagram, LayoutOptions options, CancellationToken cancellationToken = default)
    {
        var qd     = (QuadrantDiagram)diagram;
        var layout = new DiagramLayout();

        float plotW = 400f, plotH = 400f;
        float nodeR = 10f;
        int   order = 0;

        foreach (var pt in qd.Points)
        {
            float px   = (float)pt.X * plotW;
            float py   = (1f - (float)pt.Y) * plotH; // flip Y
            var   rect = MermaidRect.Centered(new MermaidPoint(px, py), nodeR * 2, nodeR * 2);
            layout.Nodes[pt.Label] = new NodeLayout
            {
                NodeId        = pt.Label,
                Bounds        = rect,
                LabelPosition = new MermaidPoint(px, py - nodeR - 4),
                Layer         = 0,
                Order         = order++,
            };
        }

        layout.ContentBounds = new MermaidRect(0, 0, plotW, plotH);
        layout.ViewportSize  = new MermaidSize(plotW + options.NodeSpacingX * 2,
                                               plotH + options.NodeSpacingY * 2);
        return ValueTask.FromResult(layout);
    }
}
