using MermaidNet.Core.Models;
using System.Reflection;

namespace MermaidNet.Sample.Maui;

/// <summary>
/// Provides embedded sample Mermaid diagram source strings for each <see cref="DiagramType"/>.
/// </summary>
public static class SampleDiagramProvider
{
    private static readonly Dictionary<DiagramType, string> _samples = BuildSamples();

    /// <summary>Returns the sample source for a given diagram type, or <see langword="null"/> if unavailable.</summary>
    public static string? Get(DiagramType type) =>
        _samples.TryGetValue(type, out var src) ? src : null;

    /// <summary>All available sample entries ordered by type name.</summary>
    public static IReadOnlyList<(DiagramType Type, string Label, string Source)> All =>
        _samples
            .Select(kv => (kv.Key, kv.Key.ToString(), kv.Value))
            .OrderBy(t => t.Item2)
            .ToList();

    private static Dictionary<DiagramType, string> BuildSamples()
    {
        // First try to load embedded .mmd resource files
        var result = new Dictionary<DiagramType, string>();
        var asm    = Assembly.GetExecutingAssembly();
        foreach (var name in asm.GetManifestResourceNames())
        {
            if (!name.EndsWith(".mmd", StringComparison.OrdinalIgnoreCase)) continue;
            using var stream = asm.GetManifestResourceStream(name)!;
            using var reader = new StreamReader(stream);
            var src = reader.ReadToEnd().Trim();
            // Derive type from filename
            var fileName = name.Split('.').SkipLast(1).Last();
            if (Enum.TryParse<DiagramType>(fileName, true, out var t))
                result[t] = src;
        }

        // Fill in any gaps with inline defaults
        foreach (var (type, src) in InlineSamples())
            result.TryAdd(type, src);

        return result;
    }

    private static IEnumerable<(DiagramType, string)> InlineSamples()
    {
        yield return (DiagramType.Flowchart, """
            flowchart LR
                A[Start] --> B{Decision}
                B -- Yes --> C[Do thing]
                B -- No  --> D[Skip]
                C --> E[End]
                D --> E
            """);

        yield return (DiagramType.SequenceDiagram, """
            sequenceDiagram
                Alice->>Bob: Hello Bob!
                Bob-->>Alice: Hi Alice!
                Alice->>Bob: How are you?
                Bob-->>Alice: I'm good thanks
            """);

        yield return (DiagramType.ClassDiagram, """
            classDiagram
                Animal <|-- Dog
                Animal <|-- Cat
                Animal : +String name
                Animal : +makeSound()
                Dog : +fetch()
                Cat : +purr()
            """);

        yield return (DiagramType.StateDiagram, """
            stateDiagram-v2
                [*] --> Idle
                Idle --> Running : start
                Running --> Idle : stop
                Running --> [*] : done
            """);

        yield return (DiagramType.ErDiagram, """
            erDiagram
                CUSTOMER ||--o{ ORDER : places
                ORDER ||--|{ ITEM : contains
                CUSTOMER { string name PK }
                ORDER { int id PK }
                ITEM { string product }
            """);

        yield return (DiagramType.GanttChart, """
            gantt
                title Project Plan
                dateFormat YYYY-MM-DD
                section Design
                    Mockups :a1, 2024-01-01, 7d
                section Development
                    Backend  :a2, after a1, 10d
                    Frontend :a3, after a2, 7d
            """);

        yield return (DiagramType.PieChart, """
            pie title Browser Market Share
                "Chrome"  : 65.5
                "Safari"  : 19.2
                "Firefox" : 4.1
                "Other"   : 11.2
            """);

        yield return (DiagramType.UserJourney, """
            journey
                title My Work Day
                section Morning
                    Make coffee: 5: Me
                    Check email: 3: Me
                section Afternoon
                    Meetings: 2: Me, Team
                    Coding: 5: Me
            """);

        yield return (DiagramType.GitGraph, """
            gitGraph
                commit id: "init"
                branch feature
                checkout feature
                commit id: "add-feature"
                checkout main
                merge feature
                commit id: "release"
            """);

        yield return (DiagramType.Mindmap, """
            mindmap
                root((MermaidNet))
                    Parsing
                        23 types
                    Layout
                        Sugiyama
                    Rendering
                        MAUI
                        Blazor
            """);

        yield return (DiagramType.Timeline, """
            timeline
                title History of Social Media
                2002 : LinkedIn
                2004 : Facebook
                2006 : Twitter
                2010 : Instagram
                2016 : TikTok
            """);

        yield return (DiagramType.XyChart, """
            xychart-beta
                title "Monthly Sales"
                x-axis [Jan, Feb, Mar, Apr, May]
                y-axis "Revenue ($K)" 0 --> 100
                bar [20, 45, 60, 35, 80]
                line [20, 45, 60, 35, 80]
            """);

        yield return (DiagramType.Sankey, """
            sankey-beta
                A,B,10
                A,C,20
                B,D,10
                C,D,20
            """);

        yield return (DiagramType.QuadrantChart, """
            quadrantChart
                title Feature Priority
                x-axis Low Impact --> High Impact
                y-axis Low Effort --> High Effort
                quadrant-1 Plan
                quadrant-2 Do Now
                quadrant-3 Deprioritize
                quadrant-4 Delegate
                Feature A: [0.7, 0.8]
                Feature B: [0.3, 0.2]
            """);

        yield return (DiagramType.C4Context, """
            C4Context
                Person(user, "User", "A customer")
                System(web, "Web App", "The main application")
                Rel(user, web, "Uses")
            """);
    }
}
