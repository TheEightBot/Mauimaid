namespace MermaidNet.Core.Layout;

/// <summary>
/// Assigns nodes in a DAG to horizontal layers using the longest-path algorithm.
/// Nodes with no predecessors are placed in layer 0; each successor is placed in
/// a layer at least one greater than every predecessor.
/// </summary>
internal static class LayerAssignment
{
    /// <summary>
    /// Returns a dictionary mapping each node id to its zero-based layer index.
    /// Cycles are broken greedily (back edges are ignored via a visited set).
    /// </summary>
    public static Dictionary<string, int> Assign(LayoutGraph graph)
    {
        var layer  = new Dictionary<string, int>(StringComparer.Ordinal);
        var visited = new HashSet<string>(StringComparer.Ordinal);

        // Topological order via iterative DFS
        var order = new List<string>();
        var stack = new Stack<(string Id, bool Processed)>();

        foreach (var n in graph.Nodes)
            if (!visited.Contains(n))
                stack.Push((n, false));

        while (stack.Count > 0)
        {
            var (id, processed) = stack.Pop();
            if (processed)  { order.Add(id); continue; }
            if (visited.Contains(id)) continue;
            visited.Add(id);
            stack.Push((id, true));
            foreach (var succ in graph.OutNeighbors(id))
                if (!visited.Contains(succ))
                    stack.Push((succ, false));
        }

        // DFS post-order is reverse topological; reverse to get sources-first order
        order.Reverse();

        // Assign layers in topological order (sources first)
        foreach (var id in order)
        {
            int maxPred = -1;
            foreach (var pred in graph.InNeighbors(id))
                if (layer.TryGetValue(pred, out int pl)) maxPred = Math.Max(maxPred, pl);
            layer[id] = maxPred + 1;
        }

        return layer;
    }
}
