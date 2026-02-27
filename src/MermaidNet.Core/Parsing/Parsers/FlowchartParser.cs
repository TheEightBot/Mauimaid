using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Flowchart;
using MermaidNet.Core.Parsing.Grammar;
using MermaidNet.Core.Rendering;

namespace MermaidNet.Core.Parsing.Parsers;

/// <summary>
/// Parses <c>flowchart</c> / <c>graph</c> diagrams.
/// </summary>
public sealed class FlowchartParser : IDiagramParser
{
    /// <inheritdoc/>
    public DiagramType SupportedType => DiagramType.Flowchart;

    private FlowchartDiagram _diagram = null!;
    private TokenStream _stream = null!;
    private int _linkIndex;

    /// <inheritdoc/>
    public DiagramModel Parse(TokenStream stream)
    {
        _diagram   = new FlowchartDiagram();
        _stream    = stream;
        _linkIndex = 0;

        // Consume the diagram keyword (flowchart / graph)
        stream.SkipTrivia();
        if (stream.Current.Type is TokenType.KwFlowchart)
            stream.Consume();

        // Direction (TD, LR, BT, RL, TB)
        stream.SkipWhitespace();
        _diagram.Direction = ParseDirection();

        // Parse body lines
        ParseBody();

        return _diagram;
    }

    private FlowchartDirection ParseDirection()
    {
        if (stream is not null && _stream.Current.Type == TokenType.Identifier)
        {
            string dir = _stream.Consume().Value.ToUpperInvariant();
            return dir switch
            {
                "TD" or "TB" => FlowchartDirection.TopDown,
                "BT"         => FlowchartDirection.BottomUp,
                "LR"         => FlowchartDirection.LeftRight,
                "RL"         => FlowchartDirection.RightLeft,
                _            => FlowchartDirection.TopDown,
            };
        }
        return FlowchartDirection.TopDown;
    }

    private void ParseBody()
    {
        while (!_stream.IsEnd)
        {
            _stream.SkipTrivia();
            if (_stream.IsEnd) break;

            var tok = _stream.Current;

            // subgraph keyword
            if (tok.Type == TokenType.Identifier && tok.Value.Equals("subgraph", StringComparison.OrdinalIgnoreCase))
            {
                ParseSubgraph(parentId: null);
                continue;
            }

            // end keyword — exit current scope
            if (tok.Type == TokenType.Identifier && tok.Value.Equals("end", StringComparison.OrdinalIgnoreCase))
            {
                _stream.Consume();
                break;
            }

            // classDef keyword
            if (tok.Type == TokenType.Identifier && tok.Value.Equals("classDef", StringComparison.OrdinalIgnoreCase))
            {
                ParseClassDef();
                continue;
            }

            // class keyword (assign CSS class)
            if (tok.Type == TokenType.Identifier && tok.Value.Equals("class", StringComparison.OrdinalIgnoreCase))
            {
                ParseClassAssignment();
                continue;
            }

            // style keyword
            if (tok.Type == TokenType.Identifier && tok.Value.Equals("style", StringComparison.OrdinalIgnoreCase))
            {
                // Skip style declarations for now (Phase 5 theming)
                _stream.ConsumeLine();
                continue;
            }

            // linkStyle
            if (tok.Type == TokenType.Identifier && tok.Value.Equals("linkStyle", StringComparison.OrdinalIgnoreCase))
            {
                _stream.ConsumeLine();
                continue;
            }

            // click
            if (tok.Type == TokenType.Identifier && tok.Value.Equals("click", StringComparison.OrdinalIgnoreCase))
            {
                _stream.ConsumeLine();
                continue;
            }

            // Otherwise, try to parse a node/edge statement
            ParseStatement();
        }
    }

    private void ParseStatement()
    {
        // Read node id
        string nodeId = ReadNodeId();
        if (string.IsNullOrEmpty(nodeId)) { _stream.ConsumeLine(); return; }

        EnsureNode(nodeId);

        _stream.SkipWhitespace();

        // Check for node shape definition
        if (IsShapeOpener(_stream.Current.Type))
        {
            var node = _diagram.Nodes[nodeId];
            node.Shape = CommonGrammar.DetectNodeShape(_stream);
            node.Label = ReadShapeContent();
        }

        _stream.SkipWhitespace();

        // Check for edge
        if (IsEdgeToken(_stream.Current.Type))
        {
            ParseEdge(nodeId);
        }
        else
        {
            // Just a node declaration, skip rest of line
            SkipToLineEnd();
        }
    }

    private void ParseEdge(string sourceId)
    {
        // Consume the arrow token(s)
        var arrowToken = _stream.Consume();
        StrokeKind strokeKind = arrowToken.Type switch
        {
            TokenType.DotArrow  => StrokeKind.Dashed,
            TokenType.ThickArrow => StrokeKind.Thick,
            TokenType.InvisibleEdge => StrokeKind.Invisible,
            _ => StrokeKind.Solid,
        };

        ArrowHeadType targetArrow = arrowToken.Type switch
        {
            TokenType.CircleEdge => ArrowHeadType.Circle,
            TokenType.CrossEdge  => ArrowHeadType.Cross,
            TokenType.BidirectionalArrow => ArrowHeadType.Arrow,
            TokenType.Line or TokenType.DotLine or TokenType.ThickLine => ArrowHeadType.None,
            _ => ArrowHeadType.Arrow,
        };

        ArrowHeadType sourceArrow = arrowToken.Type == TokenType.BidirectionalArrow
            ? ArrowHeadType.Arrow : ArrowHeadType.None;

        // Optional label between pipes: -->|label|
        string? label = null;
        _stream.SkipWhitespace();
        if (_stream.Current.Type == TokenType.Pipe)
        {
            _stream.Consume(); // |
            var sb = new System.Text.StringBuilder();
            while (!_stream.IsEnd && _stream.Current.Type != TokenType.Pipe && _stream.Current.Type != TokenType.Newline)
                sb.Append(_stream.Consume().Value);
            if (_stream.Current.Type == TokenType.Pipe) _stream.Consume();
            label = sb.ToString().Trim();
        }

        _stream.SkipWhitespace();

        // Target node
        string targetId = ReadNodeId();
        if (string.IsNullOrEmpty(targetId)) return;

        EnsureNode(targetId);

        // Check if target has shape definition
        _stream.SkipWhitespace();
        if (IsShapeOpener(_stream.Current.Type))
        {
            var targetNode = _diagram.Nodes[targetId];
            targetNode.Shape = CommonGrammar.DetectNodeShape(_stream);
            targetNode.Label = ReadShapeContent();
        }

        var edge = new FlowchartEdge
        {
            SourceId    = sourceId,
            TargetId    = targetId,
            Label       = label,
            StrokeKind  = strokeKind,
            SourceArrow = sourceArrow,
            TargetArrow = targetArrow,
            LinkIndex   = _linkIndex++,
        };
        _diagram.Edges.Add(edge);

        SkipToLineEnd();
    }

    private void ParseSubgraph(string? parentId)
    {
        _stream.Consume(); // "subgraph"
        _stream.SkipWhitespace();

        string sgId    = ReadNodeId();
        string? sgLabel = null;

        _stream.SkipWhitespace();
        if (_stream.Current.Type == TokenType.OpenBracket)
        {
            _stream.Consume(); // [
            var sb = new System.Text.StringBuilder();
            while (!_stream.IsEnd && _stream.Current.Type != TokenType.CloseBracket && _stream.Current.Type != TokenType.Newline)
                sb.Append(_stream.Consume().Value);
            if (_stream.Current.Type == TokenType.CloseBracket) _stream.Consume();
            sgLabel = sb.ToString().Trim();
        }

        SkipToLineEnd();

        var sg = new FlowchartSubgraph { Id = sgId, Label = sgLabel ?? sgId };
        _diagram.Subgraphs[sgId] = sg;

        if (parentId != null && _diagram.Subgraphs.TryGetValue(parentId, out var parent))
            parent.ChildSubgraphIds.Add(sgId);

        ParseBody(); // recursively parse until "end"
    }

    private void ParseClassDef()
    {
        _stream.Consume(); // classDef
        _stream.SkipWhitespace();
        // Skip for now — styling in Phase 6
        _stream.ConsumeLine();
    }

    private void ParseClassAssignment()
    {
        _stream.Consume(); // class
        _stream.SkipWhitespace();
        // Parse: class nodeId1,nodeId2 className
        _stream.ConsumeLine();
    }

    // ── Helpers ──────────────────────────────────────────────────────────────

    private string ReadNodeId()
    {
        _stream.SkipWhitespace();
        var tok = _stream.Current;
        if (tok.Type is TokenType.Identifier or TokenType.QuotedString || IsKeyword(tok.Type))
            return _stream.Consume().Value;
        return string.Empty;
    }

    private string ReadShapeContent()
    {
        // Opening bracket already detected — consume until matching close
        _stream.Consume(); // opening bracket/paren/brace
        var sb = new System.Text.StringBuilder();
        int depth = 1;
        while (!_stream.IsEnd && depth > 0)
        {
            var tok = _stream.Consume();
            if (IsShapeOpener(tok.Type)) depth++;
            else if (IsShapeCloser(tok.Type)) { depth--; if (depth == 0) break; }
            sb.Append(tok.Value);
        }
        return sb.ToString().Trim();
    }

    private void EnsureNode(string id)
    {
        if (!_diagram.Nodes.ContainsKey(id))
            _diagram.Nodes[id] = new FlowchartNode { Id = id, Label = id };
    }

    private void SkipToLineEnd()
    {
        while (!_stream.IsEnd && _stream.Current.Type is not (TokenType.Newline or TokenType.Eof))
            _stream.Consume();
    }

    private static bool IsShapeOpener(TokenType t) =>
        t is TokenType.OpenBracket or TokenType.OpenParen or TokenType.OpenBrace
         or TokenType.OpenDoubleParens or TokenType.OpenTripleParens
         or TokenType.OpenDoubleBrace or TokenType.OpenDoubleBracket;

    private static bool IsShapeCloser(TokenType t) =>
        t is TokenType.CloseBracket or TokenType.CloseParen or TokenType.CloseBrace
         or TokenType.CloseDoubleParens or TokenType.CloseTripleParens
         or TokenType.CloseDoubleBrace or TokenType.CloseDoubleBracket;

    private static bool IsEdgeToken(TokenType t) =>
        t is TokenType.Arrow or TokenType.OpenArrow or TokenType.DotArrow
         or TokenType.ThickArrow or TokenType.CircleEdge or TokenType.CrossEdge
         or TokenType.BidirectionalArrow or TokenType.Line or TokenType.DotLine
         or TokenType.ThickLine or TokenType.InvisibleEdge;

    private static bool IsKeyword(TokenType t) =>
        t is >= TokenType.KwFlowchart and <= TokenType.KwTreemap;

    // Needed because the field _stream is set in Parse() before ParseDirection()
    private TokenStream stream => _stream;
}
