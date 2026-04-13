using MermaidNet.Core.Common;
using MermaidNet.Core.Layout;
using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Journey;

namespace MermaidNet.Core.Rendering.Renderers;

/// <summary>Renders user journey diagrams: section bands and task score bars.</summary>
public sealed class JourneyRenderer : DiagramRendererBase
{
    public override DiagramType DiagramType => DiagramType.UserJourney;

    public override async ValueTask<DiagramLayout> RenderAsync(
        DiagramModel diagram, IRenderContext context, RenderOptions options,
        CancellationToken cancellationToken = default)
    {
        var jd     = (JourneyDiagram)diagram;
        var theme  = ResolveTheme(options);
        var layout = await LayoutEngineFactory.GetRequiredEngine(DiagramType)
            .ComputeLayoutAsync(diagram, LayoutOptions.Default, cancellationToken);

        context.Clear(options.Background);

        var fill   = DefaultFill(theme);
        var stroke = DefaultStroke(theme);
        var text   = DefaultText(theme);
        var title  = new TextStyle { Color = theme.TitleColor, FontSize = 16f };

        if (!string.IsNullOrEmpty(jd.Title))
            context.DrawText(jd.Title, new MermaidPoint(
                layout.ContentBounds.CenterX, 20f), title);

        foreach (var (id, nodeLayout) in layout.Nodes)
        {
            context.DrawRoundRect(nodeLayout.Bounds, 6f, 6f, fill, stroke);
            DrawLabel(context, id, nodeLayout.Bounds, text);
        }
        return layout;
    }
}
