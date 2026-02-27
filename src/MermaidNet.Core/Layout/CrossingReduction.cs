namespace MermaidNet.Core.Layout;

/// <summary>
/// Reduces edge crossings between adjacent layers using the barycenter heuristic.
/// Nodes in each layer are sorted by the average position of their neighbours
/// in the adjacent layer (multiple sweep passes, alternating direction).
/// </summary>
internal static class CrossingReduction
{
    /// <summary>
    /// Given a list-of-layers (each layer is an ordered list of node ids),
    /// reorders the nodes within each layer to reduce crossings.
    /// Modifies the layers in-place.
    /// </summary>
    public static void Reduce(List<List<string>> layers, LayoutGraph graph, int passes = 4)
    {
        for (int pass = 0; pass < passes; pass++)
        {
            if (pass % 2 == 0)
            {
                // Forward sweep: use positions from the layer above
                for (int l = 1; l < layers.Count; l++)
                    SortByBarycenter(layers[l], layers[l - 1], graph.InNeighbors);
            }
            else
            {
                // Backward sweep: use positions from the layer below
                for (int l = layers.Count - 2; l >= 0; l--)
                    SortByBarycenter(layers[l], layers[l + 1], graph.OutNeighbors);
            }
        }
    }

    private static void SortByBarycenter(
        List<string> layer,
        List<string> reference,
        Func<string, IReadOnlySet<string>> neighbors)
    {
        var pos = new Dictionary<string, int>(StringComparer.Ordinal);
        for (int i = 0; i < reference.Count; i++) pos[reference[i]] = i;

        layer.Sort((a, b) =>
        {
            float ba = Barycenter(a, pos, neighbors);
            float bb = Barycenter(b, pos, neighbors);
            return ba.CompareTo(bb);
        });
    }

    private static float Barycenter(
        string node,
        Dictionary<string, int> refPositions,
        Func<string, IReadOnlySet<string>> neighbors)
    {
        var nbrs = neighbors(node);
        if (nbrs.Count == 0) return float.MaxValue;
        float sum = 0;
        int   cnt = 0;
        foreach (var n in nbrs)
            if (refPositions.TryGetValue(n, out int p)) { sum += p; cnt++; }
        return cnt == 0 ? float.MaxValue : sum / cnt;
    }
}
