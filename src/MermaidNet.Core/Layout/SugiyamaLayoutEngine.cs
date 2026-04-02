using MermaidNet.Core.Common;
using MermaidNet.Core.Models;

namespace MermaidNet.Core.Layout;

/// <summary>
/// Base class for layout engines that use the Sugiyama pipeline:
/// cycle-removal → layer-assignment → crossing-reduction → coordinate-assignment.
/// Subclasses populate a <see cref="LayoutGraph"/> from their concrete model
/// and may override node sizing.
/// </summary>
internal abstract class SugiyamaLayoutEngine : ILayoutEngine
{
    /// <inheritdoc/>
    public abstract IReadOnlyList<DiagramType> SupportedTypes { get; }

    /// <inheritdoc/>
    public ValueTask<DiagramLayout> ComputeLayoutAsync(
        DiagramModel       diagram,
        LayoutOptions      options,
        CancellationToken  cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var result = RunLayout(diagram, options);
        return ValueTask.FromResult(result);
    }

    // ── Template method ──────────────────────────────────────────────────────

    /// <summary>Subclasses fill the graph from their domain model.</summary>
    protected abstract LayoutGraph BuildGraph(DiagramModel diagram);

    /// <summary>
    /// Subclasses may override to return the display label for a given node.
    /// The default returns <see langword="null"/> (no label-aware sizing).
    /// </summary>
    protected virtual string? GetNodeLabel(string nodeId) => null;

    /// <summary>
    /// Subclasses may override to supply per-node sizes.
    /// When <see cref="LayoutOptions.TextMeasurer"/> is set and
    /// <see cref="GetNodeLabel"/> returns a non-empty string, the node is sized
    /// to fit its label text (plus padding); otherwise the minimum sizes apply.
    /// </summary>
    protected virtual (float W, float H) NodeSize(string nodeId, LayoutOptions options)
    {
        var label = GetNodeLabel(nodeId);
        if (!string.IsNullOrEmpty(label) && options.TextMeasurer is not null)
        {
            var measured = options.TextMeasurer(label);
            if (!measured.IsEmpty)
            {
                var w = Math.Max(measured.Width  + options.NodePaddingX * 2,
                                 options.MinNodeWidth + options.NodePaddingX * 2);
                var h = Math.Max(measured.Height + options.NodePaddingY * 2,
                                 options.MinNodeHeight + options.NodePaddingY * 2);
                return (w, h);
            }
        }
        return (options.MinNodeWidth  + options.NodePaddingX * 2,
                options.MinNodeHeight + options.NodePaddingY * 2);
    }

    // ── Core pipeline ────────────────────────────────────────────────────────

    private DiagramLayout RunLayout(DiagramModel diagram, LayoutOptions options)
    {
        var graph = BuildGraph(diagram);
        var layout = new DiagramLayout();

        if (graph.Nodes.Count == 0)
        {
            layout.ContentBounds = MermaidRect.Empty;
            layout.ViewportSize  = new MermaidSize(options.MinNodeWidth, options.MinNodeHeight);
            return layout;
        }

        // 1. Layer assignment (longest-path)
        var layerMap = LayerAssignment.Assign(graph);

        // 2. Group into layers
        int maxLayer = 0;
        foreach (var v in layerMap.Values) maxLayer = Math.Max(maxLayer, v);
        var layers = new List<List<string>>(maxLayer + 1);
        for (int i = 0; i <= maxLayer; i++) layers.Add([]);
        foreach (var (id, l) in layerMap) layers[l].Add(id);

        // 3. Crossing reduction
        CrossingReduction.Reduce(layers, graph);

        // 4. Coordinate assignment
        var rects = CoordinateAssignment.Assign(
            layers,
            id => NodeSize(id, options).W,
            id => NodeSize(id, options).H,
            options.NodeSpacingX,
            options.NodeSpacingY,
            options.Direction);

        // 5. Populate NodeLayouts
        foreach (var (id, rect) in rects)
        {
            int layer = layerMap.TryGetValue(id, out int l) ? l : 0;
            int order = layers.Count > layer ? layers[layer].IndexOf(id) : 0;
            layout.Nodes[id] = new NodeLayout
            {
                NodeId        = id,
                Bounds        = rect,
                LabelPosition = rect.Center,
                Layer         = layer,
                Order         = order,
            };
        }

        // 6. Route edges
        foreach (var (src, dst) in graph.Edges)
        {
            if (!rects.TryGetValue(src, out var srcRect) ||
                !rects.TryGetValue(dst, out var dstRect)) continue;

            var pts = EdgeRouter.Route(srcRect, dstRect, options.EdgeRouting, options.Direction);
            var midPt = pts.Count > 0 ? pts[pts.Count / 2] : MermaidPoint.Zero;
            var edgeLayout = new EdgeLayout
            {
                SourceId      = src,
                TargetId      = dst,
                LabelPosition = midPt,
                IsBezier      = options.EdgeRouting is EdgeRouting.Spline or EdgeRouting.BasisSpline,
            };
            edgeLayout.Points.AddRange(pts);
            layout.Edges.Add(edgeLayout);
        }

        // 7. Compute content bounds
        float minX = float.MaxValue, minY = float.MaxValue;
        float maxX = float.MinValue, maxY = float.MinValue;
        foreach (var (_, rect) in rects)
        {
            minX = Math.Min(minX, rect.X);
            minY = Math.Min(minY, rect.Y);
            maxX = Math.Max(maxX, rect.Right);
            maxY = Math.Max(maxY, rect.Bottom);
        }
        layout.ContentBounds = new MermaidRect(minX, minY, maxX - minX, maxY - minY);
        layout.ViewportSize  = new MermaidSize(
            maxX - minX + options.NodeSpacingX * 2,
            maxY - minY + options.NodeSpacingY * 2);

        return layout;
    }
}
