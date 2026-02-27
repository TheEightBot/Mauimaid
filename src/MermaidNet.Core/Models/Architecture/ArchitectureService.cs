namespace MermaidNet.Core.Models.Architecture;

/// <summary>A service node in an architecture diagram.</summary>
public sealed class ArchitectureService
{
    public string Id { get; set; } = string.Empty;
    public string? Label { get; set; }
    public ArchitectureServiceShape Shape { get; set; }
    public string? GroupId { get; set; }
    public string? Icon { get; set; }
}
