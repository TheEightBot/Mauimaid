using MermaidNet.Core.Models;
using MermaidNet.Core.Parsing.Grammar;
using MermaidNet.Core.Parsing.Parsers;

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

    // ── Parser registry ──────────────────────────────────────────────────────

    /// <summary>
    /// Registry of all diagram-specific parsers, keyed by <see cref="DiagramType"/>.
    /// C4 variants all map to a <see cref="C4DiagramParser"/> parameterised with the correct type.
    /// StateDiagramV2 reuses <see cref="StateDiagramParser"/> (which sets <c>IsV2 = true</c>).
    /// </summary>
    private static readonly IReadOnlyDictionary<DiagramType, IDiagramParser> _parsers =
        BuildRegistry();

    private static Dictionary<DiagramType, IDiagramParser> BuildRegistry()
    {
        var list = new IDiagramParser[]
        {
            new FlowchartParser(),
            new SequenceDiagramParser(),
            new ClassDiagramParser(),
            new StateDiagramParser(),                              // DiagramType.StateDiagram
            new ErDiagramParser(),
            new JourneyParser(),
            new GanttParser(),
            new PieParser(),
            new QuadrantParser(),
            new RequirementDiagramParser(),
            new GitGraphParser(),
            new C4DiagramParser(DiagramType.C4Context),
            new C4DiagramParser(DiagramType.C4Container),
            new C4DiagramParser(DiagramType.C4Component),
            new C4DiagramParser(DiagramType.C4Dynamic),
            new C4DiagramParser(DiagramType.C4Deployment),
            new MindmapParser(),
            new TimelineParser(),
            new ZenUmlParser(),
            new SankeyParser(),
            new XyChartParser(),
            new BlockDiagramParser(),
            new PacketParser(),
            new KanbanParser(),
            new ArchitectureParser(),
            new RadarParser(),
            new TreemapParser(),
        };

        var dict = new Dictionary<DiagramType, IDiagramParser>(list.Length + 1);
        foreach (var p in list)
            dict[p.SupportedType] = p;

        // StateDiagramV2 uses a dedicated parser instance that sets IsV2 = true
        dict[DiagramType.StateDiagramV2] = new StateDiagramParser(isV2: true);

        return dict;
    }

    /// <summary>
    /// Routes to the correct diagram-specific parser.
    /// </summary>
    private static DiagramModel DispatchParse(DiagramType type, IReadOnlyList<Token> tokens, string rawBody)
    {
        if (_parsers.TryGetValue(type, out var parser))
        {
            var stream = new TokenStream(tokens);
            return parser.Parse(stream);
        }

        // Fallback for any unregistered type (should not normally be reached).
        return new UnknownDiagram(type, rawBody);
    }

    // ── Fallback stub ────────────────────────────────────────────────────────

    /// <summary>Fallback model for diagram types with no registered parser.</summary>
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
