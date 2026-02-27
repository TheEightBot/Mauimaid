namespace MermaidNet.Core.Models;

/// <summary>
/// Describes the directional or connectivity semantics of an edge.
/// </summary>
public enum EdgeType
{
    /// <summary>Directed edge: source → target.</summary>
    Directed,

    /// <summary>Bidirectional edge: source ↔ target.</summary>
    Bidirectional,

    /// <summary>Undirected edge (no arrow).</summary>
    Undirected,

    /// <summary>Self-loop: the source and target are the same node.</summary>
    SelfLoop,
}
