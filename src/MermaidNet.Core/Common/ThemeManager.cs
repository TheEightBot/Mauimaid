namespace MermaidNet.Core.Common;

/// <summary>
/// Returns pre-built <see cref="ThemeVariables"/> for each <see cref="MermaidTheme"/>.
/// </summary>
public static class ThemeManager
{
    /// <summary>Returns the <see cref="ThemeVariables"/> for the specified theme.</summary>
    public static ThemeVariables GetTheme(MermaidTheme theme) => theme switch
    {
        MermaidTheme.Dark    => BuildDark(),
        MermaidTheme.Forest  => BuildForest(),
        MermaidTheme.Neutral => BuildNeutral(),
        MermaidTheme.Base    => BuildBase(),
        _                    => BuildDefault(),
    };

    private static ThemeVariables BuildDefault() => new()
    {
        PrimaryColor        = MermaidColor.Parse("#fff4dd"),
        PrimaryTextColor    = MermaidColor.Parse("#333"),
        PrimaryBorderColor  = MermaidColor.Parse("#ccaa33"),
        SecondaryColor      = MermaidColor.Parse("#f4f4f4"),
        LineColor           = MermaidColor.Parse("#333333"),
        TextColor           = MermaidColor.Parse("#333"),
        Background          = MermaidColor.White,
        MainBkg             = MermaidColor.Parse("#fff4dd"),
        NodeBorder          = MermaidColor.Parse("#ccaa33"),
        ClusterBkg          = MermaidColor.Parse("#ffffde"),
        ClusterBorder       = MermaidColor.Parse("#aaaa33"),
        TitleColor          = MermaidColor.Parse("#333"),
        NoteBkgColor        = MermaidColor.Parse("#fffdb5"),
        NoteBorderColor     = MermaidColor.Parse("#aaaa33"),
    };

    private static ThemeVariables BuildDark() => new()
    {
        PrimaryColor        = MermaidColor.Parse("#1f2020"),
        PrimaryTextColor    = MermaidColor.Parse("#cdd3de"),
        PrimaryBorderColor  = MermaidColor.Parse("#81b1db"),
        SecondaryColor      = MermaidColor.Parse("#323232"),
        LineColor           = MermaidColor.Parse("#81b1db"),
        TextColor           = MermaidColor.Parse("#cdd3de"),
        Background          = MermaidColor.Parse("#1e1e1e"),
        MainBkg             = MermaidColor.Parse("#1f2020"),
        NodeBorder          = MermaidColor.Parse("#81b1db"),
        ClusterBkg          = MermaidColor.Parse("#2b2b2b"),
        ClusterBorder       = MermaidColor.Parse("#555"),
        TitleColor          = MermaidColor.Parse("#cdd3de"),
        NoteBkgColor        = MermaidColor.Parse("#fff5ad"),
        NoteBorderColor     = MermaidColor.Parse("#aaaa33"),
        ActorBkg            = MermaidColor.Parse("#1f2020"),
        ActorBorder         = MermaidColor.Parse("#81b1db"),
        ActorTextColor      = MermaidColor.Parse("#cdd3de"),
        ActorLineColor      = MermaidColor.Parse("#81b1db"),
        SignalColor         = MermaidColor.Parse("#cdd3de"),
        SignalTextColor     = MermaidColor.Parse("#cdd3de"),
        PieChartColors      = new[]
        {
            MermaidColor.Parse("#4fc3f7"), MermaidColor.Parse("#81d4fa"),
            MermaidColor.Parse("#b3e5fc"), MermaidColor.Parse("#29b6f6"),
            MermaidColor.Parse("#0288d1"), MermaidColor.Parse("#0277bd"),
            MermaidColor.Parse("#01579b"), MermaidColor.Parse("#80deea"),
        },
    };

    private static ThemeVariables BuildForest() => new()
    {
        PrimaryColor        = MermaidColor.Parse("#cde498"),
        PrimaryTextColor    = MermaidColor.Parse("#000"),
        PrimaryBorderColor  = MermaidColor.Parse("#13540c"),
        SecondaryColor      = MermaidColor.Parse("#cdffb2"),
        LineColor           = MermaidColor.Parse("#6eaa49"),
        TextColor           = MermaidColor.Parse("#000"),
        Background          = MermaidColor.White,
        MainBkg             = MermaidColor.Parse("#cde498"),
        NodeBorder          = MermaidColor.Parse("#13540c"),
        ClusterBkg          = MermaidColor.Parse("#e8f5e1"),
        ClusterBorder       = MermaidColor.Parse("#6eaa49"),
        TitleColor          = MermaidColor.Parse("#000"),
        NoteBkgColor        = MermaidColor.Parse("#fffdb5"),
        NoteBorderColor     = MermaidColor.Parse("#aaaa33"),
        PieChartColors      = new[]
        {
            MermaidColor.Parse("#1b5e20"), MermaidColor.Parse("#2e7d32"),
            MermaidColor.Parse("#388e3c"), MermaidColor.Parse("#43a047"),
            MermaidColor.Parse("#4caf50"), MermaidColor.Parse("#66bb6a"),
            MermaidColor.Parse("#81c784"), MermaidColor.Parse("#a5d6a7"),
        },
    };

    private static ThemeVariables BuildNeutral() => new()
    {
        PrimaryColor        = MermaidColor.Parse("#eee"),
        PrimaryTextColor    = MermaidColor.Parse("#333"),
        PrimaryBorderColor  = MermaidColor.Parse("#999"),
        SecondaryColor      = MermaidColor.Parse("#f7f7f7"),
        LineColor           = MermaidColor.Parse("#666"),
        TextColor           = MermaidColor.Parse("#333"),
        Background          = MermaidColor.White,
        MainBkg             = MermaidColor.Parse("#eee"),
        NodeBorder          = MermaidColor.Parse("#999"),
        ClusterBkg          = MermaidColor.Parse("#f9f9f9"),
        ClusterBorder       = MermaidColor.Parse("#bbb"),
        TitleColor          = MermaidColor.Parse("#333"),
        NoteBkgColor        = MermaidColor.Parse("#fffdb5"),
        NoteBorderColor     = MermaidColor.Parse("#aaaa33"),
    };

    private static ThemeVariables BuildBase() => new()
    {
        PrimaryColor        = MermaidColor.Parse("#fff4dd"),
        PrimaryTextColor    = MermaidColor.Parse("#333"),
        PrimaryBorderColor  = MermaidColor.Parse("#ccaa33"),
        SecondaryColor      = MermaidColor.Parse("#f4f4f4"),
        LineColor           = MermaidColor.Parse("#333333"),
        TextColor           = MermaidColor.Parse("#333"),
        Background          = MermaidColor.White,
        MainBkg             = MermaidColor.Parse("#fff4dd"),
        NodeBorder          = MermaidColor.Parse("#ccaa33"),
        ClusterBkg          = MermaidColor.Parse("#ffffde"),
        ClusterBorder       = MermaidColor.Parse("#aaaa33"),
        TitleColor          = MermaidColor.Parse("#333"),
        NoteBkgColor        = MermaidColor.Parse("#fffdb5"),
        NoteBorderColor     = MermaidColor.Parse("#aaaa33"),
    };
}
