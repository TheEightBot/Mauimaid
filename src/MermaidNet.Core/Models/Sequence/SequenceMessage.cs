namespace MermaidNet.Core.Models.Sequence;

/// <summary>A message between two participants in a sequence diagram.</summary>
public sealed class SequenceMessage
{
    public string FromId { get; set; } = string.Empty;
    public string ToId { get; set; } = string.Empty;
    public string? Label { get; set; }
    public MessageArrowType ArrowType { get; set; } = MessageArrowType.SolidFilled;
    public bool Activates { get; set; }
    public bool Deactivates { get; set; }
}
