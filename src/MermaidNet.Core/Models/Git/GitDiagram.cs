using MermaidNet.Core.Models;

namespace MermaidNet.Core.Models.Git;

/// <summary>Model produced by parsing a gitGraph diagram.</summary>
public sealed class GitDiagram : DiagramModel
{
    public override DiagramType Type => DiagramType.GitGraph;
    public List<GitBranch> Branches { get; } = [];
    public List<GitCommit> Commits { get; } = [];
    public List<(string From, string To, string? MergeCommitId)> Merges { get; } = [];
}
