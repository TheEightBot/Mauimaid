using SkiaSharp.Views.Maui.Controls.Hosting;

namespace MermaidNet.Rendering.Maui;

/// <summary>
/// Extension methods for registering MermaidNet rendering services with a <see cref="MauiAppBuilder"/>.
/// </summary>
public static class MauiExtensions
{
    /// <summary>
    /// Registers MermaidNet MAUI rendering services.
    /// Call this in your <c>MauiProgram.CreateMauiApp()</c> builder chain.
    /// </summary>
    /// <example>
    /// <code>
    /// var builder = MauiApp.CreateBuilder();
    /// builder.UseMauiApp&lt;App&gt;()
    ///        .UseMermaidNet();
    /// </code>
    /// </example>
    public static MauiAppBuilder UseMermaidNet(this MauiAppBuilder builder)
    {
        // Register SkiaSharp MAUI handler
        builder.UseSkiaSharp();
        return builder;
    }
}
