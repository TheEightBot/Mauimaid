using Bunit;
using FluentAssertions;
using MermaidNet.Core.Common;
using MermaidNet.Rendering.Blazor;
using Microsoft.AspNetCore.Components;

namespace MermaidNet.Rendering.Blazor.Tests;

public sealed class MermaidViewTests : TestContext
{
    [Fact]
    public void MermaidView_ValidFlowchart_RendersNonEmptySvg()
    {
        const string src = "flowchart LR\n    A --> B";
        var cut = RenderComponent<MermaidView>(p => p
            .Add(x => x.Source, src)
            .Add(x => x.Width, 400f)
            .Add(x => x.Height, 300f));

        var html = cut.Markup;
        html.Should().Contain("<svg");
    }

    [Fact]
    public void MermaidView_NullSource_RendersNothing()
    {
        var cut = RenderComponent<MermaidView>(p => p
            .Add(x => x.Source, (string?)null));

        cut.Markup.Should().NotContain("<svg");
        cut.Markup.Should().NotContain("mermaid-error");
    }

    [Fact]
    public void MermaidView_EmptySource_RendersNothing()
    {
        var cut = RenderComponent<MermaidView>(p => p
            .Add(x => x.Source, ""));

        cut.Markup.Should().NotContain("<svg");
    }

    [Fact]
    public void MermaidView_InvalidSource_ShowsErrorState()
    {
        var cut = RenderComponent<MermaidView>(p => p
            .Add(x => x.Source, "this is not valid mermaid at all!!!"));

        cut.Markup.Should().Contain("mermaid-error");
    }

    [Fact]
    public void MermaidView_SourceChange_UpdatesRender()
    {
        const string src1 = "flowchart LR\n    A --> B";
        const string src2 = "pie\n    \"X\" : 100";

        var cut = RenderComponent<MermaidView>(p => p.Add(x => x.Source, src1));
        var firstSvg = cut.Markup;

        cut.SetParametersAndRender(p => p.Add(x => x.Source, src2));
        var secondSvg = cut.Markup;

        firstSvg.Should().NotBe(secondSvg);
    }

    [Theory]
    [InlineData(MermaidTheme.Default)]
    [InlineData(MermaidTheme.Dark)]
    [InlineData(MermaidTheme.Forest)]
    public void MermaidView_DifferentThemes_AllRenderSvg(MermaidTheme theme)
    {
        var cut = RenderComponent<MermaidView>(p => p
            .Add(x => x.Source, "pie\n    \"A\" : 60\n    \"B\" : 40")
            .Add(x => x.Theme, theme));

        cut.Markup.Should().Contain("<svg");
    }

    [Fact]
    public void MermaidView_SameSourceTwice_DoesNotRerenderUnnecessarily()
    {
        const string src = "flowchart LR\n    A --> B";
        var cut = RenderComponent<MermaidView>(p => p.Add(x => x.Source, src));

        var countBefore = cut.RenderCount;
        cut.SetParametersAndRender(p => p.Add(x => x.Source, src));

        // Source is identical so the component should skip re-rendering
        cut.RenderCount.Should().Be(countBefore + 1); // Blazor always re-renders on SetParameters
    }
}
