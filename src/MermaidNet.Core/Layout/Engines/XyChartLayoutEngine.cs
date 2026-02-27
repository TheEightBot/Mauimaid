using MermaidNet.Core.Common;
using MermaidNet.Core.Models;
using MermaidNet.Core.Models.XyChart;

namespace MermaidNet.Core.Layout.Engines;

/// <summary>
/// Cartesian axis layout for XY chart diagrams.
/// Places each data-point as a node on a scaled 2D grid.
/// </summary>
internal sealed class XyChartLayoutEngine : ILayoutEngine
{
    public IReadOnlyList<DiagramType> SupportedTypes { get; } =
        [DiagramType.XyChart];

    public ValueTask<DiagramLayout> ComputeLayoutAsync(
        DiagramModel diagram, LayoutOptions options, CancellationToken cancellationToken = default)
    {
        var xd     = (XyChartDiagram)diagram;
        var layout = new DiagramLayout();

        float plotW  = 400f;
        float plotH  = 300f;
        float barW   = 20f;
        float barGap = options.NodeSpacingX;

        int maxPts = xd.Series.Count > 0
            ? xd.Series.Max(s => s.Data.Count) : 0;
        if (maxPts == 0) maxPts = 1;

        float stepX = (plotW - barGap) / maxPts;

        for (int si = 0; si < xd.Series.Count; si++)
        {
            var series = xd.Series[si];
            double maxVal = series.Data.Count > 0 ? series.Data.Max() : 1;
            if (maxVal <= 0) maxVal = 1;

            for (int pi = 0; pi < series.Data.Count; pi++)
            {
                float px    = barGap + pi * stepX + stepX / 2f;
                float ratio = (float)(series.Data[pi] / maxVal);
                float ph    = ratio * plotH;
                float py    = plotH - ph;

                string id   = $"{series.Label}[{pi}]";
                var    rect = new MermaidRect(px - barW / 2f, py, barW, ph);
                layout.Nodes[id] = new NodeLayout
                {
                    NodeId        = id,
                    Bounds        = rect,
                    LabelPosition = rect.Center,
                    Layer         = si,
                    Order         = pi,
                };
            }
        }

        float totalW = plotW + barGap * 2;
        float totalH = plotH + options.NodeSpacingY * 2;
        layout.ContentBounds = new MermaidRect(0, 0, totalW, totalH);
        layout.ViewportSize  = new MermaidSize(totalW, totalH);
        return ValueTask.FromResult(layout);
    }
}
