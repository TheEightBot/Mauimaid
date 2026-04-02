using MermaidNet.Core.Common;
using MermaidNet.Core.Layout;
using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Pie;

namespace MermaidNet.Core.Rendering.Renderers;

/// <summary>Renders pie charts: coloured sector slices with percentage labels.</summary>
public sealed class PieRenderer : DiagramRendererBase
{
    public override DiagramType DiagramType => DiagramType.PieChart;

    // Palette for sectors
    private static readonly MermaidColor[] SectorColors =
    [
        MermaidColor.Parse("#ffd700"), MermaidColor.Parse("#ff8c00"),
        MermaidColor.Parse("#ff6347"), MermaidColor.Parse("#4682b4"),
        MermaidColor.Parse("#32cd32"), MermaidColor.Parse("#ba55d3"),
        MermaidColor.Parse("#20b2aa"), MermaidColor.Parse("#dc143c"),
    ];

    public override async ValueTask<DiagramLayout> RenderAsync(
        DiagramModel diagram, IRenderContext context, RenderOptions options,
        CancellationToken cancellationToken = default)
    {
        var pd     = (PieDiagram)diagram;
        var theme  = ResolveTheme(options);
        var layout = await LayoutEngineFactory.GetRequiredEngine(DiagramType)
            .ComputeLayoutAsync(diagram, LayoutOptions.Default, cancellationToken);

        context.Clear(options.Background);

        float cx = layout.ContentBounds.CenterX;
        float cy = layout.ContentBounds.CenterY;
        float radius = Math.Min(cx, cy) * 0.8f;

        double total = pd.Sections.Sum(s => s.Value);
        if (total <= 0) total = 1;

        double startAngle = -Math.PI / 2;
        var    textStyle  = new TextStyle { Color = MermaidColor.White, FontSize = 12f };
        var    stroke     = new StrokeStyle { Color = MermaidColor.White, Width = 1f };

        for (int i = 0; i < pd.Sections.Count; i++)
        {
            var    s      = pd.Sections[i];
            double span   = 2 * Math.PI * s.Value / total;
            double midAng = startAngle + span / 2;

            var fill = new FillStyle
            {
                Kind  = FillKind.Solid,
                Color = SectorColors[i % SectorColors.Length],
            };

            // Draw sector as an approximated polygon
            int steps = Math.Max(3, (int)(span * 20));
            var pts   = new List<MermaidPoint>(steps + 2)
                { new(cx, cy) };
            for (int j = 0; j <= steps; j++)
            {
                double a = startAngle + span * j / steps;
                pts.Add(new((float)(cx + Math.Cos(a) * radius),
                            (float)(cy + Math.Sin(a) * radius)));
            }
            context.DrawPolygon(pts, fill, stroke);

            // Label at arc centroid
            float lx = cx + (float)(Math.Cos(midAng) * radius * 0.65f);
            float ly = cy + (float)(Math.Sin(midAng) * radius * 0.65f);
            double pct = s.Value / total * 100;
            context.DrawText($"{pct:F1}%", new MermaidPoint(lx, ly), textStyle);

            startAngle += span;
        }

        // Title
        if (!string.IsNullOrEmpty(pd.Title))
            context.DrawText(pd.Title, new MermaidPoint(cx, 20f),
                new TextStyle { Color = theme.TitleColor, FontSize = 16f });
        return layout;
    }
}
