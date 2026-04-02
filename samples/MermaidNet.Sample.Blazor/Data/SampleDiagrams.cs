using MermaidNet.Core.Models;

namespace MermaidNet.Sample.Blazor.Data;

/// <summary>
/// Provides canonical sample Mermaid diagram source strings for all supported diagram types.
/// </summary>
public static class SampleDiagrams
{
    private static readonly Dictionary<DiagramType, (string Label, string Source)> _samples = BuildSamples();

    /// <summary>Returns the sample source for the given diagram type, or <see langword="null"/> if unavailable.</summary>
    public static string? Get(DiagramType type) =>
        _samples.TryGetValue(type, out var entry) ? entry.Source : null;

    /// <summary>All available samples ordered by label.</summary>
    public static (DiagramType Type, string Label, string Source)[] All =>
        _samples
            .Select(kv => (kv.Key, kv.Value.Label, kv.Value.Source))
            .OrderBy(t => t.Label)
            .ToArray();

    private static Dictionary<DiagramType, (string, string)> BuildSamples()
    {
        var dict = new Dictionary<DiagramType, (string, string)>();
        foreach (var (type, label, source) in InlineSamples())
            dict[type] = (label, source);
        return dict;
    }

    private static IEnumerable<(DiagramType, string, string)> InlineSamples()
    {
        yield return (DiagramType.Flowchart, "Flowchart", """
            flowchart LR
                A[Start] --> B{Decision}
                B -- Yes --> C[Do thing]
                B -- No  --> D[Skip]
                C --> E[End]
                D --> E
            """);

        yield return (DiagramType.SequenceDiagram, "Sequence Diagram", """
            sequenceDiagram
                Alice->>Bob: Hello Bob!
                Bob-->>Alice: Hi Alice!
                Alice->>Bob: How are you?
                Bob-->>Alice: I'm good thanks
            """);

        yield return (DiagramType.ClassDiagram, "Class Diagram", """
            classDiagram
                Animal <|-- Dog
                Animal <|-- Cat
                Animal : +String name
                Animal : +makeSound()
                Dog : +fetch()
                Cat : +purr()
            """);

        yield return (DiagramType.StateDiagram, "State Diagram", """
            stateDiagram-v2
                [*] --> Idle
                Idle --> Running : start
                Running --> Idle : stop
                Running --> [*] : done
            """);

        yield return (DiagramType.ErDiagram, "ER Diagram", """
            erDiagram
                CUSTOMER ||--o{ ORDER : places
                ORDER ||--|{ ITEM : contains
                CUSTOMER { string name PK }
                ORDER { int id PK }
                ITEM { string product }
            """);

        yield return (DiagramType.GanttChart, "Gantt Chart", """
            gantt
                title Project Plan
                dateFormat YYYY-MM-DD
                section Design
                    Mockups :a1, 2024-01-01, 7d
                section Development
                    Backend  :a2, after a1, 10d
                    Frontend :a3, after a2, 7d
            """);

        yield return (DiagramType.PieChart, "Pie Chart", """
            pie title Browser Market Share
                "Chrome"  : 65.5
                "Safari"  : 19.2
                "Firefox" : 4.1
                "Other"   : 11.2
            """);

        yield return (DiagramType.UserJourney, "User Journey", """
            journey
                title My Work Day
                section Morning
                    Make coffee: 5: Me
                    Check email: 3: Me
                section Afternoon
                    Meetings: 2: Me, Team
                    Coding: 5: Me
            """);

        yield return (DiagramType.GitGraph, "Git Graph", """
            gitGraph
                commit id: "init"
                branch feature
                checkout feature
                commit id: "add-feature"
                checkout main
                merge feature
                commit id: "release"
            """);

        yield return (DiagramType.Mindmap, "Mindmap", """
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

        yield return (DiagramType.Timeline, "Timeline", """
            timeline
                title History of Social Media
                2002 : LinkedIn
                2004 : Facebook
                2006 : Twitter
                2010 : Instagram
                2016 : TikTok
            """);

        yield return (DiagramType.XyChart, "XY Chart", """
            xychart-beta
                title "Monthly Sales"
                x-axis [Jan, Feb, Mar, Apr, May]
                y-axis "Revenue ($K)" 0 --> 100
                bar [20, 45, 60, 35, 80]
                line [20, 45, 60, 35, 80]
            """);

        yield return (DiagramType.Sankey, "Sankey Diagram", """
            sankey-beta
                A,B,10
                A,C,20
                B,D,10
                C,D,20
            """);

        yield return (DiagramType.QuadrantChart, "Quadrant Chart", """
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

        yield return (DiagramType.C4Context, "C4 Context", """
            C4Context
                Person(user, "User", "A customer")
                System(web, "Web App", "The main application")
                Rel(user, web, "Uses")
            """);

        yield return (DiagramType.RequirementDiagram, "Requirement Diagram", """
            requirementDiagram
                requirement req1 {
                    id: 1
                    text: The system shall respond in under 200ms
                    risk: medium
                    verifyMethod: test
                }
                element webapp {
                    type: software
                }
                webapp - satisfies -> req1
            """);

        yield return (DiagramType.Kanban, "Kanban", """
            kanban
                column1[To Do]
                    task1[Design mockups]
                    task2[Write specs]
                column2[In Progress]
                    task3[Implement parser]
                column3[Done]
                    task4[Project setup]
            """);

        yield return (DiagramType.BlockDiagram, "Block Diagram", """
            block-beta
                A["Client"] --> B["API Gateway"]
                B --> C["Service A"]
                B --> D["Service B"]
            """);

        yield return (DiagramType.PacketDiagram, "Packet Diagram", """
            packet-beta
                0-7: "Source Port"
                8-15: "Dest Port"
                16-31: "Sequence Number"
            """);
    }
}
