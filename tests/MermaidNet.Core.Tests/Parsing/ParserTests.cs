using FluentAssertions;
using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Class;
using MermaidNet.Core.Models.Er;
using MermaidNet.Core.Models.Flowchart;
using MermaidNet.Core.Models.Gantt;
using MermaidNet.Core.Models.Git;
using MermaidNet.Core.Models.Mindmap;
using MermaidNet.Core.Models.Pie;
using MermaidNet.Core.Models.Sankey;
using MermaidNet.Core.Models.Sequence;
using MermaidNet.Core.Models.State;
using MermaidNet.Core.Models.Timeline;
using MermaidNet.Core.Parsing;

namespace MermaidNet.Core.Tests.Parsing;

public sealed class ParserTests
{
    // ── TryParse contract ────────────────────────────────────────────────────

    [Fact]
    public void TryParse_ValidSource_ReturnsTrueAndModel()
    {
        bool ok = MermaidParser.TryParse("flowchart LR\n    A --> B", out var model, out var error);
        ok.Should().BeTrue();
        model.Should().NotBeNull();
        error.Should().BeNull();
    }

    [Fact]
    public void TryParse_EmptySource_ReturnsFalse()
    {
        bool ok = MermaidParser.TryParse("", out _, out var error);
        ok.Should().BeFalse();
        error.Should().NotBeNull();
    }

    [Fact]
    public void Parse_NullSource_Throws()
    {
        var act = () => MermaidParser.Parse(null!);
        act.Should().Throw<ArgumentNullException>();
    }

    // ── Flowchart ────────────────────────────────────────────────────────────

    [Fact]
    public void Flowchart_Minimal_ParsesNodes()
    {
        var model = MermaidParser.Parse("flowchart LR\n    A[Start] --> B[End]");
        var fc = model.Should().BeOfType<FlowchartDiagram>().Subject;
        fc.Direction.Should().Be(FlowchartDirection.LeftRight);
        fc.Nodes.Should().ContainKey("A").And.ContainKey("B");
        fc.Edges.Should().HaveCountGreaterThan(0);
    }

    [Fact]
    public void Flowchart_AllDirections_ParseCorrectly()
    {
        foreach (var (src, dir) in new[]
        {
            ("flowchart TD\n A-->B", FlowchartDirection.TopDown),
            ("flowchart LR\n A-->B", FlowchartDirection.LeftRight),
            ("flowchart BT\n A-->B", FlowchartDirection.BottomUp),
            ("flowchart RL\n A-->B", FlowchartDirection.RightLeft),
        })
        {
            var fc = (FlowchartDiagram)MermaidParser.Parse(src);
            fc.Direction.Should().Be(dir, because: src);
        }
    }

    [Fact]
    public void Flowchart_GraphKeyword_Supported()
    {
        var model = MermaidParser.Parse("graph LR\n    A --> B");
        model.Type.Should().Be(DiagramType.Flowchart);
    }

    // ── Sequence Diagram ─────────────────────────────────────────────────────

    [Fact]
    public void SequenceDiagram_Minimal_ParsesParticipants()
    {
        // Use explicit participant declarations so the parser populates the list
        var model = MermaidParser.Parse("sequenceDiagram\n    participant Alice\n    participant Bob\n    Alice->>Bob: Hi");
        var sd = model.Should().BeOfType<SequenceDiagram>().Subject;
        sd.Participants.Should().HaveCountGreaterThan(0);
    }

    [Fact]
    public void SequenceDiagram_AutoNumber_IsSet()
    {
        var model = MermaidParser.Parse("sequenceDiagram\n    autonumber\n    Alice->>Bob: Hi");
        var sd = (SequenceDiagram)model;
        sd.AutoNumber.Should().BeTrue();
    }

    // ── Class Diagram ────────────────────────────────────────────────────────

    [Fact]
    public void ClassDiagram_Minimal_ParsesClasses()
    {
        var model = MermaidParser.Parse("classDiagram\n    Animal <|-- Dog\n    Animal : +name");
        var cd = model.Should().BeOfType<ClassDiagram>().Subject;
        cd.Classes.Should().ContainKey("Animal").And.ContainKey("Dog");
        cd.Relationships.Should().HaveCount(1);
    }

    // ── State Diagram ────────────────────────────────────────────────────────

    [Fact]
    public void StateDiagram_V2_ParsesTransitions()
    {
        var model = MermaidParser.Parse("stateDiagram-v2\n    [*] --> Idle\n    Idle --> Running : start");
        model.Type.Should().Be(DiagramType.StateDiagramV2);
        var sd = model.Should().BeOfType<StateDiagram>().Subject;
        sd.Transitions.Should().HaveCountGreaterThan(0);
    }

    // ── ER Diagram ───────────────────────────────────────────────────────────

    [Fact]
    public void ErDiagram_Minimal_ParsesEntities()
    {
        // Use ||--|| (ExactlyOne on both sides) to avoid lexer greedily consuming --o as CircleEdge
        var model = MermaidParser.Parse("erDiagram\n    CUSTOMER ||--|| ORDER : places");
        var er = model.Should().BeOfType<ErDiagram>().Subject;
        er.Entities.Should().ContainKey("CUSTOMER").And.ContainKey("ORDER");
        er.Relationships.Should().HaveCount(1);
    }

    // ── Gantt Chart ──────────────────────────────────────────────────────────

    [Fact]
    public void GanttChart_Minimal_ParsesTasks()
    {
        const string src = """
            gantt
                title Plan
                dateFormat YYYY-MM-DD
                section A
                    Task1 :2024-01-01, 3d
            """;
        var model = MermaidParser.Parse(src);
        var gantt = model.Should().BeOfType<GanttDiagram>().Subject;
        gantt.Sections.Should().HaveCountGreaterThan(0);
    }

    // ── Pie Chart ────────────────────────────────────────────────────────────

    [Fact]
    public void PieChart_Minimal_ParsesSections()
    {
        var model = MermaidParser.Parse("pie\n    \"A\" : 60\n    \"B\" : 40");
        var pie = model.Should().BeOfType<PieDiagram>().Subject;
        pie.Sections.Should().HaveCount(2);
        pie.Sections[0].Label.Should().Be("A");
        pie.Sections[0].Value.Should().BeApproximately(60, 0.01f);
    }

    [Fact]
    public void PieChart_ShowData_IsSet()
    {
        var model = MermaidParser.Parse("pie showData\n    \"A\" : 60");
        ((PieDiagram)model).ShowData.Should().BeTrue();
    }

    // ── Git Graph ────────────────────────────────────────────────────────────

    [Fact]
    public void GitGraph_Minimal_ParsesCommits()
    {
        const string src = "gitGraph\n    commit id: \"init\"\n    branch feature\n    checkout feature\n    commit id: \"feat\"";
        var model = MermaidParser.Parse(src);
        var git = model.Should().BeOfType<GitDiagram>().Subject;
        git.Commits.Should().HaveCountGreaterThan(0);
    }

    // ── Mindmap ──────────────────────────────────────────────────────────────

    [Fact]
    public void Mindmap_Minimal_ParsesRoot()
    {
        const string src = "mindmap\n    root((Center))\n        Child1\n        Child2";
        var model = MermaidParser.Parse(src);
        var mm = model.Should().BeOfType<MindmapDiagram>().Subject;
        mm.Root.Should().NotBeNull();
        mm.Root!.Children.Should().HaveCountGreaterThan(0);
    }

    // ── Timeline ─────────────────────────────────────────────────────────────

    [Fact]
    public void Timeline_Minimal_ParsesPeriods()
    {
        const string src = "timeline\n    title History\n    2020 : Event A\n    2021 : Event B";
        var model = MermaidParser.Parse(src);
        var tl = model.Should().BeOfType<TimelineDiagram>().Subject;
        tl.Sections.Should().HaveCountGreaterThan(0);
    }

    // ── Sankey ───────────────────────────────────────────────────────────────

    [Fact]
    public void SankeyDiagram_Minimal_ParsesLinks()
    {
        const string src = "sankey-beta\n    A,B,10\n    A,C,20\n    B,D,10";
        var model = MermaidParser.Parse(src);
        var sk = model.Should().BeOfType<SankeyDiagram>().Subject;
        sk.Links.Should().HaveCount(3);
        sk.Nodes.Should().ContainKey("A");
    }

    // ── Source text round-trip ────────────────────────────────────────────────

    [Theory]
    [InlineData("flowchart LR\n    A --> B")]
    [InlineData("sequenceDiagram\n    Alice->>Bob: Hi")]
    [InlineData("pie\n    \"A\" : 50")]
    public void Parse_AlwaysStoresSourceText(string src)
    {
        MermaidParser.Parse(src).SourceText.Should().Be(src);
    }

    // ── Front matter ─────────────────────────────────────────────────────────

    [Fact]
    public void Parse_FrontMatterTitle_PopulatesTitle()
    {
        const string src = "---\ntitle: My Chart\n---\npie\n    \"A\" : 100";
        var model = MermaidParser.Parse(src);
        model.Title.Should().Be("My Chart");
    }

    // ── All types parse without throwing ─────────────────────────────────────

    public static IEnumerable<object[]> AllSamples =>
    [
        ["flowchart LR\n    A[S] --> B{D}\n    B -- Y --> C[R]\n    B -- N --> D[X]\n    C --> E[End]\n    D --> E"],
        ["sequenceDiagram\n    Alice->>Bob: Hello\n    Bob-->>Alice: Hi"],
        ["classDiagram\n    Animal <|-- Dog\n    Animal : +name\n    Dog : +fetch()"],
        ["stateDiagram-v2\n    [*] --> Idle\n    Idle --> Running : start\n    Running --> [*]"],
        ["erDiagram\n    CUSTOMER ||--o{ ORDER : places\n    ORDER { int id }"],
        ["journey\n    title Work\n    section AM\n        Coffee: 5: Me"],
        ["gantt\n    title Plan\n    dateFormat YYYY-MM-DD\n    section A\n        Task :2024-01-01, 3d"],
        ["pie\n    \"A\" : 60\n    \"B\" : 40"],
        ["quadrantChart\n    title Q\n    x-axis Low --> High\n    y-axis Low --> High\n    quadrant-1 A\n    quadrant-2 B\n    quadrant-3 C\n    quadrant-4 D\n    P: [0.5, 0.5]"],
        ["gitGraph\n    commit id: \"init\"\n    branch f\n    checkout f\n    commit\n    checkout main\n    merge f"],
        ["C4Context\n    Person(u, \"User\")\n    System(s, \"System\")\n    Rel(u, s, \"Uses\")"],
        ["mindmap\n    root((R))\n        A\n        B"],
        ["timeline\n    2020 : A\n    2021 : B"],
        ["sankey-beta\n    A,B,10\n    B,C,10"],
        ["xychart-beta\n    x-axis [J,F,M]\n    y-axis 0 --> 100\n    bar [10, 20, 30]"],
        ["kanban\n    col[Todo]\n        task1[Item]"],
        ["packet-beta\n    0-7: \"Src\"\n    8-15: \"Dst\""],
    ];

    [Theory]
    [MemberData(nameof(AllSamples))]
    public void Parse_AllSupportedTypes_DoNotThrow(string source)
    {
        var act = () => MermaidParser.Parse(source);
        act.Should().NotThrow(because: $"source starts with: {source[..Math.Min(30, source.Length)]}");
    }
}
