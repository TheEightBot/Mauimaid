using MermaidNet.Core.Models;

namespace MermaidNet.Core.Models.Packet;

/// <summary>Model produced by parsing a packet-beta diagram.</summary>
public sealed class PacketDiagram : DiagramModel
{
    public override DiagramType Type => DiagramType.PacketDiagram;
    public List<PacketField> Fields { get; } = [];
}
