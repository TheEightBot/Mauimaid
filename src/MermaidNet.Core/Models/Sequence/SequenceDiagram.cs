using MermaidNet.Core.Models;

namespace MermaidNet.Core.Models.Sequence;

/// <summary>Model produced by parsing a sequenceDiagram.</summary>
public sealed class SequenceDiagram : DiagramModel
{
    public override DiagramType Type => DiagramType.SequenceDiagram;
    public bool AutoNumber { get; set; }
    public List<SequenceParticipant> Participants { get; } = [];
    public List<object> Elements { get; } = [];
}
