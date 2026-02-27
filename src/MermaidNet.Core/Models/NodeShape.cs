namespace MermaidNet.Core.Models;

/// <summary>
/// Defines the visual shape of a node in node-based diagrams.
/// </summary>
public enum NodeShape
{
    /// <summary>Default rectangle.</summary>
    Rectangle,

    /// <summary>Rounded rectangle (<c>[[ ]]</c> / <c>( )</c>).</summary>
    RoundedRectangle,

    /// <summary>Stadium / pill shape (<c>([ ])</c>).</summary>
    Stadium,

    /// <summary>Cylinder (<c>[( )]</c>).</summary>
    Cylinder,

    /// <summary>Circle (<c>(( ))</c>).</summary>
    Circle,

    /// <summary>Asymmetric / flag shape (<c>&gt; ]</c>).</summary>
    Asymmetric,

    /// <summary>Rhombus / diamond (<c>{ }</c>).</summary>
    Rhombus,

    /// <summary>Hexagon (<c>{{ }}</c>).</summary>
    Hexagon,

    /// <summary>Parallelogram (<c>[/ /]</c>).</summary>
    Parallelogram,

    /// <summary>Reverse parallelogram (<c>[\ \]</c>).</summary>
    ParallelogramAlt,

    /// <summary>Trapezoid (<c>[/ \]</c>).</summary>
    Trapezoid,

    /// <summary>Reverse trapezoid (<c>[\ /]</c>).</summary>
    TrapezoidAlt,

    /// <summary>Double circle (<c>((( )))</c>).</summary>
    DoubleCircle,

    /// <summary>Subroutine / subprocess (<c>[[ ]]</c>).</summary>
    Subroutine,

    /// <summary>Card / notched rectangle.</summary>
    Card,

    /// <summary>Lean-right parallelogram.</summary>
    LeanRight,

    /// <summary>Lean-left parallelogram.</summary>
    LeanLeft,

    /// <summary>Cross-circle.</summary>
    CrossCircle,

    /// <summary>Bow-tie / hourglass.</summary>
    BowTie,
}
