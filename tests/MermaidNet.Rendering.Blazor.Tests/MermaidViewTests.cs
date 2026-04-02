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

        // Rendering runs asynchronously on a background thread (Task.Run).
        // WaitForAssertion polls until the SVG appears or the timeout is reached.
        cut.WaitForAssertion(() => cut.Markup.Should().Contain("<svg"),
            timeout: TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void MermaidView_NullSource_RendersNothing()
    {
        var cut = RenderComponent<MermaidView>(p => p
            .Add(x => x.Source, (string?)null));

        // Null/empty source short-circuits before Task.Run, so this is synchronous.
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

        cut.WaitForAssertion(() => cut.Markup.Should().Contain("mermaid-error"),
            timeout: TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void MermaidView_SourceChange_UpdatesRender()
    {
        const string src1 = "flowchart LR\n    A --> B";
        const string src2 = "pie\n    \"X\" : 100";

        var cut = RenderComponent<MermaidView>(p => p.Add(x => x.Source, src1));

        // Wait for the first diagram to finish rendering.
        cut.WaitForAssertion(() => cut.Markup.Should().Contain("<svg"),
            timeout: TimeSpan.FromSeconds(5));
        var firstSvg = cut.Markup;

        cut.SetParametersAndRender(p => p.Add(x => x.Source, src2));

        // Wait for the second diagram to replace the first.
        cut.WaitForAssertion(() => cut.Markup.Should().NotBe(firstSvg),
            timeout: TimeSpan.FromSeconds(5));

        cut.Markup.Should().NotBe(firstSvg);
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

        cut.WaitForAssertion(() => cut.Markup.Should().Contain("<svg"),
            timeout: TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void MermaidView_SameSourceTwice_DoesNotRerenderUnnecessarily()
    {
        const string src = "flowchart LR\n    A --> B";
        var cut = RenderComponent<MermaidView>(p => p.Add(x => x.Source, src));

        // Wait for the initial async render to complete before capturing the render count.
        cut.WaitForAssertion(() => cut.Markup.Should().Contain("<svg"),
            timeout: TimeSpan.FromSeconds(5));

        var countBefore = cut.RenderCount;
        cut.SetParametersAndRender(p => p.Add(x => x.Source, src));

        // Source is identical so the component should skip re-rendering;
        // Blazor always performs one extra render pass on SetParameters.
        cut.RenderCount.Should().Be(countBefore + 1);
    }
}
