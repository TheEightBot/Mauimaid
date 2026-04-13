using MermaidNet.Core.Layout;
using MermaidNet.Core.Models;

namespace MermaidNet.Core.Rendering;

/// <summary>
/// Transforms a parsed <see cref="DiagramModel"/> (plus optional pre-computed layout)
/// into drawing calls on an <see cref="IRenderContext"/>.
/// </summary>
public interface IDiagramRenderer
{
    /// <summary>
    /// Identifies which diagram type this renderer handles.
    /// The rendering pipeline selects the correct renderer by matching
    /// <see cref="DiagramModel.Type"/> against this property.
    /// </summary>
    DiagramType DiagramType { get; }

    /// <summary>
    /// Renders the <paramref name="diagram"/> onto the supplied <paramref name="context"/>.
    /// </summary>
    /// <param name="diagram">Parsed diagram model.</param>
    /// <param name="context">Platform-specific rendering surface.</param>
    /// <param name="options">Rendering options such as theme, padding, and scale.</param>
    /// <param name="cancellationToken">Token for cooperative cancellation on long renders.</param>
    /// <returns>A task that completes with the <see cref="DiagramLayout"/> used during rendering.</returns>
    ValueTask<DiagramLayout> RenderAsync(
        DiagramModel diagram,
        IRenderContext context,
        RenderOptions options,
        CancellationToken cancellationToken = default);
}
