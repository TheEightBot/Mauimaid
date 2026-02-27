namespace MermaidNet.Core.Models.Git;

/// <summary>A branch in a gitGraph diagram.</summary>
public sealed class GitBranch
{
    public string Name { get; set; } = string.Empty;
    public int Order { get; set; }
    public string? ParentBranchName { get; set; }
    public string? BranchFromCommitId { get; set; }
}
