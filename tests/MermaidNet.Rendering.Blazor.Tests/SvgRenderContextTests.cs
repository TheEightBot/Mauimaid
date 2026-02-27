using FluentAssertions;
using MermaidNet.Core.Common;
using MermaidNet.Core.Rendering;
using MermaidNet.Rendering.Blazor;

namespace MermaidNet.Rendering.Blazor.Tests;

public sealed class SvgRenderContextTests
{
    private static SvgRenderContext Create(float w = 400, float h = 300) => new(w, h);

    [Fact]
    public void ToSvgString_EmptyContext_ProducesValidSvgRoot()
    {
        var ctx = Create();
        var svg = ctx.ToSvgString();
        svg.Should().StartWith("<svg");
        svg.Should().Contain("xmlns=\"http://www.w3.org/2000/svg\"");
        svg.Should().Contain("</svg>");
    }

    [Fact]
    public void Width_Height_ExposedCorrectly()
    {
        var ctx = Create(800, 600);
        ctx.Width.Should().Be(800);
        ctx.Height.Should().Be(600);
    }

    [Fact]
    public void DrawRect_ProducesRectElement()
    {
        var ctx = Create();
        ctx.DrawRect(new MermaidRect(10, 20, 100, 50),
            new FillStyle { Color = MermaidColor.White },
            new StrokeStyle { Color = MermaidColor.Black, Width = 1 });
        var svg = ctx.ToSvgString();
        svg.Should().Contain("<rect");
    }

    [Fact]
    public void DrawLine_ProducesLineElement()
    {
        var ctx = Create();
        ctx.DrawLine(new MermaidPoint(0, 0), new MermaidPoint(100, 100),
            new StrokeStyle { Color = MermaidColor.Black, Width = 1 });
        ctx.ToSvgString().Should().Contain("<line");
    }

    [Fact]
    public void DrawText_ProducesTextElement()
    {
        var ctx = Create();
        ctx.DrawText("Hello", new MermaidPoint(50, 50),
            new TextStyle { Color = MermaidColor.Black, FontSize = 14 });
        ctx.ToSvgString().Should().Contain("<text").And.Contain("Hello");
    }

    [Fact]
    public void DrawText_SpecialHtmlChars_AreEscaped()
    {
        var ctx = Create();
        ctx.DrawText("<A & B>", new MermaidPoint(50, 50),
            new TextStyle { Color = MermaidColor.Black, FontSize = 14 });
        var svg = ctx.ToSvgString();
        svg.Should().NotContain("<A & B>");
        (svg.Contains("&lt;") || svg.Contains("&amp;") || svg.Contains("&gt;"))
            .Should().BeTrue(because: "special HTML characters should be escaped");
    }

    [Fact]
    public void DrawEllipse_ProducesEllipseElement()
    {
        var ctx = Create();
        ctx.DrawEllipse(new MermaidPoint(50, 50), 40, 30,
            new FillStyle { Color = MermaidColor.White },
            new StrokeStyle { Color = MermaidColor.Black, Width = 1 });
        ctx.ToSvgString().Should().Contain("<ellipse");
    }

    [Fact]
    public void Clear_SetsBackgroundStyle()
    {
        var ctx = Create();
        ctx.Clear(MermaidColor.White);
        // Clear applies a CSS background to the SVG root element, not a <rect>
        ctx.ToSvgString().Should().Contain("background:");
    }

    [Fact]
    public void TransformSaveRestore_NestedGroupsCloseCorrectly()
    {
        var ctx = Create();
        ctx.Save();
        ctx.Translate(10, 20);
        ctx.Restore();
        var svg = ctx.ToSvgString();
        // All <g> tags must be closed
        var openCount  = svg.Split("<g").Length - 1;
        var closeCount = svg.Split("</g>").Length - 1;
        openCount.Should().Be(closeCount, because: "every <g> must have a matching </g>");
    }
}
