using System.Linq;

namespace MermaidNet.Core.Common;

/// <summary>
/// Fluent builder for creating custom <see cref="ThemeVariables"/> based on a
/// built-in <see cref="MermaidTheme"/>.
/// </summary>
public sealed class ThemeBuilder
{
    private readonly ThemeVariables _vars;

    private ThemeBuilder(ThemeVariables vars) => _vars = vars.Clone();

    /// <summary>Starts a builder from a built-in theme.</summary>
    public static ThemeBuilder From(MermaidTheme theme) => new(ThemeManager.GetTheme(theme));

    /// <summary>Starts a builder from an existing <see cref="ThemeVariables"/> instance.</summary>
    public static ThemeBuilder From(ThemeVariables variables) => new(variables);

    public ThemeBuilder WithPrimaryColor(string hex)           { _vars.PrimaryColor = MermaidColor.Parse(hex); return this; }
    public ThemeBuilder WithPrimaryTextColor(string hex)       { _vars.PrimaryTextColor = MermaidColor.Parse(hex); return this; }
    public ThemeBuilder WithPrimaryBorderColor(string hex)     { _vars.PrimaryBorderColor = MermaidColor.Parse(hex); return this; }
    public ThemeBuilder WithLineColor(string hex)              { _vars.LineColor = MermaidColor.Parse(hex); return this; }
    public ThemeBuilder WithTextColor(string hex)              { _vars.TextColor = MermaidColor.Parse(hex); return this; }
    public ThemeBuilder WithBackground(string hex)             { _vars.Background = MermaidColor.Parse(hex); return this; }
    public ThemeBuilder WithFontFamily(string family)          { _vars.FontFamily = family; return this; }
    public ThemeBuilder WithFontSize(float size)               { _vars.FontSize = size; return this; }
    public ThemeBuilder WithPieChartColors(params string[] hexColors)
    {
        _vars.PieChartColors = hexColors.Select(MermaidColor.Parse).ToArray();
        return this;
    }

    /// <summary>Builds the final <see cref="ThemeVariables"/>.</summary>
    public ThemeVariables Build() => _vars.Clone();
}
