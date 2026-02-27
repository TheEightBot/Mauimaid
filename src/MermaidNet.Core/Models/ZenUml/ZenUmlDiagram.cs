using MermaidNet.Core.Models;

namespace MermaidNet.Core.Models.ZenUml;

/// <summary>
/// Model produced by parsing a zenuml diagram.
/// The raw source is preserved for rendering via the JavaScript ZenUML renderer.
/// </summary>
public sealed class ZenUmlDiagram : DiagramModel
{
    public override DiagramType Type => DiagramType.ZenUml;
    public string RawBody { get; set; } = string.Empty;
}
