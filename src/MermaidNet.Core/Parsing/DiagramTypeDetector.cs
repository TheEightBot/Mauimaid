using MermaidNet.Core.Models;

namespace MermaidNet.Core.Parsing;

/// <summary>
/// Fast O(n) scan that maps the first meaningful keyword in a Mermaid source string
/// to a <see cref="DiagramType"/> without doing a full parse.
/// </summary>
public static class DiagramTypeDetector
{
    private static readonly Dictionary<TokenType, DiagramType> _map = new()
    {
        [TokenType.KwFlowchart]          = DiagramType.Flowchart,
        [TokenType.KwSequenceDiagram]    = DiagramType.SequenceDiagram,
        [TokenType.KwClassDiagram]       = DiagramType.ClassDiagram,
        [TokenType.KwStateDiagram]       = DiagramType.StateDiagram,
        [TokenType.KwStateDiagramV2]     = DiagramType.StateDiagramV2,
        [TokenType.KwErDiagram]          = DiagramType.ErDiagram,
        [TokenType.KwJourney]            = DiagramType.UserJourney,
        [TokenType.KwGantt]              = DiagramType.GanttChart,
        [TokenType.KwPie]                = DiagramType.PieChart,
        [TokenType.KwQuadrantChart]      = DiagramType.QuadrantChart,
        [TokenType.KwRequirementDiagram] = DiagramType.RequirementDiagram,
        [TokenType.KwGitGraph]           = DiagramType.GitGraph,
        [TokenType.KwC4Context]          = DiagramType.C4Context,
        [TokenType.KwC4Container]        = DiagramType.C4Container,
        [TokenType.KwC4Component]        = DiagramType.C4Component,
        [TokenType.KwC4Dynamic]          = DiagramType.C4Dynamic,
        [TokenType.KwC4Deployment]       = DiagramType.C4Deployment,
        [TokenType.KwMindmap]            = DiagramType.Mindmap,
        [TokenType.KwTimeline]           = DiagramType.Timeline,
        [TokenType.KwZenUml]             = DiagramType.ZenUml,
        [TokenType.KwSankey]             = DiagramType.Sankey,
        [TokenType.KwXyChart]            = DiagramType.XyChart,
        [TokenType.KwBlock]              = DiagramType.BlockDiagram,
        [TokenType.KwPacket]             = DiagramType.PacketDiagram,
        [TokenType.KwKanban]             = DiagramType.Kanban,
        [TokenType.KwArchitecture]       = DiagramType.ArchitectureDiagram,
        [TokenType.KwRadar]              = DiagramType.RadarChart,
        [TokenType.KwTreemap]            = DiagramType.Treemap,
    };

    /// <summary>
    /// Detects the diagram type from <paramref name="source"/> by scanning until
    /// the first diagram-type keyword is found (skipping comments, directives, and
    /// front-matter).
    /// </summary>
    /// <returns>
    /// The detected <see cref="DiagramType"/>, or <see cref="DiagramType.Unknown"/>
    /// when no known keyword is found.
    /// </returns>
    public static DiagramType Detect(string source)
    {
        ArgumentNullException.ThrowIfNull(source);

        var tokens = MermaidLexer.Tokenize(source);
        bool inFrontMatter = false;

        foreach (var token in tokens)
        {
            switch (token.Type)
            {
                case TokenType.FrontMatterFence:
                    inFrontMatter = !inFrontMatter;
                    continue;

                case TokenType.FrontMatterContent:
                case TokenType.Comment:
                case TokenType.Directive:
                case TokenType.Whitespace:
                case TokenType.Newline:
                    continue;

                case TokenType.Eof:
                    return DiagramType.Unknown;
            }

            if (inFrontMatter) continue;

            if (_map.TryGetValue(token.Type, out var dt))
                return dt;

            // If we hit an unknown token before any keyword, stop searching
            return DiagramType.Unknown;
        }

        return DiagramType.Unknown;
    }
}
