namespace MermaidNet.Core.Models.Packet;

/// <summary>A field in a packet diagram.</summary>
public sealed class PacketField
{
    public int Start { get; set; }
    public int End { get; set; }
    public string? Label { get; set; }
}
