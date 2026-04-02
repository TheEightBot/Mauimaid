using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Git;
using MermaidNet.Core.Parsing.Grammar;

namespace MermaidNet.Core.Parsing.Parsers;

/// <summary>Parses <c>gitGraph</c> diagrams.</summary>
public sealed class GitGraphParser : IDiagramParser
{
    public DiagramType SupportedType => DiagramType.GitGraph;

    private GitDiagram _diagram = null!;
    private TokenStream _stream = null!;
    private string _currentBranch = "main";
    private int _commitOrder;

    public DiagramModel Parse(TokenStream stream)
    {
        _diagram       = new GitDiagram();
        _stream        = stream;
        _currentBranch = "main";
        _commitOrder   = 0;

        _stream.SkipTrivia();
        if (_stream.Current.Type == TokenType.KwGitGraph) _stream.Consume();
        _stream.ConsumeLine(); // skip rest of keyword line (LR etc)

        EnsureBranch("main");

        while (!_stream.IsEnd)
        {
            _stream.SkipTrivia();
            if (_stream.IsEnd) break;

            string line = _stream.ConsumeLine().Trim();
            if (string.IsNullOrWhiteSpace(line)) continue;

            var parts = line.Split(' ', 2, StringSplitOptions.TrimEntries);
            string cmd = parts[0].ToLowerInvariant();
            string arg = parts.Length > 1 ? parts[1] : string.Empty;

            switch (cmd)
            {
                case "commit":
                    ParseCommit(arg);
                    break;
                case "branch":
                    EnsureBranch(arg);
                    break;
                case "checkout":
                    if (!string.IsNullOrEmpty(arg)) { _currentBranch = arg; EnsureBranch(arg); }
                    break;
                case "merge":
                    ParseMerge(arg);
                    break;
                case "cherry-pick":
                    break; // simplified
            }
        }

        return _diagram;
    }

    private void ParseCommit(string options)
    {
        var commit = new GitCommit { BranchName = _currentBranch, Order = _commitOrder, Id = $"commit-{_commitOrder}" };
        _commitOrder++;
        // Parse options: id:"x", msg:"y", type:REVERSE/HIGHLIGHT, tag:"v"
        var parts = options.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        foreach (var part in parts)
        {
            if (part.StartsWith("id:", StringComparison.OrdinalIgnoreCase))
                commit.Id = part[3..].Trim('"');
            else if (part.StartsWith("msg:", StringComparison.OrdinalIgnoreCase) || part.StartsWith("\""))
                commit.Message = part.TrimStart("msg:".ToCharArray()).Trim('"');
            else if (part.StartsWith("type:", StringComparison.OrdinalIgnoreCase))
                commit.CommitType = part[5..].Trim().ToUpperInvariant() switch
                {
                    "REVERSE"   => GitCommitType.Reverse,
                    "HIGHLIGHT" => GitCommitType.Highlight,
                    _           => GitCommitType.Normal,
                };
            else if (part.StartsWith("tag:", StringComparison.OrdinalIgnoreCase))
                commit.Tag = part[4..].Trim('"');
        }
        _diagram.Commits.Add(commit);
    }

    private void ParseMerge(string options)
    {
        var parts = options.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        string fromBranch = parts.Length > 0 ? parts[0] : string.Empty;
        _diagram.Merges.Add((fromBranch, _currentBranch, null));
        _commitOrder++;
    }

    private void EnsureBranch(string name)
    {
        if (!_diagram.Branches.Any(b => b.Name == name))
            _diagram.Branches.Add(new GitBranch { Name = name, Order = _diagram.Branches.Count });
        _currentBranch = name;
    }
}
