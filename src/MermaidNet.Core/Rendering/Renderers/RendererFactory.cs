using MermaidNet.Core.Models;

namespace MermaidNet.Core.Rendering.Renderers;

/// <summary>
/// Returns the correct <see cref="IDiagramRenderer"/> for a given <see cref="DiagramType"/>.
/// Renderers are stateless singletons cached in the factory.
/// </summary>
public static class RendererFactory
{
    private static readonly IReadOnlyDictionary<DiagramType, IDiagramRenderer> _registry =
        BuildRegistry();

    private static Dictionary<DiagramType, IDiagramRenderer> BuildRegistry()
    {
        var renderers = new IDiagramRenderer[]
        {
            new FlowchartRenderer(),
            new SequenceDiagramRenderer(),
            new ClassDiagramRenderer(),
            new StateDiagramRenderer(),
            new ErDiagramRenderer(),
            new JourneyRenderer(),
            new GanttRenderer(),
            new PieRenderer(),
            new QuadrantRenderer(),
            new RequirementRenderer(),
            new GitGraphRenderer(),
            new C4Renderer(),
            new MindmapRenderer(),
            new TimelineRenderer(),
            new ZenUmlRenderer(),
            new SankeyRenderer(),
            new XyChartRenderer(),
            new BlockDiagramRenderer(),
            new PacketRenderer(),
            new KanbanRenderer(),
            new ArchitectureRenderer(),
            new RadarChartRenderer(),
            new TreemapRenderer(),
        };

        var dict = new Dictionary<DiagramType, IDiagramRenderer>();
        foreach (var r in renderers)
        {
            dict[r.DiagramType] = r;
            // StateDiagramV2 reuses StateDiagramRenderer
            if (r.DiagramType == DiagramType.StateDiagram)
                dict[DiagramType.StateDiagramV2] = r;
            // All C4 variants reuse C4Renderer
            if (r.DiagramType == DiagramType.C4Context)
            {
                dict[DiagramType.C4Container]  = r;
                dict[DiagramType.C4Component]  = r;
                dict[DiagramType.C4Dynamic]    = r;
                dict[DiagramType.C4Deployment] = r;
            }
        }
        return dict;
    }

    /// <summary>
    /// Returns the <see cref="IDiagramRenderer"/> for <paramref name="type"/>,
    /// or <see langword="null"/> if none is registered.
    /// </summary>
    public static IDiagramRenderer? GetRenderer(DiagramType type)
        => _registry.TryGetValue(type, out var r) ? r : null;

    /// <summary>
    /// Returns the <see cref="IDiagramRenderer"/> for <paramref name="type"/>,
    /// throwing <see cref="NotSupportedException"/> if none is registered.
    /// </summary>
    public static IDiagramRenderer GetRequiredRenderer(DiagramType type)
        => GetRenderer(type) ?? throw new NotSupportedException(
            $"No renderer is registered for diagram type '{type}'.");
}
