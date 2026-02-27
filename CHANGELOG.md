# Changelog

All notable changes to MermaidNet are documented here.
This project adheres to [Semantic Versioning](https://semver.org).

## [Unreleased]

## [0.1.0-alpha.1] — 2026-02-27

### Added

#### Core Library (`MermaidNet.Core`)
- Full single-pass lexer (`MermaidLexer`) tokenising all Mermaid syntax constructs
- Diagram-type auto-detection (`DiagramTypeDetector`) from the first non-trivia keyword
- Parsers for 23+ diagram types: Flowchart, Sequence, Class, State (v1/v2), ER, Journey,
  Gantt, Pie, Quadrant, Requirement, GitGraph, C4 (5 variants), Mindmap, Timeline,
  ZenUML, Sankey, XY Chart, Block, Packet, Kanban, Architecture, Radar, Treemap
- YAML front-matter parsing for `title:` and `config:` blocks
- `MermaidParser.Parse` and `MermaidParser.TryParse` public API with structured error output
- Sugiyama-based layout engine (layer assignment → crossing reduction → coordinate assignment)
  supporting TopDown, BottomUp, LeftRight, and RightLeft directions
- Specialised layout engines for all diagram types (GitGraph lanes, Gantt bars, Pie slices, etc.)
- `IRenderContext` abstraction with 15 drawing primitives (rect, line, text, ellipse, arc, etc.)
- Renderers for all 23+ diagram types producing platform-agnostic draw calls
- Five built-in themes: Default, Dark, Forest, Neutral, Base
- `LayoutEngineFactory` and `RendererFactory` with O(1) lookup by `DiagramType`

#### MAUI Rendering (`MermaidNet.Rendering.Maui`)
- `SkiaRenderContext` — `IRenderContext` implementation backed by SkiaSharp `SKCanvas`
- `MermaidSKView` — `SKCanvasView` subclass with `Source`, `Theme`, and `Error` bindable properties
- Automatic re-render on source or theme change
- `MauiAppBuilderExtensions.UseMermaidNet()` for one-line registration

#### Blazor Rendering (`MermaidNet.Rendering.Blazor`)
- `SvgRenderContext` — `IRenderContext` implementation producing an SVG string
- `MermaidView` — Razor component rendering inline SVG with `Source` and `Theme` parameters
- HTML-entity escaping for text content; `<g>` transform groups for Save/Restore
- `BlazorServiceExtensions.AddMermaidNet()` for one-line DI registration

#### Sample Applications
- `MermaidNet.Sample.Maui` — three-tab MAUI app (Gallery / Editor / Themes)
  with 15 embedded `.mmd` diagram files
- `MermaidNet.Sample.Blazor` — three-page Blazor Server app (Gallery / Editor / Themes)
  with live 300 ms debounced editor

#### Testing
- `MermaidNet.Core.Tests` — 113 xUnit tests covering parsers, layout engines, and renderers
- `MermaidNet.Rendering.Blazor.Tests` — 18 xUnit/bunit tests for `SvgRenderContext` and `MermaidView`

#### Infrastructure
- `Directory.Build.props` with version, NuGet metadata, Source Link, and nullable settings
- GitHub Actions CI: build + test on every push; NuGet pack on `development`/tag
- `.editorconfig` and `.gitignore` for consistent formatting across editors
