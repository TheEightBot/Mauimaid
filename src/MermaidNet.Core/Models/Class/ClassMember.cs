namespace MermaidNet.Core.Models.Class;

/// <summary>A field or method on a UML class.</summary>
public sealed class ClassMember
{
    public string Name { get; set; } = string.Empty;
    public string? Type { get; set; }
    public ClassMemberVisibility Visibility { get; set; }
    public bool IsMethod { get; set; }
    public string? Parameters { get; set; }
    public bool IsStatic { get; set; }
    public bool IsAbstract { get; set; }
    public string? Classifier { get; set; }
}
