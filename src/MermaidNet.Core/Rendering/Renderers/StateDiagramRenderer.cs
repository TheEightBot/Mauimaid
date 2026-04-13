using MermaidNet.Core.Common;
using MermaidNet.Core.Layout;
using MermaidNet.Core.Models;
using MermaidNet.Core.Models.State;

namespace MermaidNet.Core.Rendering.Renderers;

/// <summary>Renders state diagrams: state rounded boxes, transitions, start/end pseudo-states.</summary>
public sealed class StateDiagramRenderer : DiagramRendererBase
{
    public override DiagramType DiagramType => DiagramType.StateDiagram;

    public override async ValueTask<DiagramLayout> RenderAsync(
        DiagramModel diagram, IRenderContext context, RenderOptions options,
        CancellationToken cancellationToken = default)
    {
        var sd     = (StateDiagram)diagram;
        var theme  = ResolveTheme(options);
        var layout = await LayoutEngineFactory.GetRequiredEngine(DiagramType)
            .ComputeLayoutAsync(diagram,
                new LayoutOptions { TextMeasurer = t => context.MeasureText(t, DefaultText(theme)) },
                cancellationToken);

        context.Clear(options.Background);

        var fill      = DefaultFill(theme);
        var stroke    = DefaultStroke(theme);
        var text      = DefaultText(theme);
        var edgeStroke= new StrokeStyle { Color = theme.LineColor, Width = 1.5f };
        var blackFill = new FillStyle { Kind = FillKind.Solid, Color = MermaidColor.Black };

        foreach (var el in layout.Edges)
        {
            DrawEdge(context, el, edgeStroke);
            if (el.Points.Count >= 2)
                context.DrawArrowHead(el.Points[^2], el.Points[^1],
                    ArrowHeadType.Arrow, blackFill, edgeStroke);
        }

        foreach (var (id, nodeLayout) in layout.Nodes)
        {
            if (id == "[*]")
            {
                // Start/end pseudo-state — filled circle
                float r = Math.Min(nodeLayout.Bounds.Width, nodeLayout.Bounds.Height) / 2f;
                context.DrawEllipse(nodeLayout.Bounds.Center, r, r, blackFill, stroke);
            }
            else
            {
                context.DrawRoundRect(nodeLayout.Bounds, 8f, 8f, fill, stroke);
                DrawLabel(context, id, nodeLayout.Bounds, text);
            }
        }
        return layout;
    }
}
