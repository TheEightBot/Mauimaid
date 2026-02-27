namespace MermaidNet.Core.Parsing;

/// <summary>
/// Discriminates every token class produced by <see cref="MermaidLexer"/>.
/// </summary>
public enum TokenType
{
    // ── Diagram type keywords ────────────────────────────────────────────────
    /// <summary><c>flowchart</c> / <c>graph</c></summary>
    KwFlowchart,
    /// <summary><c>sequenceDiagram</c></summary>
    KwSequenceDiagram,
    /// <summary><c>classDiagram</c></summary>
    KwClassDiagram,
    /// <summary><c>stateDiagram</c></summary>
    KwStateDiagram,
    /// <summary><c>stateDiagram-v2</c></summary>
    KwStateDiagramV2,
    /// <summary><c>erDiagram</c></summary>
    KwErDiagram,
    /// <summary><c>journey</c></summary>
    KwJourney,
    /// <summary><c>gantt</c></summary>
    KwGantt,
    /// <summary><c>pie</c></summary>
    KwPie,
    /// <summary><c>quadrantChart</c></summary>
    KwQuadrantChart,
    /// <summary><c>requirementDiagram</c></summary>
    KwRequirementDiagram,
    /// <summary><c>gitGraph</c></summary>
    KwGitGraph,
    /// <summary><c>C4Context</c></summary>
    KwC4Context,
    /// <summary><c>C4Container</c></summary>
    KwC4Container,
    /// <summary><c>C4Component</c></summary>
    KwC4Component,
    /// <summary><c>C4Dynamic</c></summary>
    KwC4Dynamic,
    /// <summary><c>C4Deployment</c></summary>
    KwC4Deployment,
    /// <summary><c>mindmap</c></summary>
    KwMindmap,
    /// <summary><c>timeline</c></summary>
    KwTimeline,
    /// <summary><c>zenuml</c></summary>
    KwZenUml,
    /// <summary><c>sankey-beta</c></summary>
    KwSankey,
    /// <summary><c>xychart-beta</c></summary>
    KwXyChart,
    /// <summary><c>block-beta</c></summary>
    KwBlock,
    /// <summary><c>packet-beta</c></summary>
    KwPacket,
    /// <summary><c>kanban</c></summary>
    KwKanban,
    /// <summary><c>architecture-beta</c></summary>
    KwArchitecture,
    /// <summary><c>radar-beta</c></summary>
    KwRadar,
    /// <summary><c>treemap-beta</c></summary>
    KwTreemap,

    // ── Identifiers & literals ───────────────────────────────────────────────
    /// <summary>Alphanumeric identifier (word character run).</summary>
    Identifier,
    /// <summary>Double-quoted string literal.</summary>
    QuotedString,
    /// <summary>Numeric literal (integer or decimal).</summary>
    Number,

    // ── Punctuation ──────────────────────────────────────────────────────────
    Colon,
    Semicolon,
    Comma,
    Equals,
    Pipe,
    At,
    Hash,
    Dot,
    Ampersand,
    Slash,
    Backslash,
    Tilde,
    Plus,
    Minus,
    Star,
    ExclamationMark,
    QuestionMark,

    // ── Brackets ────────────────────────────────────────────────────────────
    OpenParen,
    CloseParen,
    OpenBracket,
    CloseBracket,
    OpenBrace,
    CloseBrace,
    OpenAngle,
    CloseAngle,
    OpenDoubleParens,
    CloseDoubleParens,
    OpenDoubleBrace,
    CloseDoubleBrace,
    OpenDoubleBracket,
    CloseDoubleBracket,
    OpenTripleParens,
    CloseTripleParens,

    // ── Arrows ──────────────────────────────────────────────────────────────
    /// <summary>Standard arrow: <c>--&gt;</c></summary>
    Arrow,
    /// <summary>Open arrow: <c>--&gt;</c> without fill</summary>
    OpenArrow,
    /// <summary>Dotted arrow: <c>-.-&gt;</c></summary>
    DotArrow,
    /// <summary>Thick arrow: <c>==&gt;</c></summary>
    ThickArrow,
    /// <summary>Circle edge: <c>--o</c></summary>
    CircleEdge,
    /// <summary>Cross edge: <c>--x</c></summary>
    CrossEdge,
    /// <summary>Bidirectional: <c>&lt;--&gt;</c></summary>
    BidirectionalArrow,
    /// <summary>Plain line: <c>---</c></summary>
    Line,
    /// <summary>Dotted line: <c>-.-</c></summary>
    DotLine,
    /// <summary>Thick line: <c>===</c></summary>
    ThickLine,
    /// <summary>Invisible edge: <c>~~~</c></summary>
    InvisibleEdge,

    // ── Structure tokens ────────────────────────────────────────────────────
    Newline,
    Indent,
    Dedent,
    Whitespace,

    // ── Special blocks ──────────────────────────────────────────────────────
    /// <summary>A <c>%%</c> comment line (content stripped, token preserved for position tracking).</summary>
    Comment,
    /// <summary><c>---</c> front-matter fence.</summary>
    FrontMatterFence,
    /// <summary>Content inside a front-matter block.</summary>
    FrontMatterContent,
    /// <summary>An <c>%%{…}%%</c> init/config directive token.</summary>
    Directive,

    /// <summary>End-of-file sentinel.</summary>
    Eof,
}
