using MermaidNet.Core.Common;
using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Radar;

namespace MermaidNet.Core.Layout.Engines;

/// <summary>
/// Equal-angle spoke layout for radar charts.
/// Each axis gets a spoke node at the tip; dataset values become inner polygon vertices.
/// </summary>
internal sealed class RadarLayoutEngine : ILayoutEngine
{
    public IReadOnlyList<DiagramType> SupportedTypes { get; } =
        [DiagramType.RadarChart];

    public ValueTask<DiagramLayout> ComputeLayoutAsync(
        DiagramModel diagram, LayoutOptions options, CancellationToken cancellationToken = default)
    {
        var rd     = (RadarDiagram)diagram;
        var layout = new DiagramLayout();

        float radius = 200f;
        float cx = radius + options.NodeSpacingX;
        float cy = radius + options.NodeSpacingY;
        float nodeR = 10f;

        int axisCount = rd.Axes.Count;
        if (axisCount == 0)
        {
            layout.ContentBounds = MermaidRect.Empty;
            layout.ViewportSize  = new MermaidSize(100f, 100f);
            return ValueTask.FromResult(layout);
        }

        // Place axis tip nodes around the circle
        for (int i = 0; i < axisCount; i++)
        {
            double angle = -Math.PI / 2 + i * 2 * Math.PI / axisCount;
            float  px    = cx + (float)(Math.Cos(angle) * radius);
            float  py    = cy + (float)(Math.Sin(angle) * radius);
            var    rect  = MermaidRect.Centered(new MermaidPoint(px, py), nodeR * 2, nodeR * 2);
            layout.Nodes[rd.Axes[i]] = new NodeLayout
            {
                NodeId        = rd.Axes[i],
                Bounds        = rect,
                LabelPosition = new MermaidPoint(px, py - nodeR - 8),
                Layer         = 0,
                Order         = i,
            };
        }

        // Place dataset value nodes (inner polygon vertices)
        for (int ds = 0; ds < rd.Datasets.Count; ds++)
        {
            var dataset = rd.Datasets[ds];
            double maxVal = dataset.Values.Count > 0 ? dataset.Values.Max() : 1;
            if (maxVal <= 0) maxVal = 1;

            for (int vi = 0; vi < dataset.Values.Count && vi < axisCount; vi++)
            {
                double ratio  = dataset.Values[vi] / maxVal;
                double angle  = -Math.PI / 2 + vi * 2 * Math.PI / axisCount;
                float  r      = (float)(radius * ratio);
                float  px     = cx + (float)(Math.Cos(angle) * r);
                float  py     = cy + (float)(Math.Sin(angle) * r);
                string nodeId = $"{dataset.Label}[{vi}]";
                var    rect   = MermaidRect.Centered(new MermaidPoint(px, py), nodeR, nodeR);
                layout.Nodes[nodeId] = new NodeLayout
                {
                    NodeId        = nodeId,
                    Bounds        = rect,
                    LabelPosition = rect.Center,
                    Layer         = ds + 1,
                    Order         = vi,
                };
            }
        }

        float diam = (radius + options.NodeSpacingX) * 2;
        layout.ContentBounds = new MermaidRect(0, 0, diam, diam);
        layout.ViewportSize  = new MermaidSize(diam, diam);
        return ValueTask.FromResult(layout);
    }
}
