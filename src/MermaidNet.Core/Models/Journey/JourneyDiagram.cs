using MermaidNet.Core.Models;

namespace MermaidNet.Core.Models.Journey;

/// <summary>Model produced by parsing a journey diagram.</summary>
public sealed class JourneyDiagram : DiagramModel
{
    public override DiagramType Type => DiagramType.UserJourney;
    public List<JourneySection> Sections { get; } = [];
    public List<string> Actors { get; } = [];
}
