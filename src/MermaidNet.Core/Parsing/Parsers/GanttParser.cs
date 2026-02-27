using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Gantt;
using MermaidNet.Core.Parsing.Grammar;

namespace MermaidNet.Core.Parsing.Parsers;

/// <summary>Parses <c>gantt</c> diagrams.</summary>
public sealed class GanttParser : IDiagramParser
{
    public DiagramType SupportedType => DiagramType.GanttChart;
    private GanttDiagram _diagram = null!;
    private TokenStream _stream = null!;

    public DiagramModel Parse(TokenStream stream)
    {
        _diagram = new GanttDiagram();
        _stream  = stream;
        _stream.SkipTrivia();
        if (_stream.Current.Type == TokenType.KwGantt) _stream.Consume();

        GanttSection? currentSection = null;

        while (!_stream.IsEnd)
        {
            _stream.SkipTrivia();
            if (_stream.IsEnd) break;

            string line = _stream.ConsumeLine().Trim();
            if (string.IsNullOrWhiteSpace(line)) continue;

            if (line.StartsWith("title", StringComparison.OrdinalIgnoreCase))
            { _diagram.Title = line[5..].Trim(); continue; }

            if (line.StartsWith("dateFormat", StringComparison.OrdinalIgnoreCase))
            { _diagram.DateFormat = line[10..].Trim(); continue; }

            if (line.StartsWith("axisFormat", StringComparison.OrdinalIgnoreCase))
            { _diagram.AxisFormat = line[10..].Trim(); continue; }

            if (line.StartsWith("tickInterval", StringComparison.OrdinalIgnoreCase))
            { _diagram.TickInterval = line[12..].Trim(); continue; }

            if (line.StartsWith("excludes", StringComparison.OrdinalIgnoreCase))
            { if (line.Contains("weekends", StringComparison.OrdinalIgnoreCase)) _diagram.ExcludeWeekends = true; continue; }

            if (line.StartsWith("section", StringComparison.OrdinalIgnoreCase))
            {
                currentSection = new GanttSection { Title = line[7..].Trim() };
                _diagram.Sections.Add(currentSection);
                continue;
            }

            // Task line: description : [status,] [id,] startDate, duration
            if (currentSection == null) { currentSection = new GanttSection(); _diagram.Sections.Add(currentSection); }
            currentSection.Tasks.Add(ParseTask(line));
        }

        return _diagram;
    }

    private static GanttTask ParseTask(string line)
    {
        var task = new GanttTask();
        int colonIdx = line.IndexOf(':');
        if (colonIdx < 0) { task.Description = line; return task; }

        task.Description = line[..colonIdx].Trim();
        string rest      = line[(colonIdx + 1)..].Trim();

        var parts = rest.Split(',', StringSplitOptions.TrimEntries);
        int partIdx = 0;

        // Status qualifiers
        while (partIdx < parts.Length)
        {
            string p = parts[partIdx].Trim().ToLowerInvariant();
            if      (p == "active")    { task.Status = GanttTaskStatus.Active;    partIdx++; }
            else if (p == "done")      { task.Status = GanttTaskStatus.Done;      partIdx++; }
            else if (p == "crit")      { task.Status = GanttTaskStatus.Critical;  partIdx++; }
            else if (p == "milestone") { task.Status = GanttTaskStatus.Milestone; partIdx++; }
            else break;
        }

        // Optional id (starts with a letter, no space, no special chars that look like date)
        if (partIdx < parts.Length && !parts[partIdx].Contains(' ') && !parts[partIdx].Contains('-'))
        { task.Id = parts[partIdx]; partIdx++; }

        if (partIdx < parts.Length) { task.StartRaw    = parts[partIdx++]; }
        if (partIdx < parts.Length) { task.DurationRaw = parts[partIdx]; }

        return task;
    }
}
