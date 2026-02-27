using System.Text.Json;
using MermaidNet.Core.Models;

namespace MermaidNet.Core.Parsing;

/// <summary>
/// Parses <c>%%{init: { ... }}%%</c> configuration directives into a <see cref="DiagramConfig"/>.
/// </summary>
public static class DirectiveParser
{
    /// <summary>
    /// Attempts to parse a directive token value into a <see cref="DiagramConfig"/>.
    /// </summary>
    /// <param name="directive">Raw directive string including <c>%%{</c> and <c>}%%</c>.</param>
    /// <param name="config">Populated config when parsing succeeds.</param>
    /// <returns><see langword="true"/> when the directive was a recognized init directive.</returns>
    public static bool TryParse(string directive, out DiagramConfig? config)
    {
        config = null;

        // Strip %% wrappers: %%{ ... }%%
        int start = directive.IndexOf('{');
        int end   = directive.LastIndexOf('}');
        if (start < 0 || end < 0 || end <= start) return false;

        string json = directive[(start)..(end + 1)];

        try
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            config = new DiagramConfig();

            // Top-level "theme"
            if (root.TryGetProperty("theme", out var themeProp))
                config.Theme = themeProp.GetString();

            // Top-level "look"
            if (root.TryGetProperty("look", out var lookProp))
                config.Look = lookProp.GetString();

            // "themeVariables" object
            if (root.TryGetProperty("themeVariables", out var tvProp) &&
                tvProp.ValueKind == JsonValueKind.Object)
            {
                foreach (var prop in tvProp.EnumerateObject())
                    config.ThemeVariables[prop.Name] = prop.Value.ToString();
            }

            // Diagram-specific sections (e.g. "flowchart", "sequence", etc.)
            foreach (var section in root.EnumerateObject())
            {
                if (section.Value.ValueKind != JsonValueKind.Object) continue;
                foreach (var prop in section.Value.EnumerateObject())
                    config.DiagramOptions[$"{section.Name}.{prop.Name}"] = prop.Value.ToString();
            }

            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }
}
