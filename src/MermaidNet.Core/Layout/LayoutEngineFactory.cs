using MermaidNet.Core.Layout.Engines;
using MermaidNet.Core.Models;

namespace MermaidNet.Core.Layout;

/// <summary>
/// Returns the correct <see cref="ILayoutEngine"/> for a given <see cref="DiagramType"/>.
/// Engines are lazily constructed and cached as singletons (they are stateless).
/// </summary>
public static class LayoutEngineFactory
{
    private static readonly IReadOnlyDictionary<DiagramType, ILayoutEngine> _registry =
        BuildRegistry();

    private static Dictionary<DiagramType, ILayoutEngine> BuildRegistry()
    {
        var engines = new ILayoutEngine[]
        {
            new FlowchartLayoutEngine(),
            new SequenceDiagramLayoutEngine(),
            new ClassDiagramLayoutEngine(),
            new StateDiagramLayoutEngine(),      // covers both StateDiagram + StateDiagramV2
            new ErDiagramLayoutEngine(),
            new JourneyLayoutEngine(),
            new GanttLayoutEngine(),
            new PieLayoutEngine(),
            new QuadrantLayoutEngine(),
            new RequirementLayoutEngine(),
            new GitGraphLayoutEngine(),
            new C4LayoutEngine(),                // covers all 5 C4 variants
            new MindmapLayoutEngine(),
            new TimelineLayoutEngine(),
            new ZenUmlLayoutEngine(),
            new SankeyLayoutEngine(),
            new XyChartLayoutEngine(),
            new BlockDiagramLayoutEngine(),
            new PacketLayoutEngine(),
            new KanbanLayoutEngine(),
            new ArchitectureLayoutEngine(),
            new RadarLayoutEngine(),
            new TreemapLayoutEngine(),
        };

        var dict = new Dictionary<DiagramType, ILayoutEngine>();
        foreach (var engine in engines)
            foreach (var type in engine.SupportedTypes)
                dict[type] = engine;

        return dict;
    }

    /// <summary>
    /// Returns the <see cref="ILayoutEngine"/> for <paramref name="type"/>,
    /// or <see langword="null"/> if no engine is registered for the type.
    /// </summary>
    public static ILayoutEngine? GetEngine(DiagramType type)
        => _registry.TryGetValue(type, out var e) ? e : null;

    /// <summary>
    /// Returns the <see cref="ILayoutEngine"/> for <paramref name="type"/>,
    /// throwing <see cref="NotSupportedException"/> if none is registered.
    /// </summary>
    public static ILayoutEngine GetRequiredEngine(DiagramType type)
        => GetEngine(type) ?? throw new NotSupportedException(
            $"No layout engine is registered for diagram type '{type}'.");

    /// <summary>Returns all registered layout engines.</summary>
    public static IReadOnlyCollection<ILayoutEngine> All => _registry.Values.Distinct().ToList();
}
