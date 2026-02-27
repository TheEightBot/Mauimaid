using FluentAssertions;
using MermaidNet.Core.Common;
using MermaidNet.Core.Models;
using MermaidNet.Core.Parsing;
using MermaidNet.Core.Rendering;
using MermaidNet.Core.Rendering.Renderers;
using MermaidNet.Rendering.Blazor;

namespace MermaidNet.Core.Tests.Rendering;

public sealed class RendererTests
{
    private static async Task<string> RenderToSvgAsync(string source, MermaidTheme theme = MermaidTheme.Default)
    {
        var model = MermaidParser.Parse(source);
        var renderer = RendererFactory.GetRequiredRenderer(model.Type);
        var ctx = new SvgRenderContext(800, 600);
        var opts = new RenderOptions { Theme = theme, Width = 800, Height = 600, Background = MermaidColor.White };
        await renderer.RenderAsync(model, ctx, opts);
        return ctx.ToSvgString();
    }

    [Fact]
    public void RendererFactory_AllDiagramTypes_HaveRegisteredRenderer()
    {
        var renderable = Enum.GetValues<DiagramType>()
            .Where(t => t != DiagramType.Unknown && t != DiagramType.ZenUml);
        foreach (var type in renderable)
        {
            RendererFactory.GetRenderer(type).Should()
                .NotBeNull(because: $"DiagramType.{type} should have a renderer");
        }
    }

    public static IEnumerable<object[]> RenderSamples =>
    [
        ["flowchart LR\n    A[Start] --> B{D}\n    B -- Y --> C[OK]\n    B -- N --> D[Skip]"],
        ["sequenceDiagram\n    Alice->>Bob: Hello\n    Bob-->>Alice: Hi"],
        ["classDiagram\n    Animal <|-- Dog\n    Animal : +name"],
        ["stateDiagram-v2\n    [*] --> Idle\n    Idle --> Running\n    Running --> [*]"],
        ["erDiagram\n    CUSTOMER ||--o{ ORDER : places"],
        ["journey\n    title Work\n    section AM\n        Coffee: 5: Me"],
        ["gantt\n    title Plan\n    dateFormat YYYY-MM-DD\n    section A\n        Task :2024-01-01, 3d"],
        ["pie\n    \"Chrome\" : 65\n    \"Firefox\" : 15\n    \"Other\" : 20"],
        ["quadrantChart\n    title Q\n    x-axis Low --> High\n    y-axis Low --> High\n    quadrant-1 A\n    quadrant-2 B\n    quadrant-3 C\n    quadrant-4 D\n    P: [0.5, 0.5]"],
        ["gitGraph\n    commit id: \"v1\"\n    branch feature\n    checkout feature\n    commit\n    checkout main\n    merge feature"],
        ["C4Context\n    Person(u, \"User\")\n    System(s, \"App\")\n    Rel(u, s, \"Uses\")"],
        ["mindmap\n    root((R))\n        A\n        B"],
        ["timeline\n    2020 : Alpha\n    2021 : Beta"],
        ["sankey-beta\n    A,B,10\n    A,C,20\n    B,D,10"],
        ["xychart-beta\n    x-axis [J,F,M]\n    y-axis 0 --> 100\n    bar [10, 50, 30]"],
        ["kanban\n    col[Todo]\n        t1[Task A]"],
        ["packet-beta\n    0-7: \"Src Port\"\n    8-15: \"Dst Port\""],
    ];

    [Theory]
    [MemberData(nameof(RenderSamples))]
    public async Task Render_AllTypes_ProducesNonEmptySvg(string source)
    {
        var svg = await RenderToSvgAsync(source);
        svg.Should().NotBeNullOrEmpty();
        svg.Should().StartWith("<svg");
        svg.Should().Contain("</svg>");
    }

    [Theory]
    [InlineData(MermaidTheme.Default)]
    [InlineData(MermaidTheme.Dark)]
    [InlineData(MermaidTheme.Forest)]
    [InlineData(MermaidTheme.Neutral)]
    [InlineData(MermaidTheme.Base)]
    public async Task Render_AllThemes_ProduceSvg(MermaidTheme theme)
    {
        var svg = await RenderToSvgAsync("flowchart LR\n    A --> B", theme);
        svg.Should().StartWith("<svg");
    }

    [Fact]
    public async Task Render_FlowchartLR_SvgContainsRectElement()
    {
        var svg = await RenderToSvgAsync("flowchart LR\n    A[Node] --> B[Node2]");
        svg.Should().Contain("<rect");
    }
}
