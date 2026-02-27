using MermaidNet.Core.Common;
using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Git;

namespace MermaidNet.Core.Layout.Engines;

/// <summary>
/// Horizontal (or vertical) timeline with branching lanes for git graphs.
/// Each branch occupies a lane; commits are distributed along the time axis.
/// </summary>
internal sealed class GitGraphLayoutEngine : ILayoutEngine
{
    public IReadOnlyList<DiagramType> SupportedTypes { get; } =
        [DiagramType.GitGraph];

    public ValueTask<DiagramLayout> ComputeLayoutAsync(
        DiagramModel diagram, LayoutOptions options, CancellationToken cancellationToken = default)
    {
        var gd     = (GitDiagram)diagram;
        var layout = new DiagramLayout();

        bool lr     = options.Direction == LayoutDirection.LeftRight;
        float nodeR = 14f;
        float step  = MathF.Max(options.NodeSpacingX, 60f);
        float lane  = MathF.Max(options.NodeSpacingY, 50f);

        // Assign each branch a lane index
        var branches = gd.Branches;
        var branchLane = new Dictionary<string, int>(StringComparer.Ordinal);
        for (int i = 0; i < branches.Count; i++) branchLane[branches[i].Name] = i;

        int commitIndex = 0;
        foreach (var commit in gd.Commits)
        {
            int li = branchLane.TryGetValue(commit.BranchName ?? "main", out int l) ? l : 0;
            float px = lr ? commitIndex * step : li * lane;
            float py = lr ? li * lane          : commitIndex * step;
            var rect = MermaidRect.Centered(new MermaidPoint(px, py), nodeR * 2, nodeR * 2);
            layout.Nodes[commit.Id] = new NodeLayout
            {
                NodeId        = commit.Id,
                Bounds        = rect,
                LabelPosition = new MermaidPoint(px, py + nodeR + 8),
                Layer         = commitIndex,
                Order         = li,
            };
            commitIndex++;
        }

        float totalW = lr ? commitIndex * step : branchLane.Count * lane;
        float totalH = lr ? branchLane.Count * lane : commitIndex * step;
        layout.ContentBounds = new MermaidRect(0, 0, totalW, totalH);
        layout.ViewportSize  = new MermaidSize(totalW + options.NodeSpacingX * 2,
                                               totalH + options.NodeSpacingY * 2);
        return ValueTask.FromResult(layout);
    }
}
