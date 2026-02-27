using MermaidNet.Core.Models;

namespace MermaidNet.Core.Layout;

/// <summary>
/// Computes positions for all nodes and routes all edges in a diagram.
/// Different implementations exist for different diagram types
/// (e.g. Sugiyama for DAGs, force-directed for general graphs, radial for pie/mindmap).
/// </summary>
public interface ILayoutEngine
{
    /// <summary>
    /// Identifies which diagram type(s) this engine handles.
    /// The pipeline selects the correct engine based on <see cref="DiagramModel.Type"/>.
    /// </summary>
    IReadOnlyList<DiagramType> SupportedTypes { get; }

    /// <summary>
    /// Computes the layout for <paramref name="diagram"/> and returns a
    /// <see cref="DiagramLayout"/> containing the resolved positions.
    /// </summary>
    /// <param name="diagram">Parsed diagram model to lay out.</param>
    /// <param name="options">Layout tuning options (spacing, direction, routing).</param>
    /// <param name="cancellationToken">Token for cooperative cancellation.</param>
    /// <returns>
    /// A task that resolves to the completed <see cref="DiagramLayout"/>.
    /// </returns>
    ValueTask<DiagramLayout> ComputeLayoutAsync(
        DiagramModel diagram,
        LayoutOptions options,
        CancellationToken cancellationToken = default);
}
