namespace MermaidNet.Core.Common;

/// <summary>
/// Platform-agnostic equivalents of Mermaid's CSS theme variables.
/// These are resolved from a <see cref="MermaidTheme"/> and can be
/// overridden via the <see cref="ThemeBuilder"/> fluent API.
/// </summary>
public sealed class ThemeVariables
{
    // --- Primary palette ---
    public MermaidColor PrimaryColor           { get; set; } = MermaidColor.Parse("#fff4dd");
    public MermaidColor PrimaryTextColor       { get; set; } = MermaidColor.Parse("#333");
    public MermaidColor PrimaryBorderColor     { get; set; } = MermaidColor.Parse("#ccaa33");
    public MermaidColor SecondaryColor         { get; set; } = MermaidColor.Parse("#f4f4f4");
    public MermaidColor TertiaryColor          { get; set; } = MermaidColor.Parse("#fff0f0");

    // --- Structural ---
    public MermaidColor LineColor              { get; set; } = MermaidColor.Parse("#333333");
    public MermaidColor TextColor              { get; set; } = MermaidColor.Parse("#333");
    public MermaidColor MainBkg                { get; set; } = MermaidColor.Parse("#fff4dd");
    public MermaidColor NodeBorder             { get; set; } = MermaidColor.Parse("#ccaa33");
    public MermaidColor Background             { get; set; } = MermaidColor.White;

    // --- Cluster / subgraph ---
    public MermaidColor ClusterBkg             { get; set; } = MermaidColor.Parse("#ffffde");
    public MermaidColor ClusterBorder          { get; set; } = MermaidColor.Parse("#aaaa33");

    // --- Title / labels ---
    public MermaidColor TitleColor             { get; set; } = MermaidColor.Parse("#333");
    public MermaidColor EdgeLabelBackground    { get; set; } = MermaidColor.Parse("#e8e8e8");

    // --- Sequence diagram ---
    public MermaidColor ActorBkg               { get; set; } = MermaidColor.Parse("#eaeaea");
    public MermaidColor ActorBorder            { get; set; } = MermaidColor.Parse("#666");
    public MermaidColor ActorTextColor         { get; set; } = MermaidColor.Black;
    public MermaidColor ActorLineColor         { get; set; } = MermaidColor.Parse("#999");
    public MermaidColor SignalColor            { get; set; } = MermaidColor.Parse("#333");
    public MermaidColor SignalTextColor        { get; set; } = MermaidColor.Parse("#333");
    public MermaidColor LabelBoxBkgColor       { get; set; } = MermaidColor.Parse("#eaeaea");
    public MermaidColor LabelBoxBorderColor    { get; set; } = MermaidColor.Parse("#666");
    public MermaidColor LabelTextColor         { get; set; } = MermaidColor.Black;
    public MermaidColor ActivationBorderColor  { get; set; } = MermaidColor.Parse("#666");
    public MermaidColor ActivationBkgColor     { get; set; } = MermaidColor.Parse("#f4f4f4");
    public MermaidColor SequenceNumberColor    { get; set; } = MermaidColor.White;
    public MermaidColor LoopTextColor          { get; set; } = MermaidColor.Parse("#333");

    // --- Note / annotations ---
    public MermaidColor NoteBkgColor           { get; set; } = MermaidColor.Parse("#fffdb5");
    public MermaidColor NoteBorderColor        { get; set; } = MermaidColor.Parse("#aaaa33");
    public MermaidColor NoteTextColor          { get; set; } = MermaidColor.Black;

    // --- Git graph ---
    public MermaidColor[] GitBranchColors      { get; set; } = new[]
    {
        MermaidColor.Parse("#e63946"),
        MermaidColor.Parse("#2a9d8f"),
        MermaidColor.Parse("#e9c46a"),
        MermaidColor.Parse("#264653"),
        MermaidColor.Parse("#f4a261"),
        MermaidColor.Parse("#457b9d"),
        MermaidColor.Parse("#a8dadc"),
        MermaidColor.Parse("#8ecae6"),
    };
    public MermaidColor GitTagLabelColor       { get; set; } = MermaidColor.White;
    public MermaidColor GitTagBkgColor         { get; set; } = MermaidColor.Parse("#e63946");

    // --- Pie / chart colors ---
    public MermaidColor[] PieChartColors { get; set; } =
    [
        MermaidColor.Parse("#ffd700"), MermaidColor.Parse("#ff8c00"),
        MermaidColor.Parse("#ff6347"), MermaidColor.Parse("#4682b4"),
        MermaidColor.Parse("#32cd32"), MermaidColor.Parse("#ba55d3"),
        MermaidColor.Parse("#20b2aa"), MermaidColor.Parse("#dc143c"),
    ];

    // --- Typography ---
    public string FontFamily                   { get; set; } = "\"trebuchet ms\", verdana, arial, sans-serif";
    public float  FontSize                     { get; set; } = 14f;
    public string LabelFontFamily             { get; set; } = "\"trebuchet ms\", verdana, arial, sans-serif";
    public float  LabelFontSize               { get; set; } = 14f;

    // --- Stroke widths ---
    public float  LineWidth                    { get; set; } = 1.5f;
    public float  NodeBorderWidth             { get; set; } = 1.5f;

    /// <summary>Creates a deep copy of this theme.</summary>
    public ThemeVariables Clone()
    {
        var clone = (ThemeVariables)MemberwiseClone();
        clone.GitBranchColors = (MermaidColor[])GitBranchColors.Clone();
        clone.PieChartColors  = (MermaidColor[])PieChartColors.Clone();
        return clone;
    }
}
