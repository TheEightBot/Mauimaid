namespace MermaidNet.Sample.Maui;

public partial class LiveEditorPage : ContentPage
{
    private CancellationTokenSource? _debounce;

    public LiveEditorPage()
    {
        InitializeComponent();
        // Load default sample
        SourceEditor.Text = """
            flowchart LR
                A[Start] --> B{Decision}
                B -- Yes --> C[Result]
                B -- No  --> D[Skip]
                C --> E[End]
                D --> E
            """;
    }

    private async void OnSourceChanged(object sender, TextChangedEventArgs e)
    {
        _debounce?.Cancel();
        _debounce = new CancellationTokenSource();
        try
        {
            await Task.Delay(300, _debounce.Token);
            Preview.Source = e.NewTextValue;
            ErrorLabel.IsVisible = Preview.ParseError is not null;
            ErrorLabel.Text = Preview.ParseError;
        }
        catch (OperationCanceledException) { /* debounced */ }
    }
}
