namespace MermaidNet.Core.Models.Sequence;

/// <summary>A participant (actor or participant) in a sequence diagram.</summary>
public sealed class SequenceParticipant
{
    public string Id { get; set; } = string.Empty;
    public string? Alias { get; set; }
    public bool IsActor { get; set; }
    public int Order { get; set; }
}
