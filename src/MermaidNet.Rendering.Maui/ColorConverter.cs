using MermaidNet.Core.Common;
using SkiaSharp;

namespace MermaidNet.Rendering.Maui;

/// <summary>Converts between <see cref="MermaidColor"/> and <see cref="SKColor"/>.</summary>
public static class ColorConverter
{
    /// <summary>Converts a <see cref="MermaidColor"/> to a <see cref="SKColor"/>.</summary>
    public static SKColor ToSKColor(MermaidColor color)
        => new(
            (byte)(color.R * 255),
            (byte)(color.G * 255),
            (byte)(color.B * 255),
            (byte)(color.A * 255));

    /// <summary>Converts a <see cref="SKColor"/> to a <see cref="MermaidColor"/>.</summary>
    public static MermaidColor ToMermaidColor(SKColor color)
        => MermaidColor.FromBytes(color.Red, color.Green, color.Blue, color.Alpha);
}
