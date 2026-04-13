using MermaidNet.Core.Common;
using MermaidNet.Core.Layout;
using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Er;

namespace MermaidNet.Core.Rendering.Renderers;

/// <summary>Renders ER diagrams: entity tables with attribute rows, relationship lines.</summary>
public sealed class ErDiagramRenderer : DiagramRendererBase
{
    public override DiagramType DiagramType => DiagramType.ErDiagram;

    public override async ValueTask<DiagramLayout> RenderAsync(
        DiagramModel diagram, IRenderContext context, RenderOptions options,
        CancellationToken cancellationToken = default)
    {
        var er     = (ErDiagram)diagram;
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

        foreach (var (name, nodeLayout) in layout.Nodes)
        {
            context.DrawRect(nodeLayout.Bounds, fill, stroke);
            // Header
            float headerH = 26f;
            float divY = nodeLayout.Bounds.Y + headerH;
            context.DrawLine(new(nodeLayout.Bounds.X, divY),
                             new(nodeLayout.Bounds.Right, divY), stroke);
            DrawLabel(context, name, new MermaidRect(
                nodeLayout.Bounds.X, nodeLayout.Bounds.Y,
                nodeLayout.Bounds.Width, headerH), text);

            // Draw attributes
            if (er.Entities.TryGetValue(name, out var entity))
            {
                float attrY = divY + 4f;
                var   attrStyle = new TextStyle { Color = theme.TextColor, FontSize = 12f,
                    Anchor = TextAnchor.Start };
                foreach (var attr in entity.Attributes)
                {
                    string marker = attr.IsPrimaryKey ? "PK " : attr.IsForeignKey ? "FK " : "";
                    context.DrawText($"{marker}{attr.Type} {attr.Name}",
                        new MermaidPoint(nodeLayout.Bounds.X + 8, attrY), attrStyle);
                    attrY += 18f;
                }
            }
        }
        return layout;
    }
}
