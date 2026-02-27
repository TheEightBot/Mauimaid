namespace MermaidNet.Core.Models.Sequence;

/// <summary>Placement of a note in a sequence diagram.</summary>
public enum NotePlacement { LeftOf, RightOf, Over }

/// <summary>A note annotation in a sequence diagram.</summary>
public sealed class SequenceNote
{
    public List<string> ParticipantIds { get; } = [];
    public NotePlacement Placement { get; set; } = NotePlacement.RightOf;
    public string? Text { get; set; }
}
