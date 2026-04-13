using MermaidNet.Core.Common;
using MermaidNet.Core.Layout;
using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Block;

namespace MermaidNet.Core.Rendering.Renderers;

/// <summary>Renders BlockDiagramRenderer diagrams using layout-engine positions.</summary>
public sealed class BlockDiagramRenderer : DiagramRendererBase
{
    public override DiagramType DiagramType => DiagramType.BlockDiagram;

    public override async ValueTask<DiagramLayout> RenderAsync(
        DiagramModel diagram, IRenderContext context, RenderOptions options,
        CancellationToken cancellationToken = default)
    {
        var theme  = ResolveTheme(options);
        var engine = LayoutEngineFactory.GetRequiredEngine(DiagramType);
        var layout = await engine.ComputeLayoutAsync(diagram, LayoutOptions.Default, cancellationToken);

        context.Clear(options.Background);

        var fill   = DefaultFill(theme);
        var stroke = DefaultStroke(theme);
        var text   = DefaultText(theme);
        var edgeSt = new StrokeStyle { Color = theme.LineColor, Width = 1.5f };

        foreach (var edge in layout.Edges)
            DrawEdge(context, edge, edgeSt);

        foreach (var (id, nodeLayout) in layout.Nodes)
        {
            context.DrawRoundRect(nodeLayout.Bounds, 6f, 6f, fill, stroke);
            DrawLabel(context, id, nodeLayout.Bounds, text);
        }
        return layout;
    }
}
