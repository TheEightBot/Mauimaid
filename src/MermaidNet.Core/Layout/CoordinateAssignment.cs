using MermaidNet.Core.Common;

namespace MermaidNet.Core.Layout;

/// <summary>
/// Assigns pixel coordinates to each node given the layer assignment and
/// the ordered nodes within each layer.
/// </summary>
internal static class CoordinateAssignment
{
    /// <summary>
    /// Assigns a <see cref="MermaidRect"/> to each node.
    /// </summary>
    /// <param name="layers">Layers in order; each layer holds ordered node ids.</param>
    /// <param name="nodeWidth">Callback that returns the desired width of a node.</param>
    /// <param name="nodeHeight">Callback that returns the desired height of a node.</param>
    /// <param name="spacingX">Minimum horizontal spacing between nodes.</param>
    /// <param name="spacingY">Minimum vertical spacing between layers.</param>
    /// <param name="direction">Whether to lay out top-down or left-right.</param>
    public static Dictionary<string, MermaidRect> Assign(
        IReadOnlyList<IReadOnlyList<string>> layers,
        Func<string, float>                 nodeWidth,
        Func<string, float>                 nodeHeight,
        float                               spacingX,
        float                               spacingY,
        LayoutDirection                     direction = LayoutDirection.TopDown)
    {
        var rects = new Dictionary<string, MermaidRect>(StringComparer.Ordinal);

        if (direction is LayoutDirection.TopDown or LayoutDirection.BottomUp)
        {
            // ── Top-Down: layers are rows ───────────────────────────────────
            float y = 0;
            bool  reverse = direction == LayoutDirection.BottomUp;
            var   orderedLayers = reverse
                ? (IEnumerable<IReadOnlyList<string>>)layers.Reverse()
                : layers;

            foreach (var layer in orderedLayers)
            {
                float layerH = 0;
                foreach (var id in layer) layerH = Math.Max(layerH, nodeHeight(id));

                // Centre all nodes in the layer horizontally
                float totalW = 0;
                foreach (var id in layer) totalW += nodeWidth(id) + spacingX;
                if (layer.Count > 0) totalW -= spacingX;

                float x = 0;
                foreach (var id in layer)
                {
                    float nw = nodeWidth(id), nh = nodeHeight(id);
                    rects[id] = new MermaidRect(x, y + (layerH - nh) / 2f, nw, nh);
                    x += nw + spacingX;
                }
                y += layerH + spacingY;
            }
        }
        else
        {
            // ── Left-Right: layers are columns ─────────────────────────────
            float x = 0;
            bool  reverse = direction == LayoutDirection.RightLeft;
            var   orderedLayers = reverse
                ? (IEnumerable<IReadOnlyList<string>>)layers.Reverse()
                : layers;

            foreach (var layer in orderedLayers)
            {
                float layerW = 0;
                foreach (var id in layer) layerW = Math.Max(layerW, nodeWidth(id));

                float y = 0;
                foreach (var id in layer)
                {
                    float nw = nodeWidth(id), nh = nodeHeight(id);
                    rects[id] = new MermaidRect(x + (layerW - nw) / 2f, y, nw, nh);
                    y += nh + spacingY;
                }
                x += layerW + spacingX;
            }
        }

        return rects;
    }
}
