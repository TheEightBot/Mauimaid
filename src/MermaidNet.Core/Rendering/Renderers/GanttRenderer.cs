using MermaidNet.Core.Common;
using MermaidNet.Core.Layout;
using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Gantt;

namespace MermaidNet.Core.Rendering.Renderers;

/// <summary>Renders Gantt charts: date axis, section headers, task bars.</summary>
public sealed class GanttRenderer : DiagramRendererBase
{
    public override DiagramType DiagramType => DiagramType.GanttChart;

    public override async ValueTask<DiagramLayout> RenderAsync(
        DiagramModel diagram, IRenderContext context, RenderOptions options,
        CancellationToken cancellationToken = default)
    {
        var gd     = (GanttDiagram)diagram;
        var theme  = ResolveTheme(options);
        var layout = await LayoutEngineFactory.GetRequiredEngine(DiagramType)
            .ComputeLayoutAsync(diagram, LayoutOptions.Default, cancellationToken);

        context.Clear(options.Background);

        var taskFill   = new FillStyle { Kind = FillKind.Solid, Color = theme.PrimaryColor };
        var taskStroke = DefaultStroke(theme);
        var textStyle  = new TextStyle { Color = theme.PrimaryTextColor, FontSize = 12f,
                             Anchor = TextAnchor.Start };
        var titleStyle = new TextStyle { Color = theme.TitleColor, FontSize = 16f };

        // Title
        if (!string.IsNullOrEmpty(gd.Title))
            context.DrawText(gd.Title, new MermaidPoint(layout.ContentBounds.CenterX, 20f), titleStyle);

        foreach (var (id, nodeLayout) in layout.Nodes)
        {
            context.DrawRect(nodeLayout.Bounds, taskFill, taskStroke);
            DrawLabel(context, id, nodeLayout.Bounds, textStyle);
        }
        return layout;
    }
}
