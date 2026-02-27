namespace MermaidNet.Core.Models.Requirement;

/// <summary>A single requirement node.</summary>
public sealed class RequirementModel
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Text { get; set; }
    public RequirementType RequirementType { get; set; }
    public RequirementRisk Risk { get; set; }
    public string? VerifyMethod { get; set; }
}
