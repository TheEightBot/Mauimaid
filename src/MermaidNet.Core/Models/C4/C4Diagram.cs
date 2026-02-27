using MermaidNet.Core.Models;

namespace MermaidNet.Core.Models.C4;

/// <summary>Model produced by parsing any C4 diagram variant.</summary>
public sealed class C4Diagram : DiagramModel
{
    public override DiagramType Type => Kind switch
    {
        C4DiagramKind.Container  => DiagramType.C4Container,
        C4DiagramKind.Component  => DiagramType.C4Component,
        C4DiagramKind.Dynamic    => DiagramType.C4Dynamic,
        C4DiagramKind.Deployment => DiagramType.C4Deployment,
        _                        => DiagramType.C4Context,
    };

    public C4DiagramKind Kind { get; set; } = C4DiagramKind.Context;
    public Dictionary<string, C4Element> Elements { get; } = new(StringComparer.Ordinal);
    public List<C4Relationship> Relationships { get; } = [];
}
