using MermaidNet.Core.Models;

namespace MermaidNet.Core.Parsing;

/// <summary>
/// Public entry point for the MermaidNet parsing pipeline.
/// Dispatches to diagram-type-specific parsers after detecting the diagram type,
/// extracting front-matter, and processing init directives.
/// </summary>
public static class MermaidParser
{
    // ── Public API ───────────────────────────────────────────────────────────

    /// <summary>
    /// Parses <paramref name="source"/> into a <see cref="DiagramModel"/>.
    /// </summary>
    /// <exception cref="ParseException">Thrown on unrecoverable parse errors.</exception>
    public static DiagramModel Parse(string source)
    {
        ArgumentNullException.ThrowIfNull(source);

        if (TryParse(source, out var model, out var error))
            return model!;

        throw new ParseException(error!);
    }

    /// <summary>
    /// Attempts to parse <paramref name="source"/> into a <see cref="DiagramModel"/>.
    /// </summary>
    /// <returns>
    /// <see langword="true"/> when parsing succeeds; <see langword="false"/> with
    /// <paramref name="error"/> set on failure.
    /// </returns>
    public static bool TryParse(
        string source,
        out DiagramModel? model,
        out ParseError? error)
    {
        ArgumentNullException.ThrowIfNull(source);

        model = null;
        error = null;

        try
        {
            model = ParseCore(source);
            return true;
        }
        catch (ParseException ex)
        {
            error = ex.Error;
            return false;
        }
        catch (LexerException ex)
        {
            error = new ParseError(ex.Message, ex.Line, ex.Column, ex.SourceSnippet);
            return false;
        }
    }

    /// <summary>
    /// Fast diagram-type detection without a full parse.
    /// </summary>
    public static DiagramType DetectType(string source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return DiagramTypeDetector.Detect(source);
    }

    // ── Core pipeline ────────────────────────────────────────────────────────

    private static DiagramModel ParseCore(string source)
    {
        // 1. Strip front matter
        FrontMatter? frontMatter = null;
        string body = source;
        FrontMatterParser.TryParse(source, out frontMatter, out body);

        // 2. Tokenize the diagram body
        var tokens = MermaidLexer.Tokenize(body);

        // 3. Strip comments and extract directives
        DiagramConfig? config = null;
        var meaningful = new List<Token>(tokens.Count);
        foreach (var tok in tokens)
        {
            if (tok.Type == TokenType.Comment) continue;

            if (tok.Type == TokenType.Directive)
            {
                DirectiveParser.TryParse(tok.Value, out config);
                continue;
            }

            meaningful.Add(tok);
        }

        // 4. Detect diagram type
        DiagramType type = DetectTypeFromTokens(meaningful);

        if (type == DiagramType.Unknown)
        {
            throw new ParseException(new ParseError(
                "Unable to detect diagram type — no recognized keyword found.",
                line: 1, column: 1, sourceSnippet: body.Length > 40 ? body[..40] : body));
        }

        // 5. Dispatch to diagram-specific parser
        var diagram = DispatchParse(type, meaningful, body);
        diagram.SourceText  = source;
        diagram.FrontMatter = frontMatter;
        diagram.Config      = config;
        if (frontMatter?.Title != null)
            diagram.Title = frontMatter.Title;

        return diagram;
    }

    private static DiagramType DetectTypeFromTokens(IReadOnlyList<Token> tokens)
    {
        foreach (var tok in tokens)
        {
            if (tok.IsTrivia) continue;
            if (tok.Type == TokenType.Eof) break;

            return tok.Type switch
            {
                TokenType.KwFlowchart          => DiagramType.Flowchart,
                TokenType.KwSequenceDiagram    => DiagramType.SequenceDiagram,
                TokenType.KwClassDiagram       => DiagramType.ClassDiagram,
                TokenType.KwStateDiagram       => DiagramType.StateDiagram,
                TokenType.KwStateDiagramV2     => DiagramType.StateDiagramV2,
                TokenType.KwErDiagram          => DiagramType.ErDiagram,
                TokenType.KwJourney            => DiagramType.UserJourney,
                TokenType.KwGantt              => DiagramType.GanttChart,
                TokenType.KwPie                => DiagramType.PieChart,
                TokenType.KwQuadrantChart      => DiagramType.QuadrantChart,
                TokenType.KwRequirementDiagram => DiagramType.RequirementDiagram,
                TokenType.KwGitGraph           => DiagramType.GitGraph,
                TokenType.KwC4Context          => DiagramType.C4Context,
                TokenType.KwC4Container        => DiagramType.C4Container,
                TokenType.KwC4Component        => DiagramType.C4Component,
                TokenType.KwC4Dynamic          => DiagramType.C4Dynamic,
                TokenType.KwC4Deployment       => DiagramType.C4Deployment,
                TokenType.KwMindmap            => DiagramType.Mindmap,
                TokenType.KwTimeline           => DiagramType.Timeline,
                TokenType.KwZenUml             => DiagramType.ZenUml,
                TokenType.KwSankey             => DiagramType.Sankey,
                TokenType.KwXyChart            => DiagramType.XyChart,
                TokenType.KwBlock              => DiagramType.BlockDiagram,
                TokenType.KwPacket             => DiagramType.PacketDiagram,
                TokenType.KwKanban             => DiagramType.Kanban,
                TokenType.KwArchitecture       => DiagramType.ArchitectureDiagram,
                TokenType.KwRadar              => DiagramType.RadarChart,
                TokenType.KwTreemap            => DiagramType.Treemap,
                _                              => DiagramType.Unknown,
            };
        }
        return DiagramType.Unknown;
    }

    /// <summary>
    /// Routes to the correct diagram-specific parser.
    /// Phase 3 will replace the stub <see cref="UnknownDiagram"/> returns with real parsers.
    /// </summary>
    private static DiagramModel DispatchParse(DiagramType type, IReadOnlyList<Token> tokens, string rawBody)
    {
        // Diagram-specific parsers are registered in Phase 3.
        // For now each returns a typed stub so the dispatch scaffolding is exercised.
        return new UnknownDiagram(type, rawBody);
    }

    // ── Stub ─────────────────────────────────────────────────────────────────

    /// <summary>Temporary stub returned when a diagram-specific parser is not yet implemented.</summary>
    private sealed class UnknownDiagram : DiagramModel
    {
        private readonly DiagramType _type;
        public override DiagramType Type => _type;

        public UnknownDiagram(DiagramType type, string raw)
        {
            _type      = type;
            SourceText = raw;
        }
    }
}
