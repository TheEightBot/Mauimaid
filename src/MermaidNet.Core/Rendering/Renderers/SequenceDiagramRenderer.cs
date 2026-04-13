using MermaidNet.Core.Common;
using MermaidNet.Core.Layout;
using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Sequence;

namespace MermaidNet.Core.Rendering.Renderers;

/// <summary>
/// Renders sequence diagrams: participant boxes, lifelines, message arrows, and activation bars.
/// </summary>
public sealed class SequenceDiagramRenderer : DiagramRendererBase
{
    public override DiagramType DiagramType => DiagramType.SequenceDiagram;

    public override async ValueTask<DiagramLayout> RenderAsync(
        DiagramModel diagram, IRenderContext context, RenderOptions options,
        CancellationToken cancellationToken = default)
    {
        var sd     = (SequenceDiagram)diagram;
        var theme  = ResolveTheme(options);
        var layout = await LayoutEngineFactory.GetRequiredEngine(DiagramType)
            .ComputeLayoutAsync(diagram, LayoutOptions.Default, cancellationToken);

        context.Clear(options.Background);

        var actorFill   = new FillStyle { Kind = FillKind.Solid, Color = theme.ActorBkg };
        var actorStroke = new StrokeStyle { Color = theme.ActorBorder, Width = 1.5f };
        var lifeStroke  = new StrokeStyle { Color = theme.ActorLineColor, Width = 1f,
                              DashPattern = [4f, 4f] };
        var msgStroke   = new StrokeStyle { Color = theme.SignalColor, Width = 1.5f };
        var textStyle   = new TextStyle { Color = theme.ActorTextColor, FontSize = 13f };

        // Draw participant boxes and lifelines
        foreach (var (id, nodeLayout) in layout.Nodes)
        {
            context.DrawRect(nodeLayout.Bounds, actorFill, actorStroke);
            DrawLabel(context, id, nodeLayout.Bounds, textStyle);

            // Draw lifeline (dashed vertical line below participant box)
            float lx = nodeLayout.Bounds.CenterX;
            float ly = nodeLayout.Bounds.Bottom;
            float lh = layout.ContentBounds.Height - ly;
            if (lh > 0)
                context.DrawLine(new(lx, ly), new(lx, ly + lh), lifeStroke);
        }

        // Draw message arrows
        foreach (var edge in layout.Edges)
        {
            DrawEdge(context, edge, msgStroke);
            // Arrowhead at destination
            if (edge.Points.Count >= 2)
            {
                var tip  = edge.Points[^1];
                var prev = edge.Points[^2];
                context.DrawArrowHead(prev, tip, ArrowHeadType.OpenArrow, actorFill, msgStroke);
            }
        }
        return layout;
    }
}
