using MermaidNet.Core.Common;
using MermaidNet.Core.Models;
using MermaidNet.Core.Models.ZenUml;

namespace MermaidNet.Core.Layout.Engines;

/// <summary>Simple vertical layout for ZenUML diagrams (reuses sequence-style).</summary>
internal sealed class ZenUmlLayoutEngine : ILayoutEngine
{
    public IReadOnlyList<DiagramType> SupportedTypes { get; } =
        [DiagramType.ZenUml];

    public ValueTask<DiagramLayout> ComputeLayoutAsync(
        DiagramModel diagram, LayoutOptions options, CancellationToken cancellationToken = default)
    {
        var layout = new DiagramLayout();
        // ZenUml stores raw body — create a single placeholder node
        float w = 400f, h = 300f;
        layout.Nodes["body"] = new NodeLayout
        {
            NodeId        = "body",
            Bounds        = new MermaidRect(0, 0, w, h),
            LabelPosition = new MermaidPoint(w / 2, h / 2),
        };
        layout.ContentBounds = new MermaidRect(0, 0, w, h);
        layout.ViewportSize  = new MermaidSize(w + options.NodeSpacingX * 2,
                                               h + options.NodeSpacingY * 2);
        return ValueTask.FromResult(layout);
    }
}
