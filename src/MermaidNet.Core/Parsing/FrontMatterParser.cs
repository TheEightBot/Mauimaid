using MermaidNet.Core.Models;

namespace MermaidNet.Core.Parsing;

/// <summary>
/// Extracts and parses the YAML front-matter block (<c>---</c> fences) from a
/// Mermaid source string, returning a <see cref="FrontMatter"/> instance.
/// </summary>
public static class FrontMatterParser
{
    /// <summary>
    /// Attempts to extract the front-matter from <paramref name="source"/>.
    /// </summary>
    /// <param name="source">Full Mermaid source.</param>
    /// <param name="frontMatter">Populated <see cref="FrontMatter"/> when found; <see langword="null"/> otherwise.</param>
    /// <param name="remainingSource">Source text after stripping the front-matter block.</param>
    /// <returns><see langword="true"/> when a front-matter block was found and parsed.</returns>
    public static bool TryParse(string source, out FrontMatter? frontMatter, out string remainingSource)
    {
        ArgumentNullException.ThrowIfNull(source);

        frontMatter    = null;
        remainingSource = source;

        // Front matter must start on line 1 with ---
        if (!source.TrimStart(' ', '\t').StartsWith("---", StringComparison.Ordinal))
            return false;

        int openFence  = source.IndexOf("---", StringComparison.Ordinal);
        int afterOpen  = openFence + 3;
        int closeFence = source.IndexOf("\n---", afterOpen, StringComparison.Ordinal);

        if (closeFence < 0)
            return false; // No closing fence

        string yamlBody   = source[afterOpen..closeFence].Trim();
        remainingSource   = source[(closeFence + 4)..]; // skip \n---

        frontMatter = ParseYamlBody(yamlBody);
        return true;
    }

    private static FrontMatter ParseYamlBody(string yaml)
    {
        var fm = new FrontMatter();

        foreach (var rawLine in yaml.Split('\n'))
        {
            string line = rawLine.Trim();
            if (string.IsNullOrWhiteSpace(line)) continue;

            int colonIdx = line.IndexOf(':', StringComparison.Ordinal);
            if (colonIdx < 0) continue;

            string key   = line[..colonIdx].Trim();
            string value = line[(colonIdx + 1)..].Trim();

            switch (key.ToLowerInvariant())
            {
                case "title":
                    fm.Title = value;
                    break;
                default:
                    fm.ExtraProperties[key] = value;
                    break;
            }
        }

        return fm;
    }
}
