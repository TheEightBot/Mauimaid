namespace MermaidNet.Core.Models.Er;

/// <summary>An attribute (column) in an ER entity.</summary>
public sealed class ErAttribute
{
    public string Name { get; set; } = string.Empty;
    public string? Type { get; set; }
    public bool IsPrimaryKey { get; set; }
    public bool IsForeignKey { get; set; }
    public bool IsUnique { get; set; }
    public string? Comment { get; set; }
}
