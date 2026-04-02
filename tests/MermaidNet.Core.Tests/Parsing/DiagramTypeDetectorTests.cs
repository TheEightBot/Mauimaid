using FluentAssertions;
using MermaidNet.Core.Models;
using MermaidNet.Core.Parsing;

namespace MermaidNet.Core.Tests.Parsing;

public sealed class DiagramTypeDetectorTests
{
    [Theory]
    [InlineData("flowchart LR\n    A --> B", DiagramType.Flowchart)]
    [InlineData("graph TD\n    A --> B", DiagramType.Flowchart)]
    [InlineData("sequenceDiagram\n    Alice->>Bob: Hi", DiagramType.SequenceDiagram)]
    [InlineData("classDiagram\n    Animal <|-- Dog", DiagramType.ClassDiagram)]
    [InlineData("stateDiagram\n    [*] --> A", DiagramType.StateDiagram)]
    [InlineData("stateDiagram-v2\n    [*] --> A", DiagramType.StateDiagramV2)]
    [InlineData("erDiagram\n    A ||--o{ B : has", DiagramType.ErDiagram)]
    [InlineData("journey\n    title My Day", DiagramType.UserJourney)]
    [InlineData("gantt\n    title Plan", DiagramType.GanttChart)]
    [InlineData("pie\n    \"A\" : 50", DiagramType.PieChart)]
    [InlineData("quadrantChart\n    title T", DiagramType.QuadrantChart)]
    [InlineData("requirementDiagram\n    requirement r1 { id: 1 }", DiagramType.RequirementDiagram)]
    [InlineData("gitGraph\n    commit", DiagramType.GitGraph)]
    [InlineData("C4Context\n    Person(u, \"U\")", DiagramType.C4Context)]
    [InlineData("C4Container\n    Person(u, \"U\")", DiagramType.C4Container)]
    [InlineData("C4Component\n    Person(u, \"U\")", DiagramType.C4Component)]
    [InlineData("C4Dynamic\n    Person(u, \"U\")", DiagramType.C4Dynamic)]
    [InlineData("C4Deployment\n    Person(u, \"U\")", DiagramType.C4Deployment)]
    [InlineData("mindmap\n    root((R))", DiagramType.Mindmap)]
    [InlineData("timeline\n    2024 : Event", DiagramType.Timeline)]
    [InlineData("zenuml\n    A.b()", DiagramType.ZenUml)]
    [InlineData("sankey-beta\n    A,B,10", DiagramType.Sankey)]
    [InlineData("xychart-beta\n    x-axis [A]", DiagramType.XyChart)]
    [InlineData("block-beta\n    A --> B", DiagramType.BlockDiagram)]
    [InlineData("packet-beta\n    0-7: \"Src\"", DiagramType.PacketDiagram)]
    [InlineData("kanban\n    col[Todo]", DiagramType.Kanban)]
    [InlineData("architecture-beta\n    service s(server)[S]", DiagramType.ArchitectureDiagram)]
    [InlineData("radar-beta\n    axes A", DiagramType.RadarChart)]
    [InlineData("treemap-beta\n    Root", DiagramType.Treemap)]
    public void DetectType_RecognisedKeyword_ReturnsCorrectType(string source, DiagramType expected)
    {
        MermaidParser.DetectType(source).Should().Be(expected);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("not a diagram")]
    public void DetectType_UnknownSource_ReturnsUnknown(string source)
    {
        MermaidParser.DetectType(source).Should().Be(DiagramType.Unknown);
    }

    [Fact]
    public void DetectType_LeadingWhitespaceIgnored()
    {
        MermaidParser.DetectType("\n\n  flowchart LR\n  A-->B").Should().Be(DiagramType.Flowchart);
    }
}
