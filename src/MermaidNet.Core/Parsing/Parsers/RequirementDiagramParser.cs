using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Requirement;
using MermaidNet.Core.Parsing.Grammar;

namespace MermaidNet.Core.Parsing.Parsers;

/// <summary>Parses <c>requirementDiagram</c> diagrams.</summary>
public sealed class RequirementDiagramParser : IDiagramParser
{
    public DiagramType SupportedType => DiagramType.RequirementDiagram;

    public DiagramModel Parse(TokenStream stream)
    {
        var diagram = new RequirementDiagram();
        stream.SkipTrivia();
        if (stream.Current.Type == TokenType.KwRequirementDiagram) stream.Consume();

        while (!stream.IsEnd)
        {
            stream.SkipTrivia();
            if (stream.IsEnd) break;

            string line = stream.ConsumeLine().Trim();
            if (string.IsNullOrWhiteSpace(line)) continue;

            // Relationship: elem1 - type -> elem2
            if (line.Contains("->") || line.Contains("<-"))
            {
                // Parse relationship line
                var relParts = line.Split([" - ", " -> ", " <- ", " <-> "], StringSplitOptions.RemoveEmptyEntries);
                if (relParts.Length >= 2)
                {
                    var rel = new RequirementRelationship
                    {
                        SourceId = relParts[0].Trim(),
                        TargetId = relParts[^1].Trim(),
                    };
                    diagram.Relationships.Add(rel);
                }
                continue;
            }

            // Requirement block: requirementType name { ... }
            var typeNames = new[] { "requirement", "functionalRequirement", "interfaceRequirement",
                "performanceRequirement", "physicalRequirement", "designConstraint" };
            bool isReq = typeNames.Any(t => line.StartsWith(t, StringComparison.OrdinalIgnoreCase));

            if (isReq)
            {
                // Skip body until matching }
                while (!stream.IsEnd && !stream.ConsumeLine().Trim().Equals("}"))
                { /* consume body */ }
                continue;
            }

            // Element block
            if (line.StartsWith("element", StringComparison.OrdinalIgnoreCase))
            {
                while (!stream.IsEnd && !stream.ConsumeLine().Trim().Equals("}"))
                { /* consume body */ }
            }
        }

        return diagram;
    }
}
