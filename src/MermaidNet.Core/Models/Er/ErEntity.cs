namespace MermaidNet.Core.Models.Er;

/// <summary>An entity (table) in an ER diagram.</summary>
public sealed class ErEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Alias { get; set; }
    public List<ErAttribute> Attributes { get; } = [];
}
