namespace MermaidNet.Core.Models.Er;

/// <summary>A relationship between two ER entities.</summary>
public sealed class ErRelationship
{
    public string FromEntity { get; set; } = string.Empty;
    public string ToEntity { get; set; } = string.Empty;
    public ErCardinality SourceCardinality { get; set; }
    public ErCardinality TargetCardinality { get; set; }
    public bool IsIdentifying { get; set; }
    public string? Label { get; set; }
}
