using MermaidNet.Core.Common;

namespace MermaidNet.Sample.Maui;

[QueryProperty(nameof(Source), "source")]
[QueryProperty(nameof(DiagramTitle), "title")]
public partial class DiagramDetailPage : ContentPage
{
    private string? _source;
    private string? _diagramTitle;

    public string? Source
    {
        get => _source;
        set { _source = Uri.UnescapeDataString(value ?? ""); DiagramView.Source = _source; }
    }

    public string? DiagramTitle
    {
        get => _diagramTitle;
        set { _diagramTitle = Uri.UnescapeDataString(value ?? ""); Title = _diagramTitle; }
    }

    public DiagramDetailPage()
    {
        InitializeComponent();
        ThemePicker.SelectedIndex = 0;
    }

    private void OnThemePickerChanged(object? sender, EventArgs e)
    {
        DiagramView.MermaidTheme = ThemePicker.SelectedIndex switch
        {
            1 => MermaidTheme.Dark,
            2 => MermaidTheme.Forest,
            3 => MermaidTheme.Neutral,
            4 => MermaidTheme.Base,
            _ => MermaidTheme.Default,
        };
    }

    private void OnCenterView(object? sender, EventArgs e)  => DiagramView.CenterView();
    private void OnResetView(object? sender, EventArgs e)   => DiagramView.ResetView();
}
