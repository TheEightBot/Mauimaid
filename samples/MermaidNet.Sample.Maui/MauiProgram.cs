using MermaidNet.Rendering.Maui;
using Microsoft.Maui.Hosting;

namespace MermaidNet.Sample.Maui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMermaidNet();

        return builder.Build();
    }
}
