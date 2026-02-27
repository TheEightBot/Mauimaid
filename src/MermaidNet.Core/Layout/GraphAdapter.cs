namespace MermaidNet.Core.Layout;

/// <summary>
/// Lightweight generic directed graph used by layout algorithms.
/// Nodes are identified by string ids; weights are optional metadata.
/// </summary>
internal sealed class LayoutGraph
{
    private readonly Dictionary<string, HashSet<string>> _outEdges  = new(StringComparer.Ordinal);
    private readonly Dictionary<string, HashSet<string>> _inEdges   = new(StringComparer.Ordinal);
    private readonly List<(string Src, string Dst)>       _edgeList  = [];

    /// <summary>All node ids in insertion order.</summary>
    public IReadOnlyList<string> Nodes { get; private set; } = [];
    private readonly List<string> _nodes = [];

    /// <summary>All directed edges (src → dst).</summary>
    public IReadOnlyList<(string Src, string Dst)> Edges => _edgeList;

    /// <summary>Adds a node if it has not already been added.</summary>
    public void AddNode(string id)
    {
        if (_outEdges.ContainsKey(id)) return;
        _outEdges[id] = [];
        _inEdges[id]  = [];
        _nodes.Add(id);
        Nodes = _nodes;
    }

    /// <summary>Adds a directed edge, adding both endpoints if needed.</summary>
    public void AddEdge(string src, string dst)
    {
        AddNode(src);
        AddNode(dst);
        _outEdges[src].Add(dst);
        _inEdges[dst].Add(src);
        _edgeList.Add((src, dst));
    }

    /// <summary>Returns outgoing neighbour ids for a node.</summary>
    public IReadOnlySet<string> OutNeighbors(string id)
        => _outEdges.TryGetValue(id, out var s) ? s : (IReadOnlySet<string>)new HashSet<string>();

    /// <summary>Returns incoming neighbour ids for a node.</summary>
    public IReadOnlySet<string> InNeighbors(string id)
        => _inEdges.TryGetValue(id, out var s) ? s : (IReadOnlySet<string>)new HashSet<string>();

    /// <summary>In-degree (number of incoming edges) for a node.</summary>
    public int InDegree(string id) => _inEdges.TryGetValue(id, out var s) ? s.Count : 0;
}
