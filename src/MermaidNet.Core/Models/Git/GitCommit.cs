namespace MermaidNet.Core.Models.Git;

/// <summary>A commit in a gitGraph diagram.</summary>
public sealed class GitCommit
{
    public string? Id { get; set; }
    public string? Message { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public GitCommitType CommitType { get; set; }
    public string? Tag { get; set; }
    public int Order { get; set; }
}
