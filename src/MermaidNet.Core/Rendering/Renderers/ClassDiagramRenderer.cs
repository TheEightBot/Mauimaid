using MermaidNet.Core.Common;
using MermaidNet.Core.Layout;
using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Class;

namespace MermaidNet.Core.Rendering.Renderers;

/// <summary>Renders class diagrams: class boxes (header + members), relationship lines.</summary>
public sealed class ClassDiagramRenderer : DiagramRendererBase
{
    public override DiagramType DiagramType => DiagramType.ClassDiagram;

    public override async ValueTask<DiagramLayout> RenderAsync(
        DiagramModel diagram, IRenderContext context, RenderOptions options,
        CancellationToken cancellationToken = default)
    {
        var cd     = (ClassDiagram)diagram;
        var theme  = ResolveTheme(options);
        var layout = await LayoutEngineFactory.GetRequiredEngine(DiagramType)
            .ComputeLayoutAsync(diagram,
                new LayoutOptions { TextMeasurer = t => context.MeasureText(t, DefaultText(theme)) },
                cancellationToken);

        context.Clear(options.Background);

        var fill   = DefaultFill(theme);
        var stroke = DefaultStroke(theme);
        var text   = DefaultText(theme);
        var edge   = new StrokeStyle { Color = theme.LineColor, Width = 1.5f };

        foreach (var el in layout.Edges)
            DrawEdge(context, el, edge);

        foreach (var (id, nodeLayout) in layout.Nodes)
        {
            context.DrawRect(nodeLayout.Bounds, fill, stroke);
            // Header divider
            float headerH = 28f;
            float divY = nodeLayout.Bounds.Y + headerH;
            context.DrawLine(
                new(nodeLayout.Bounds.X, divY),
                new(nodeLayout.Bounds.Right, divY), stroke);
            DrawLabel(context, id, new MermaidRect(
                nodeLayout.Bounds.X, nodeLayout.Bounds.Y,
                nodeLayout.Bounds.Width, headerH), text);
        }
        return layout;
    }
}
