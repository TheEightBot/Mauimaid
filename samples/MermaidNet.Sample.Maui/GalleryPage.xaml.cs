using MermaidNet.Core.Models;

namespace MermaidNet.Sample.Maui;

public partial class GalleryPage : ContentPage
{
    public GalleryPage()
    {
        InitializeComponent();
        DiagramCollection.ItemsSource = SampleDiagramProvider.All
            .Select(t => new { t.Type, Label = t.Label.Replace("Diagram","").Replace("Chart","").Trim(), TypeName = t.Type.ToString() })
            .ToList();
    }

    private async void OnDiagramSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not { } item) return;
        var type = (DiagramType)item.GetType().GetProperty("Type")!.GetValue(item)!;
        var src  = SampleDiagramProvider.Get(type) ?? "";
        await Shell.Current.GoToAsync($"{nameof(DiagramDetailPage)}?source={Uri.EscapeDataString(src)}&title={Uri.EscapeDataString(type.ToString())}");
    }
}
