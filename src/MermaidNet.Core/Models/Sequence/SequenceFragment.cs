namespace MermaidNet.Core.Models.Sequence;

/// <summary>Type of a combined fragment.</summary>
public enum FragmentType { Loop, Alt, Opt, Par, Break, Critical, Seq, Strict, Neg }

/// <summary>An operand (section) inside a combined fragment.</summary>
public sealed class FragmentOperand
{
    public string? Guard { get; set; }
    public List<object> Elements { get; } = [];
}

/// <summary>A combined fragment in a sequence diagram.</summary>
public sealed class SequenceFragment
{
    public FragmentType FragmentType { get; set; }
    public string? Label { get; set; }
    public List<FragmentOperand> Operands { get; } = [];
}
