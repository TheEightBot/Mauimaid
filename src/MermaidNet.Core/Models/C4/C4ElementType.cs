namespace MermaidNet.Core.Models.C4;

/// <summary>Type of a C4 diagram element.</summary>
public enum C4ElementType
{
    Person, System, SystemExt, SystemDb, SystemDbExt,
    Container, ContainerDb, ContainerQueue,
    Component, ComponentDb, ComponentQueue,
    Node, Boundary, EnterpriseBounder,
}
