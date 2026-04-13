using MermaidNet.Core.Common;

namespace MermaidNet.Sample.Maui;

public partial class ThemeDemoPage : ContentPage
{
    private const string SampleSource = """
        flowchart LR
            A[Alpha] --> B((Beta))
            B --> C{Gamma?}
            C -- Yes --> D[Delta]
            C -- No  --> E[Epsilon]
        """;

    // Custom override: magenta nodes, white text, dark background
    private static readonly ThemeVariables CustomTheme = ThemeBuilder.From(MermaidTheme.Default)
        .WithPrimaryColor("#cc00cc")
        .WithPrimaryTextColor("#ffffff")
        .WithBackground("#1a1a2e")
        .WithFontFamily("monospace")
        .WithFontSize(13f)
        .Build();

    public ThemeDemoPage()
    {
        InitializeComponent();
        DiagramView.Source = SampleSource;
        ThemePicker.SelectedIndex = 0; // Default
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

    private void OnCustomSwitchToggled(object? sender, ToggledEventArgs e)
    {
        DiagramView.ThemeOverride = e.Value ? CustomTheme : null;
        CustomHint.IsVisible = e.Value;
    }
}
