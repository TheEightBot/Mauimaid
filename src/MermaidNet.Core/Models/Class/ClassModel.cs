namespace MermaidNet.Core.Models.Class;

/// <summary>A UML class, interface, or enumeration in a class diagram.</summary>
public sealed class ClassModel
{
    public string Id { get; set; } = string.Empty;
    public string? Label { get; set; }
    public string? Classifier { get; set; }
    public bool IsAbstract { get; set; }
    public bool IsInterface { get; set; }
    public List<ClassMember> Members { get; } = [];
    public List<string> CssClasses { get; } = [];
    public string? Note { get; set; }
}
