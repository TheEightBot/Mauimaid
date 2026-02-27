namespace MermaidNet.Core.Rendering;

/// <summary>
/// Defines the shape of an arrow head at the end of an edge.
/// </summary>
public enum ArrowHeadType
{
    /// <summary>No arrow head.</summary>
    None,

    /// <summary>Standard filled triangle arrow (→).</summary>
    Arrow,

    /// <summary>Open / unfilled arrow head.</summary>
    OpenArrow,

    /// <summary>Filled circle.</summary>
    Circle,

    /// <summary>Open circle (ring).</summary>
    OpenCircle,

    /// <summary>Filled diamond (for UML aggregation / composition).</summary>
    Diamond,

    /// <summary>Open diamond.</summary>
    OpenDiamond,

    /// <summary>Cross / X mark.</summary>
    Cross,

    /// <summary>ERD one-to-one crow's foot tick.</summary>
    ErdOne,

    /// <summary>ERD many crow's foot fork.</summary>
    ErdMany,

    /// <summary>ERD zero-or-one (circle + tick).</summary>
    ErdZeroOrOne,

    /// <summary>ERD zero-or-many (circle + fork).</summary>
    ErdZeroOrMany,

    /// <summary>ERD one-or-many (tick + fork).</summary>
    ErdOneOrMany,
}
