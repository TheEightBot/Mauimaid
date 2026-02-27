namespace MermaidNet.Sample.Maui;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(DiagramDetailPage), typeof(DiagramDetailPage));
    }
}
