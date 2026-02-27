using FluentAssertions;
using MermaidNet.Core.Layout;
using MermaidNet.Core.Models;
using MermaidNet.Core.Parsing;

namespace MermaidNet.Core.Tests.Layout;

public sealed class LayoutEngineTests
{
    private static async Task<DiagramLayout> ComputeAsync(string source)
    {
        var model = MermaidParser.Parse(source);
        var engine = LayoutEngineFactory.GetRequiredEngine(model.Type);
        return await engine.ComputeLayoutAsync(model, LayoutOptions.Default);
    }

    [Theory]
    [InlineData("flowchart LR\n    A --> B")]
    [InlineData("sequenceDiagram\n    Alice->>Bob: Hi")]
    [InlineData("classDiagram\n    Animal <|-- Dog")]
    [InlineData("stateDiagram-v2\n    [*] --> Idle")]
    [InlineData("erDiagram\n    A ||--o{ B : has")]
    [InlineData("gantt\n    dateFormat YYYY-MM-DD\n    section A\n        T :2024-01-01, 3d")]
    [InlineData("pie\n    \"A\" : 60\n    \"B\" : 40")]
    [InlineData("gitGraph\n    commit id: \"init\"")]
    [InlineData("mindmap\n    root((R))\n        A\n        B")]
    [InlineData("timeline\n    2020 : A\n    2021 : B")]
    [InlineData("sankey-beta\n    A,B,10")]
    [InlineData("xychart-beta\n    x-axis [J,F]\n    y-axis 0 --> 100\n    bar [10, 20]")]
    [InlineData("kanban\n    col[Todo]\n        t1[Task]")]
    public async Task ComputeLayout_ValidModel_DoesNotThrow(string source)
    {
        var act = async () => await ComputeAsync(source);
        await act.Should().NotThrowAsync();
    }

    [Fact]
    public async Task ComputeLayout_Flowchart_HasNodePositions()
    {
        var layout = await ComputeAsync("flowchart LR\n    A[Start] --> B[End]");
        layout.Nodes.Should().ContainKey("A").And.ContainKey("B");
        layout.ContentBounds.Width.Should().BeGreaterThan(0);
        layout.ContentBounds.Height.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task ComputeLayout_Flowchart_LR_AIsLeftOfB()
    {
        var model  = MermaidParser.Parse("flowchart LR\n    A --> B");
        var engine = LayoutEngineFactory.GetRequiredEngine(model.Type);
        var opts   = new LayoutOptions { Direction = LayoutDirection.LeftRight };
        var layout = await engine.ComputeLayoutAsync(model, opts);
        var a = layout.Nodes["A"];
        var b = layout.Nodes["B"];
        a.Bounds.X.Should().BeLessThan(b.Bounds.X, because: "LR layout should place A to the left of B");
    }

    [Fact]
    public async Task ComputeLayout_PieChart_HasNonZeroBounds()
    {
        var layout = await ComputeAsync("pie\n    \"Alpha\" : 60\n    \"Beta\" : 40");
        layout.ViewportSize.Width.Should().BeGreaterThan(0);
        layout.ViewportSize.Height.Should().BeGreaterThan(0);
    }

    [Fact]
    public void LayoutEngineFactory_AllDiagramTypes_HaveRegisteredEngine()
    {
        var types = Enum.GetValues<DiagramType>().Where(t => t != DiagramType.Unknown);
        foreach (var type in types)
        {
            var engine = LayoutEngineFactory.GetEngine(type);
            engine.Should().NotBeNull(because: $"DiagramType.{type} should have a registered layout engine");
        }
    }
}
