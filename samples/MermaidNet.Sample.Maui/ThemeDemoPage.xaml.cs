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

    public ThemeDemoPage()
    {
        InitializeComponent();
        DefaultView.Source = DarkView.Source = ForestView.Source =
            NeutralView.Source = BaseView.Source = SampleSource;
    }
}
