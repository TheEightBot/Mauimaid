using MermaidNet.Core.Models;

namespace MermaidNet.Core.Models.Pie;

/// <summary>Model produced by parsing a pie diagram.</summary>
public sealed class PieDiagram : DiagramModel
{
    public override DiagramType Type => DiagramType.PieChart;
    public bool ShowData { get; set; }
    public List<PieSection> Sections { get; } = [];
}
