using MermaidNet.Core.Common;
using MermaidNet.Core.Layout;
using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Flowchart;

namespace MermaidNet.Core.Rendering.Renderers;

/// <summary>Renders flowchart diagrams: nodes in all shapes, directed edges, subgraph frames.</summary>
public sealed class FlowchartRenderer : DiagramRendererBase
{
    public override DiagramType DiagramType => DiagramType.Flowchart;

    public override async ValueTask RenderAsync(
        DiagramModel diagram, IRenderContext context, RenderOptions options,
        CancellationToken cancellationToken = default)
    {
        var fc     = (FlowchartDiagram)diagram;
        var theme  = ResolveTheme(options);
        var layout = await LayoutEngineFactory.GetRequiredEngine(DiagramType)
            .ComputeLayoutAsync(diagram, LayoutOptions.Default, cancellationToken);

        context.Clear(options.Background);

        // Draw subgraph cluster backgrounds
        var nodeFill   = DefaultFill(theme);
        var nodeStroke = DefaultStroke(theme);
        var edgeStroke = new StrokeStyle { Color = theme.LineColor, Width = 1.5f };
        var textStyle  = DefaultText(theme);

        // Draw edges first (below nodes)
        foreach (var edge in layout.Edges)
        {
            DrawEdge(context, edge, edgeStroke);
            if (edge.LabelPosition.HasValue)
            {
                // Find matching flowchart edge for label
                var fcEdge = fc.Edges.Find(e =>
                    e.SourceId == edge.SourceId && e.TargetId == edge.TargetId);
                if (fcEdge?.Label != null)
                    context.DrawText(fcEdge.Label, edge.LabelPosition.Value, textStyle);
            }
        }

        // Draw nodes
        foreach (var (id, nodeLayout) in layout.Nodes)
        {
            if (!fc.Nodes.TryGetValue(id, out var node)) continue;
            NodeShapeRenderer.Draw(context, nodeLayout.Bounds, node.Shape, nodeFill, nodeStroke);
            DrawLabel(context, node.Label ?? id, nodeLayout.Bounds, textStyle);
        }
    }
}
