namespace MermaidNet.Core.Models;

/// <summary>
/// Identifies the type of Mermaid diagram.
/// </summary>
public enum DiagramType
{
    /// <summary>Unknown or unsupported diagram type.</summary>
    Unknown = 0,

    /// <summary>Flowchart / graph diagram (graph TD, flowchart LR, etc.).</summary>
    Flowchart,

    /// <summary>Sequence diagram.</summary>
    SequenceDiagram,

    /// <summary>Class diagram.</summary>
    ClassDiagram,

    /// <summary>State diagram (v1).</summary>
    StateDiagram,

    /// <summary>State diagram v2.</summary>
    StateDiagramV2,

    /// <summary>Entity-relationship diagram.</summary>
    ErDiagram,

    /// <summary>User journey diagram.</summary>
    UserJourney,

    /// <summary>Gantt chart.</summary>
    GanttChart,

    /// <summary>Pie chart.</summary>
    PieChart,

    /// <summary>Quadrant chart.</summary>
    QuadrantChart,

    /// <summary>Requirement diagram.</summary>
    RequirementDiagram,

    /// <summary>Git graph.</summary>
    GitGraph,

    /// <summary>C4 Context diagram.</summary>
    C4Context,

    /// <summary>C4 Container diagram.</summary>
    C4Container,

    /// <summary>C4 Component diagram.</summary>
    C4Component,

    /// <summary>C4 Dynamic diagram.</summary>
    C4Dynamic,

    /// <summary>C4 Deployment diagram.</summary>
    C4Deployment,

    /// <summary>Mindmap diagram.</summary>
    Mindmap,

    /// <summary>Timeline diagram.</summary>
    Timeline,

    /// <summary>ZenUML sequence diagram.</summary>
    ZenUml,

    /// <summary>Sankey diagram.</summary>
    Sankey,

    /// <summary>XY chart (bar, line).</summary>
    XyChart,

    /// <summary>Block diagram.</summary>
    BlockDiagram,

    /// <summary>Packet diagram.</summary>
    PacketDiagram,

    /// <summary>Kanban board.</summary>
    Kanban,

    /// <summary>Architecture diagram (beta).</summary>
    ArchitectureDiagram,

    /// <summary>Radar chart (beta).</summary>
    RadarChart,

    /// <summary>Treemap diagram (beta).</summary>
    Treemap,
}
