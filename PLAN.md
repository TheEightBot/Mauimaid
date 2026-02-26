# MermaidNet — Comprehensive Implementation Plan

A cross-platform .NET library for rendering Mermaid diagrams natively:
- **SkiaSharp** rendering for .NET MAUI (Android, iOS, Mac Catalyst, Windows)
- **SVG / JS Canvas** rendering for .NET Blazor (Server & WASM)
- All parsing, layout, and styling done in a platform-agnostic core

**Architecture at a glance:**
```
MermaidNet.Core          (net8.0)  — parsing, AST, layout, abstract rendering
MermaidNet.Rendering.Maui   (net8.0-android/ios/maccatalyst/windows) — SkiaSharp last-mile
MermaidNet.Rendering.Blazor (net8.0, RCL)           — SVG string builder last-mile
MermaidNet.Sample.Maui      sample MAUI app
MermaidNet.Sample.Blazor    sample Blazor Web App
```

Each phase ends with a **git commit** to the feature branch before moving on.

---

## Phase 0 — Repository & Solution Setup
> **Goal:** Clean repo with correct branch strategy, solution structure, and shared build config.
> **Status: ✅ Complete**

### 0.1 Git Repository
- [x] Create new git repository (e.g. `mermaidnet`)
- [x] Create `development` branch from `main`/`master`
- [x] Create `feature/phase-0-solution-setup` branch from `development`
- [x] Add `.gitignore` (Visual Studio + .NET + JetBrains + macOS/Windows/Linux system files)
- [x] Add `.editorconfig` with consistent C# and XAML formatting rules
- [x] Add `LICENSE` file (MIT recommended)
- [x] Add top-level `README.md` with project overview and build instructions

### 0.2 Solution & Directory Structure
- [x] Create `MermaidNet.sln` at solution root (note: created as `MermaidNet.slnx` format)
- [x] Create directory structure:
  ```
  /src
    /MermaidNet.Core
    /MermaidNet.Rendering.Maui
    /MermaidNet.Rendering.Blazor
  /samples
    /MermaidNet.Sample.Maui
    /MermaidNet.Sample.Blazor
  /tests
    /MermaidNet.Core.Tests
    /MermaidNet.Rendering.Maui.Tests
    /MermaidNet.Rendering.Blazor.Tests
  /docs
  ```

### 0.3 Shared Build Configuration
- [x] Create `Directory.Build.props` at solution root with:
  - Shared `<Version>0.1.0-alpha.1</Version>`
  - `<Authors>`, `<Company>`, `<Copyright>`
  - `<PackageLicenseExpression>MIT</PackageLicenseExpression>`
  - `<RepositoryUrl>` and `<RepositoryType>git</RepositoryType>`
  - `<PublishRepositoryUrl>true</PublishRepositoryUrl>`
  - `<EmbedUntrackedSources>true</EmbedUntrackedSources>`
  - `<IncludeSymbols>true</IncludeSymbols>` + `<SymbolPackageFormat>snupkg</SymbolPackageFormat>`
  - `<Deterministic>true</Deterministic>`
  - `<Nullable>enable</Nullable>` + `<LangVersion>latest</LangVersion>` + `<ImplicitUsings>enable</ImplicitUsings>`
  - `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>`
  - Reference `Microsoft.SourceLink.GitHub` v8+
- [ ] Create `Directory.Build.targets` (optional, for shared post-build steps)
- [x] Create `Directory.Packages.props` for Central Package Management (CPM) — pin all NuGet versions

### 0.4 CI/CD Skeleton
- [x] Create `.github/workflows/ci.yml` with:
  - Trigger on push to `development` and all `feature/*` branches
  - Steps: checkout → setup .NET 8 → restore → build → test
  - `ContinuousIntegrationBuild=true` MSBuild property

### 0.5 Phase 0 Commit
- [ ] Commit all scaffolding to `feature/phase-0-solution-setup`
- [ ] Open PR into `development` and merge
- [ ] **Git commit:** `feat: initial solution scaffolding and build configuration`

---

## Phase 1 — Core Library: Foundation Types & Abstractions
> **Goal:** Create `MermaidNet.Core` project with all platform-agnostic types: models, rendering contracts, layout contracts, and common primitives.

### 1.1 Project Setup
- [ ] Create `MermaidNet.Core.csproj` targeting `netstandard2.0;net8.0`
  - `<PackageId>MermaidNet.Core</PackageId>`
  - `<Description>Platform-agnostic Mermaid DSL parser, layout engine, and rendering contracts for .NET</Description>`
  - `<PackageTags>mermaid;diagram;flowchart;sequence;parser;layout;skiasharp;blazor</PackageTags>`
- [ ] Add to `MermaidNet.sln`

### 1.2 Common Primitive Types (`MermaidNet.Core/Common/`)
- [ ] `MermaidColor.cs` — platform-agnostic RGBA color struct (R/G/B/A as `float 0..1`), static named presets
- [ ] `MermaidPoint.cs` — `float X, Y` point struct
- [ ] `MermaidRect.cs` — `float X, Y, Width, Height` rectangle struct, `Contains()`, `Intersects()`
- [ ] `MermaidSize.cs` — `float Width, Height`
- [ ] `ThemeVariables.cs` — dictionary of CSS-variable-like theme tokens (primaryColor, lineColor, textColor, etc.)
- [ ] `MermaidTheme.cs` — enum: `Default`, `Dark`, `Forest`, `Neutral`, `Base`
- [ ] `ThemeManager.cs` — static factory returning `ThemeVariables` for each `MermaidTheme`

### 1.3 Diagram Type Enumeration (`MermaidNet.Core/Models/`)
- [ ] `DiagramType.cs` enum covering all 23 supported types:
  - `Flowchart` (keywords: `flowchart`, `graph`)
  - `SequenceDiagram` (keyword: `sequenceDiagram`)
  - `ClassDiagram` (keyword: `classDiagram`)
  - `StateDiagram` (keyword: `stateDiagram`)
  - `StateDiagramV2` (keyword: `stateDiagram-v2`)
  - `ErDiagram` (keyword: `erDiagram`)
  - `UserJourney` (keyword: `journey`)
  - `GanttChart` (keyword: `gantt`)
  - `PieChart` (keyword: `pie`)
  - `QuadrantChart` (keyword: `quadrantChart`)
  - `RequirementDiagram` (keyword: `requirementDiagram`)
  - `GitGraph` (keyword: `gitgraph`)
  - `C4Context` (keyword: `C4Context`)
  - `C4Container` (keyword: `C4Container`)
  - `C4Component` (keyword: `C4Component`)
  - `C4Dynamic` (keyword: `C4Dynamic`)
  - `C4Deployment` (keyword: `C4Deployment`)
  - `Mindmap` (keyword: `mindmap`)
  - `Timeline` (keyword: `timeline`)
  - `ZenUml` (keyword: `zenuml`)
  - `Sankey` (keyword: `sankey`)
  - `XyChart` (keyword: `xychart`)
  - `BlockDiagram` (keyword: `block`)
  - `PacketDiagram` (keyword: `packet`)
  - `Kanban` (keyword: `kanban`)
  - `ArchitectureDiagram` (keyword: `architecture-beta`)
  - `RadarChart` (keyword: `radar-beta`)
  - `Treemap` (keyword: `treemap-beta`)
  - `Unknown` (fallback)

### 1.4 AST / Diagram Model Base Types (`MermaidNet.Core/Models/`)
- [ ] `DiagramModel.cs` — abstract base: `DiagramType Type`, `string RawSource`, `FrontMatter? FrontMatter`, `DiagramConfig? Config`
- [ ] `FrontMatter.cs` — parsed YAML/JSON front matter from `---` block
- [ ] `DiagramConfig.cs` — merged diagram-level config (theme, look, layout direction)
- [ ] `NodeModel.cs` — `string Id`, `string? Label`, `NodeShape Shape`, `NodeStyle Style`
- [ ] `NodeShape.cs` — enum: `Rectangle`, `RoundedRectangle`, `Stadium`, `Subroutine`, `Cylinder`, `Circle`, `Asymmetric`, `Rhombus`, `Hexagon`, `Parallelogram`, `Trapezoid`, `DoubleCircle`, `Custom`
- [ ] `NodeStyle.cs` — fill, stroke, text color, font, CSS class overrides
- [ ] `EdgeModel.cs` — `string FromId`, `string ToId`, `string? Label`, `EdgeType Type`, `EdgeStyle Style`
- [ ] `EdgeType.cs` — enum: `Arrow`, `OpenArrow`, `DotArrow`, `Cross`, `CircleEdge`, `Bidirectional`, `Line`, `DottedLine`, `ThickLine`, `Invisible`
- [ ] `EdgeStyle.cs` — stroke color, width, dash pattern

### 1.5 Diagram-Specific Model Types (`MermaidNet.Core/Models/`)
- [ ] `FlowchartModel.cs` — nodes, edges, subgraphs, direction, `classDef` map, `click` handlers
- [ ] `SequenceDiagramModel.cs` — participants, messages, loops, alt/opt/par/critical/break blocks, notes, activations
- [ ] `ClassDiagramModel.cs` — classes (name, members, methods), relationships (inheritance, composition, aggregation, etc.), namespace groupings
- [ ] `StateDiagramModel.cs` — states, transitions, composite states, fork/join/choice nodes, notes, direction
- [ ] `ErDiagramModel.cs` — entities, attributes (type, key), relationships (cardinality)
- [ ] `UserJourneyModel.cs` — title, sections, tasks (name, score, actors list)
- [ ] `GanttModel.cs` — title, dateFormat, axisFormat, sections, tasks (id, description, date ranges, status, dependencies)
- [ ] `PieModel.cs` — title, `showData` flag, data slices (label, value)
- [ ] `QuadrantModel.cs` — axes labels, quadrant labels, data points
- [ ] `RequirementModel.cs` — requirements (id, name, text, risk, verifyMethod), elements, relationships (contains, copies, derives, extends, refines, traces, verifies)
- [ ] `GitGraphModel.cs` — commits, branches, merges, cherry-picks, tags, direction
- [ ] `C4Model.cs` — persons, systems, containers, components, relationships, boundaries, direction
- [ ] `MindmapModel.cs` — root node, hierarchical children (depth via indentation), shapes, icons
- [ ] `TimelineModel.cs` — title, time periods, events per period, sections
- [ ] `ZenUmlModel.cs` — participants, messages, groups
- [ ] `SankeyModel.cs` — CSV data (source, target, value) rows
- [ ] `XyChartModel.cs` — title, x-axis (categories or range), y-axis (range), series (line/bar) with data arrays
- [ ] `BlockDiagramModel.cs` — blocks, columns, connections, groups
- [ ] `PacketModel.cs` — bit-field rows (start bit, end bit, label)
- [ ] `KanbanModel.cs` — columns (id, title), tasks per column (id, label, assigned, ticket, priority)
- [ ] `ArchitectureModel.cs` — services, groups/boundaries, edges (with icons), junctions
- [ ] `RadarModel.cs` — axes labels, data series with values per axis
- [ ] `TreemapModel.cs` — root node with hierarchical children each having a value

### 1.6 Rendering Abstractions (`MermaidNet.Core/Rendering/`)
- [ ] `IRenderContext.cs` — core drawing interface:
  - `float Width { get; }` / `float Height { get; }`
  - `void DrawLine(float x1, float y1, float x2, float y2, StrokeStyle style)`
  - `void DrawRect(MermaidRect rect, FillStyle? fill, StrokeStyle? stroke)`
  - `void DrawRoundedRect(MermaidRect rect, float radius, FillStyle? fill, StrokeStyle? stroke)`
  - `void DrawEllipse(MermaidRect bounds, FillStyle? fill, StrokeStyle? stroke)`
  - `void DrawPolygon(MermaidPoint[] points, FillStyle? fill, StrokeStyle? stroke)`
  - `void DrawPath(string svgPathData, FillStyle? fill, StrokeStyle? stroke)`
  - `void DrawBezierCurve(MermaidPoint from, MermaidPoint cp1, MermaidPoint cp2, MermaidPoint to, StrokeStyle stroke)`
  - `void DrawText(string text, MermaidPoint position, TextStyle style, TextAnchor anchor = TextAnchor.Start)`
  - `MermaidSize MeasureText(string text, TextStyle style)`
  - `void DrawArrow(MermaidPoint from, MermaidPoint to, ArrowHeadType head, StrokeStyle stroke)`
  - `void PushTransform(float tx, float ty, float scale = 1f, float rotateDeg = 0f)`
  - `void PopTransform()`
  - `void PushClip(MermaidRect clipRect)`
  - `void PopClip()`
- [ ] `StrokeStyle.cs` — color, width, dash array, cap, join
- [ ] `FillStyle.cs` — color (or gradient descriptor)
- [ ] `TextStyle.cs` — font family, size, weight, color, italic flag
- [ ] `TextAnchor.cs` — enum: `Start`, `Middle`, `End`
- [ ] `ArrowHeadType.cs` — enum: `None`, `Open`, `Filled`, `Circle`, `Cross`, `Dot`
- [ ] `IDiagramRenderer.cs` — `void Render(DiagramModel model, IRenderContext ctx, RenderOptions options)`
- [ ] `RenderOptions.cs` — width, height, padding, theme, scale, background color

### 1.7 Layout Abstractions (`MermaidNet.Core/Layout/`)
- [ ] `ILayoutEngine.cs` — `DiagramLayout ComputeLayout(DiagramModel model, LayoutOptions options)`
- [ ] `LayoutOptions.cs` — node width/height hints, horizontal/vertical spacing, direction, padding
- [ ] `DiagramLayout.cs` — `IReadOnlyDictionary<string, NodeLayout> Nodes`, `IReadOnlyList<EdgeLayout> Edges`, `float TotalWidth`, `float TotalHeight`
- [ ] `NodeLayout.cs` — `string Id`, `MermaidRect Bounds`, `MermaidPoint LabelCenter`
- [ ] `EdgeLayout.cs` — `string FromId`, `string ToId`, `IReadOnlyList<MermaidPoint> Points`, `MermaidPoint? LabelPoint`

### 1.8 Phase 1 Commit
- [ ] All types compile with no warnings
- [ ] Add XML `<summary>` doc comments on all public types
- [ ] Commit to feature branch
- [ ] **Git commit:** `feat(core): foundation types, models, rendering/layout abstractions`

---

## Phase 2 — Core Library: Lexer & Parser Infrastructure
> **Goal:** Build the tokenizer and parser dispatch infrastructure. Establish parser patterns used by all 23 diagram type parsers.

### 2.1 Parser Dependencies
- [ ] Add `Pidgin` NuGet package (v3.x) to `MermaidNet.Core` for parser combinator support
- [ ] Document the choice in `docs/architecture-decisions.md`

### 2.2 Tokenizer / Lexer (`MermaidNet.Core/Parsing/`)
- [ ] `MermaidLexer.cs` — converts raw string into `IReadOnlyList<Token>`
- [ ] `TokenType.cs` — enum covering all token classes:
  - `DiagramKeyword` (flowchart, graph, sequenceDiagram, classDiagram, …all 28 keywords)
  - `Identifier`, `QuotedString`, `Number`, `Colon`, `Arrow`, `DottedArrow`, `ThickArrow`
  - `OpenBracket`, `CloseBracket`, `OpenParen`, `CloseParen`, `OpenBrace`, `CloseBrace`
  - `OpenAngle`, `CloseAngle`, `Pipe`, `Semicolon`, `Comma`, `Equals`, `At`, `Hash`
  - `Newline`, `Indent`, `Dedent`
  - `Comment` (lines starting with `%%`), `FrontMatterStart`/`FrontMatterEnd` (`---`)
  - `Directive` (`%%{init: ...}%%`)
  - `Whitespace` (skipped), `EOF`
- [ ] `Token.cs` — `TokenType Type`, `string Value`, `int Line`, `int Column`
- [ ] `LexerException.cs` — with line/column info
- [ ] Lexer unit tests: all token types recognized correctly

### 2.3 Parser Entry Point & Dispatch (`MermaidNet.Core/Parsing/`)
- [ ] `MermaidParser.cs` — public entry point:
  - `static DiagramModel Parse(string source)`
  - `static bool TryParse(string source, out DiagramModel? model, out ParseError? error)`
  - `static DiagramType DetectType(string source)` — fast detection from first non-whitespace line
- [ ] `DiagramTypeDetector.cs` — maps first keyword to `DiagramType` enum
- [ ] `ParseError.cs` — message, line, column, snippet of offending text
- [ ] `ParseException.cs` — thrown by `Parse()`, wraps `ParseError`
- [ ] `FrontMatterParser.cs` — extracts and parses `---` YAML/JSON front matter block
- [ ] `DirectiveParser.cs` — parses `%%{init: {...}}%%` configuration directives
- [ ] `CommentStripper.cs` — removes `%%` single-line comments from token stream
- [ ] Integration test: `DetectType` correctly identifies all 28 keywords

### 2.4 Shared Grammar Utilities (`MermaidNet.Core/Parsing/Grammar/`)
- [ ] `CommonGrammar.cs` — reusable Pidgin parsers:
  - `Identifier` — alphanumeric + underscore + hyphen
  - `QuotedLabel` — `"..."` with escape handling
  - `NodeLabel` — any text inside `[...]`, `(...)`, `{...}`, etc.
  - `Whitespace` / `InlineWhitespace` / `Newline`
  - `CommaList<T>` — comma-separated parser
  - `LineEnd` — optional whitespace + newline or EOF
  - `CssClass` — `.className` identifiers
  - `HexColor` — `#rrggbb` / `#rgb`
- [ ] `NodeShapeGrammar.cs` — parsers for all node bracket styles:
  - `[text]` → Rectangle
  - `(text)` → Stadium / Rounded
  - `((text))` → Circle
  - `([text])` → Cylinder
  - `{text}` → Rhombus
  - `{{text}}` → Hexagon
  - `>text]` → Asymmetric
  - `[/text/]`, `[/text\]`, `[\text\]`, `[\text/]` → Parallelogram/Trapezoid variants
  - `[[text]]` → Subroutine
  - `[||text||]` → special forms
- [ ] `EdgeGrammar.cs` — parsers for all edge types:
  - `-->`, `-->`  → Arrow
  - `---`, `---`  → Line
  - `-.->`, `-.->` → DottedArrow
  - `===>`, `==>` → ThickArrow
  - `--o`, `-->o` → CircleEdge
  - `--x`, `-->x` → CrossEdge
  - `<-->`, `<-.->` → Bidirectional variants
  - `~~~` → Invisible edge
  - Labels: `-- text -->`, `-->|text|`
- [ ] Unit tests for all shape and edge grammar parsers

### 2.5 Phase 2 Commit
- [ ] Lexer + parser dispatch compiles and passes all unit tests
- [ ] **Git commit:** `feat(core): lexer, parser dispatch, and shared grammar utilities`

---

## Phase 3 — Core Library: All 23 Diagram Parsers
> **Goal:** Implement a complete, tested parser for every supported Mermaid diagram type. Each parser converts tokens into its corresponding `DiagramModel` subtype.

### 3.1 Tier 1 — High-Priority Stable Diagrams
- [ ] **`FlowchartParser.cs`**
  - `flowchart`/`graph` + direction (TD, LR, BT, RL, TB)
  - Nodes with all shape variants
  - All edge types and optional labels
  - Subgraph blocks (`subgraph ... end`)
  - `classDef` / `class` / `style` declarations
  - `click` event declarations
  - `linkStyle` declarations
  - Nested subgraphs
- [ ] **`SequenceDiagramParser.cs`**
  - `participant`/`actor` declarations (with aliases, shapes)
  - `create`/`destroy` participant directives
  - Message types: `->`, `-->`, `->>`, `-->>`, `-x`, `--x`, `-)`
  - `activate`/`deactivate`
  - `loop ... end`, `alt ... else ... end`, `opt ... end`
  - `par ... and ... end`, `critical ... option ... end`, `break ... end`
  - `note left of`, `note right of`, `note over`
  - `autonumber`, `title`, `box` groupings
  - `rect` color blocks
- [ ] **`ClassDiagramParser.cs`**
  - Class declarations with members and methods
  - Relationship types: `<|--` (inheritance), `*--` (composition), `o--` (aggregation), `-->`, `--`, `..>`, `..|>`, `-->`
  - Cardinality labels
  - Namespace/package groupings
  - Method annotations (`+public`, `-private`, `#protected`, `~package`)
  - `<<interface>>`, `<<abstract>>`, `<<enumeration>>` annotations
  - `classDef` styling
  - Direction declaration
- [ ] **`StateDiagramParser.cs`** (handles both `stateDiagram` and `stateDiagram-v2`)
  - `[*]` start/end states
  - Simple transitions `A --> B : label`
  - Composite states (nested `state X { ... }`)
  - Fork/join states (`state fork_state <<fork>>`)
  - Concurrency (`--` separator within composite state)
  - Choice pseudostate (`<<choice>>`)
  - Notes
  - `classDef` styling + `class` assignments
  - Direction declaration
- [ ] **`ErDiagramParser.cs`**
  - Entity declarations with attributes (type, name, key markers)
  - Relationship lines with cardinality:
    - `||`, `|{`, `}|`, `}{`, `|o`, `o|`, `o{`, `}o`
  - Relationship verb labels (quoted or unquoted)

### 3.2 Tier 2 — Remaining Stable Diagrams
- [ ] **`UserJourneyParser.cs`**
  - `title` declaration
  - `section` groupings
  - Tasks: `Task Name: score: Actor1, Actor2`
- [ ] **`GanttParser.cs`**
  - `title`, `dateFormat`, `axisFormat`, `tickInterval`, `todayMarker`
  - `section` groupings
  - Task definitions: `label : type, after dep, startdate, enddate/duration`
  - Task states: `done`, `active`, `crit`, `milestone`
  - Exclusion dates
- [ ] **`PieParser.cs`**
  - `pie` / `pie showData`
  - Optional `title`
  - Slice entries: `"label" : value`
- [ ] **`QuadrantChartParser.cs`**
  - `title`
  - `x-axis label1 --> label2`
  - `y-axis label1 --> label2`
  - `quadrant-1` through `quadrant-4` labels
  - Data points: `PointName : [x, y]`
- [ ] **`RequirementDiagramParser.cs`**
  - Requirement type keywords: `requirement`, `functionalRequirement`, `interfaceRequirement`, `performanceRequirement`, `physicalRequirement`, `designConstraint`
  - Requirement body: `id:`, `text:`, `risk:`, `verifyMethod:`
  - Element declarations: `element`, `actor`
  - Relationship types: `contains`, `copies`, `derives`, `extends`, `refines`, `traces`, `verifies`, `satisfies`
- [ ] **`GitGraphParser.cs`**
  - `gitgraph` + optional `LR`/`TB` direction
  - `commit` with optional `id:`, `type:` (NORMAL/REVERSE/HIGHLIGHT), `tag:`
  - `branch` declaration
  - `checkout` / `switch`
  - `merge` with optional `id:`, `type:`, `tag:`
  - `cherry-pick`
  - `order:` on branches

### 3.3 Tier 3 — Newer & Beta Diagrams
- [ ] **`C4DiagramParser.cs`** (handles all 5 C4 types)
  - `Person`, `Person_Ext`, `System`, `System_Ext`, `SystemDb`, `SystemDb_Ext`, `SystemQueue`, `SystemQueue_Ext`
  - `Container`, `Container_Ext`, `ContainerDb`, `ContainerDb_Ext`, `ContainerQueue`, `ContainerQueue_Ext`
  - `Component`, `Component_Ext`, etc.
  - `Boundary` / `Enterprise_Boundary` / `System_Boundary` / `Container_Boundary`
  - `Rel`, `Rel_Back`, `Rel_Neighbor`, `BiRel`, etc.
  - `UpdateLayoutConfig`, `UpdateElementStyle`, `UpdateRelStyle`
- [ ] **`MindmapParser.cs`**
  - Indentation-based hierarchy
  - Root node detection
  - Shape annotations: `(root)`, `[box]`, `((circle))`, `{{hexagon}}`
  - Icon annotations: `::icon(fa fa-home)`
  - CSS class annotations: `:::className`
- [ ] **`TimelineParser.cs`**
  - `title`
  - `section` groupings
  - Time period lines: `Period : Event1 : Event2 : ...`
  - Multi-line event entries
- [ ] **`ZenUmlParser.cs`**
  - ZenUML syntax (distinct from sequenceDiagram)
  - Participant declarations
  - Message calls and returns
  - Groups and blocks
- [ ] **`SankeyParser.cs`**
  - CSV-format data: `source,target,value`
  - Multi-line data blocks
  - Config options
- [ ] **`XyChartParser.cs`**
  - `title`
  - `x-axis` declaration (categories list or range)
  - `y-axis` declaration (range)
  - `line [data...]` series
  - `bar [data...]` series
  - Combined line + bar in single diagram
- [ ] **`BlockDiagramParser.cs`**
  - `block` keyword
  - Block/column declarations
  - Connection declarations
  - Width specifiers
  - Nested blocks
- [ ] **`PacketDiagramParser.cs`**
  - Bit range fields: `0-7: "Label"`
  - Auto-increment bit tracking
- [ ] **`KanbanParser.cs`**
  - Column declarations with optional `@{ ... }` metadata
  - Task items with optional `@{ id, assigned, ticket, priority }`
- [ ] **`ArchitectureDiagramParser.cs`**
  - `architecture-beta` keyword
  - `service` declarations with icon and label
  - `group` / boundary declarations
  - `edge` declarations with labels and direction
  - `junction` nodes
- [ ] **`RadarChartParser.cs`**
  - `radar-beta` keyword
  - Axes declarations
  - Series declarations with per-axis values
  - `config` block for min/max
- [ ] **`TreemapParser.cs`**
  - `treemap-beta` keyword
  - Indentation-based hierarchy
  - Leaf nodes with optional numeric value

### 3.4 Parser Test Coverage
- [ ] Unit tests for every parser covering:
  - Minimal valid syntax
  - Full-featured syntax with all optional elements
  - Malformed input → clean `ParseError` (no exceptions)
  - Edge cases: empty body, single node, deeply nested structures
  - Unicode in labels
  - Mixed quotes and no-quotes
- [ ] Snapshot tests: parse canonical Mermaid docs examples verbatim

### 3.5 Phase 3 Commit
- [ ] All parsers pass unit tests, no warnings
- [ ] **Git commit:** `feat(core): complete parsers for all 23 Mermaid diagram types`

---

## Phase 4 — Core Library: Layout Engines
> **Goal:** Implement platform-agnostic layout algorithms for each diagram type, converting parsed models into pixel-positioned `DiagramLayout` objects.

### 4.1 Graph Layout Foundation (`MermaidNet.Core/Layout/`)
- [ ] `GraphAdapter.cs` — converts any node/edge model into a generic `Graph<TNode, TEdge>` data structure for algorithm use
- [ ] `LayerAssignment.cs` — longest-path algorithm for assigning nodes to horizontal layers in a DAG
- [ ] `CrossingReduction.cs` — barycenter heuristic for reducing edge crossings between adjacent layers
- [ ] `CoordinateAssignment.cs` — Brandes-Kopf algorithm for assigning x/y coordinates within layers
- [ ] `EdgeRouter.cs` — orthogonal and curved edge routing through computed waypoints
- [ ] `SugiyamaLayoutEngine.cs` — full 4-phase Sugiyama pipeline: cycle removal → layering → crossing reduction → coordinate assignment

### 4.2 Specialized Layout Engines
- [ ] **`FlowchartLayoutEngine.cs`** — Sugiyama with subgraph grouping, respects LR/TB/BT/RL direction
- [ ] **`SequenceDiagramLayoutEngine.cs`** — fixed-column participants, time-ordered vertical message layout, activation bars, block groups
- [ ] **`ClassDiagramLayoutEngine.cs`** — Sugiyama with package/namespace grouping, UML-style class box sizing
- [ ] **`StateDiagramLayoutEngine.cs`** — Sugiyama with composite state containment, fork/join/choice special nodes
- [ ] **`ErDiagramLayoutEngine.cs`** — force-directed or Sugiyama, entity box sizing with attribute list
- [ ] **`UserJourneyLayoutEngine.cs`** — horizontal timeline, section bands, score visualization
- [ ] **`GanttLayoutEngine.cs`** — horizontal timeline with date axis, task row stacking, dependency arrows
- [ ] **`PieLayoutEngine.cs`** — circular sector slices, proportional to values, label placement
- [ ] **`QuadrantLayoutEngine.cs`** — 2×2 grid, normalized 0–1 coordinate mapping to pixel space
- [ ] **`RequirementLayoutEngine.cs`** — Sugiyama-based hierarchy with wide node boxes
- [ ] **`GitGraphLayoutEngine.cs`** — horizontal timeline (or vertical if TB), branching lanes
- [ ] **`C4LayoutEngine.cs`** — hierarchical containment boxes, Sugiyama for relationships
- [ ] **`MindmapLayoutEngine.cs`** — Reingold-Tilford radial tree layout from root
- [ ] **`TimelineLayoutEngine.cs`** — horizontal or vertical chronological axis, section banding
- [ ] **`ZenUmlLayoutEngine.cs`** — reuse `SequenceDiagramLayoutEngine` with ZenUML structure
- [ ] **`SankeyLayoutEngine.cs`** — Sankey flow layout: nodes in vertical columns, proportional flow paths
- [ ] **`XyChartLayoutEngine.cs`** — cartesian axes with auto-scaling, bar cluster positioning
- [ ] **`BlockDiagramLayoutEngine.cs`** — column grid placement, block sizing
- [ ] **`PacketDiagramLayoutEngine.cs`** — horizontal bit-field row layout with wrapping
- [ ] **`KanbanLayoutEngine.cs`** — equal-width vertical columns, tasks stacked vertically within
- [ ] **`ArchitectureDiagramLayoutEngine.cs`** — group containment, service node placement, edge routing
- [ ] **`RadarChartLayoutEngine.cs`** — equal-angle spoke layout, polygon value plotting
- [ ] **`TreemapLayoutEngine.cs`** — squarified treemap algorithm (recursive subdivision)
- [ ] `LayoutEngineFactory.cs` — factory returning the correct `ILayoutEngine` for a given `DiagramType`

### 4.3 Layout Unit Tests
- [ ] Each layout engine tested with known inputs → verify node positions are non-overlapping
- [ ] Verify total dimensions grow correctly with more nodes
- [ ] Verify direction changes (LR vs TD) produce correct transposition

### 4.4 Phase 4 Commit
- [ ] All layout engines compile and pass unit tests
- [ ] **Git commit:** `feat(core): layout engines for all 23 diagram types`

---

## Phase 5 — Core Library: Diagram Renderers
> **Goal:** Implement `IDiagramRenderer` for each diagram type. These renderers call the layout engine to get positions, then call `IRenderContext` methods to describe the drawing — completely platform-agnostic.

### 5.1 Renderer Base Infrastructure
- [ ] `DiagramRendererBase.cs` — abstract base with helpers:
  - `DrawNodeBox(IRenderContext, NodeLayout, NodeModel, ThemeVariables)` — dispatches to correct shape renderer
  - `DrawEdgeLine(IRenderContext, EdgeLayout, EdgeModel, ThemeVariables)` — handles all edge types + arrowheads
  - `DrawLabel(IRenderContext, string text, MermaidPoint center, TextStyle)` — centered text with optional background
  - `DrawArrowHead(IRenderContext, MermaidPoint tip, float angleDeg, ArrowHeadType, FillStyle)`
  - `DrawDiamond(IRenderContext, MermaidRect, FillStyle?, StrokeStyle?)`
- [ ] `NodeShapeRenderer.cs` — renders each `NodeShape` variant:
  - Rectangle, RoundedRectangle, Stadium (rounded ends), Subroutine (double vertical bars), Cylinder, Circle, Asymmetric, Rhombus, Hexagon, Parallelogram, Trapezoid, DoubleCircle
- [ ] `RendererFactory.cs` — returns the correct `IDiagramRenderer` for a given `DiagramType`

### 5.2 Individual Diagram Renderers
- [ ] **`FlowchartRenderer.cs`** — nodes (all shapes), edges (all types), edge labels, subgraph borders + labels
- [ ] **`SequenceDiagramRenderer.cs`** — participant boxes/lifelines, message arrows (sync/async/return/cross/circle), activation bars, loop/alt/par/break box borders + labels, notes, autonumbers
- [ ] **`ClassDiagramRenderer.cs`** — class boxes (header + members + methods sections), relationship lines (6 types) with correct arrowheads, cardinality labels, package/namespace frames
- [ ] **`StateDiagramRenderer.cs`** — state rounded boxes, transitions with labels, composite state frames, fork/join bars, start/end filled circles, choice diamonds, concurrency dividers
- [ ] **`ErDiagramRenderer.cs`** — entity tables with attribute rows, relationship lines with crow's-foot notation at both ends
- [ ] **`UserJourneyRenderer.cs`** — section bands, task bars colored by score (gradient), actor icons/labels, score text
- [ ] **`GanttRenderer.cs`** — date axis with tick marks + labels, today marker, section rows, task bars (filled/outline/milestone diamond), dependency arrows, critical path highlighting
- [ ] **`PieRenderer.cs`** — colored sector slices with outlines, percentage/value labels, legend, optional `showData` overlay
- [ ] **`QuadrantChartRenderer.cs`** — 4-quadrant grid lines, axis labels, quadrant background fills, data points as labeled dots
- [ ] **`RequirementRenderer.cs`** — requirement boxes (type in header, id/text/risk/verify in body), element boxes, relationship lines with labels
- [ ] **`GitGraphRenderer.cs`** — commit dots on branch lanes, branch lane lines, merge connections, tag badges, branch name labels
- [ ] **`C4Renderer.cs`** — C4 shape types (person = stick figure box, system = blue box, external = grey box), boundary dashed frames, relationship arrows with labels + technology text
- [ ] **`MindmapRenderer.cs`** — root node in center, radial branches, child nodes sized by depth, connecting curved lines, icon rendering
- [ ] **`TimelineRenderer.cs`** — horizontal or vertical axis, section bands, event boxes stacked on time point, connecting lines to axis
- [ ] **`ZenUmlRenderer.cs`** — reuse sequence renderer adapted for ZenUML structural model
- [ ] **`SankeyRenderer.cs`** — vertical node boxes with proportional height, cubic Bezier flow paths with proportional width + transparency
- [ ] **`XyChartRenderer.cs`** — cartesian grid, x-axis category labels or numeric ticks, y-axis numeric ticks + gridlines, line series with dots, bar series with fill colors
- [ ] **`BlockDiagramRenderer.cs`** — rectangular blocks in grid columns, connection lines with optional labels, group frames
- [ ] **`PacketRenderer.cs`** — horizontal bit-field rows, bit-range boxes with labels + bit numbers above
- [ ] **`KanbanRenderer.cs`** — column headers, task cards (border + label + metadata chips), column dividers
- [ ] **`ArchitectureRenderer.cs`** — service boxes with icons, group boundary dashed boxes, edge lines with directional arrowheads + labels
- [ ] **`RadarChartRenderer.cs`** — radial spoke lines, axis labels at tips, polygon area per series (filled + stroked), legend
- [ ] **`TreemapRenderer.cs`** — recursive filled rectangles, text labels scaled to fit, color coding by depth/value

### 5.3 Renderer Test Coverage
- [ ] Snapshot tests: render each diagram type to SVG (via a test `IRenderContext`) and compare to expected output
- [ ] Verify no renderer crashes on minimally valid model
- [ ] Verify label truncation / wrapping behavior

### 5.4 Phase 5 Commit
- [ ] All renderers compile and pass snapshot tests
- [ ] **Git commit:** `feat(core): complete diagram renderers for all 23 diagram types`

---

## Phase 6 — Core Library: Theming & Styling System
> **Goal:** Implement full CSS-class-based theming and per-element style overrides matching Mermaid's theming model.

### 6.1 Theme System
- [ ] `ThemeVariables.cs` — all ~80 Mermaid CSS variable equivalents:
  - `primaryColor`, `primaryTextColor`, `primaryBorderColor`
  - `secondaryColor`, `tertiaryColor`
  - `lineColor`, `textColor`, `mainBkg`, `nodeBorder`
  - `clusterBkg`, `clusterBorder`
  - `titleColor`, `edgeLabelBackground`
  - `activationBorderColor`, `activationBkgColor`
  - Sequence-specific: `actorBkg`, `actorBorder`, `actorTextColor`, `actorLineColor`, `signalColor`, `signalTextColor`, `labelBoxBkgColor`, `labelBoxBorderColor`, `labelTextColor`
  - Git-specific: branch colors array (5), `gitInv0`–`gitInv4`, `git0`–`git7`
  - And all other type-specific token groups
- [ ] `DefaultTheme.cs` — default (light blue) theme values
- [ ] `DarkTheme.cs` — dark theme values
- [ ] `ForestTheme.cs` — forest (green) theme values
- [ ] `NeutralTheme.cs` — neutral (gray) theme values
- [ ] `BaseTheme.cs` — minimal base for custom themes
- [ ] `ThemeBuilder.cs` — fluent builder for custom themes: `ThemeBuilder.From(MermaidTheme.Dark).WithPrimaryColor("#abc").Build()`

### 6.2 CSS Class / Style Override System
- [ ] `ClassDefRegistry.cs` — stores `classDef` entries (name → style properties map)
- [ ] `StyleOverrideResolver.cs` — resolves final style for a node/edge by merging: theme defaults → type defaults → `classDef` → inline `style` → `linkStyle`
- [ ] Apply resolved styles throughout all renderers

### 6.3 Config Directive Integration
- [ ] Parse `%%{init: {"theme": "dark", "flowchart": {"curve": "basis"}}}%%` directives
- [ ] Merge directive config into `DiagramConfig` before rendering
- [ ] Respect `look` (classic / handDrawn) and `layout` (dagre / elk) hints in config (even if full ELK not implemented, record the intent)

### 6.4 Phase 6 Commit
- [ ] Theming applied in all renderers
- [ ] Tests verify correct colors per theme
- [ ] **Git commit:** `feat(core): theming system, CSS class overrides, and config directives`

---

## Phase 7 — MAUI Rendering Library
> **Goal:** Implement `MermaidNet.Rendering.Maui` — wraps `IRenderContext` around SkiaSharp's `SKCanvas` and exposes a `MermaidView` MAUI control.

### 7.1 Project Setup
- [ ] Create `MermaidNet.Rendering.Maui.csproj`:
  - `<TargetFrameworks>net8.0-android;net8.0-ios;net8.0-maccatalyst;net8.0-windows10.0.19041.0</TargetFrameworks>`
  - `<UseMaui>true</UseMaui>` + `<SingleProject>true</SingleProject>`
  - `<SupportedOSPlatformVersion>` entries for all 4 platforms
  - `<PackageId>MermaidNet.Rendering.Maui</PackageId>`
- [ ] Add to solution and reference `MermaidNet.Core`
- [ ] Add NuGet dependencies:
  - `SkiaSharp` (v3.x)
  - `SkiaSharp.Views.Maui.Controls` (v3.x)
- [ ] Configure filename-based multi-targeting exclusion groups (`.Android.cs`, `.iOS.cs`, `.MacCatalyst.cs`, `.MaciOS.cs`, `.Windows.cs`)

### 7.2 SkiaSharp Render Context (`MermaidNet.Rendering.Maui/`)
- [ ] `SkiaRenderContext.cs` — implements `IRenderContext` wrapping `SKCanvas`:
  - Coordinate mapping (layout units → pixel units with scale factor)
  - `DrawLine` → `canvas.DrawLine` with `SKPaint`
  - `DrawRect` → `canvas.DrawRect` / `canvas.FillRect`
  - `DrawRoundedRect` → `canvas.DrawRoundRect`
  - `DrawEllipse` → `canvas.DrawOval`
  - `DrawPolygon` → `SKPath` with `MoveTo`/`LineTo`/`Close`
  - `DrawPath` → `SKPath.ParseSvgPathData` + `canvas.DrawPath`
  - `DrawBezierCurve` → `SKPath.CubicTo`
  - `DrawText` → `canvas.DrawText` with `SKFont` (modern 3.x API)
  - `MeasureText` → `font.MeasureText`
  - `DrawArrow` → composed of line + arrowhead `SKPath`
  - `PushTransform`/`PopTransform` → `canvas.Save`/`canvas.Restore` + `canvas.SetMatrix`
  - `PushClip`/`PopClip` → `canvas.ClipRect`
- [ ] `SkiaFontCache.cs` — caches `SKTypeface` and `SKFont` objects keyed by family+size+weight to avoid GC pressure
- [ ] `SkiaPaintCache.cs` — pools reusable `SKPaint` objects
- [ ] `ColorConverter.cs` — converts `MermaidColor` ↔ `SKColor`

### 7.3 MAUI Control (`MermaidNet.Rendering.Maui/`)
- [ ] `MermaidSKView.cs` — subclasses `SKCanvasView`:
  - `Source` — `BindableProperty<string?>` — raw Mermaid text
  - `Theme` — `BindableProperty<MermaidTheme>` — default `Default`
  - `RenderScale` — `BindableProperty<float>` — default `1.0`
  - `BackgroundColor` override with default white
  - Parses on `Source` change → stores `DiagramModel`
  - `OnPaintSurface` → creates `SkiaRenderContext` → calls `RendererFactory.GetRenderer(type).Render(...)`
  - Disposes cached paths/paints on model change
  - Exposes `ParseError?` bindable property for error state display
- [ ] `MermaidGLView.cs` — same as above but subclasses `SKGLView` for GPU-accelerated rendering
- [ ] Touch/interaction support on `MermaidSKView`:
  - `EnablePanZoom` — `BindableProperty<bool>` — default `true`
  - Single-finger pan via `SKMatrix` translation
  - Two-finger pinch-to-zoom via `SKMatrix` scaling around midpoint
  - `ResetView()` method + double-tap to reset
  - `OnTap` event with diagram-space coordinates for hit testing
  - `SelectedNode` — bindable property (set on tap over a node)
- [ ] `MermaidViewHandler.cs` — custom MAUI handler (if extended functionality beyond `SKCanvasView` is needed)

### 7.4 Builder Extension & Registration
- [ ] `MauiExtensions.cs` — `UseMermaidNet(this MauiAppBuilder builder)`:
  - Calls `builder.UseSkiaSharp()`
  - Registers any DI services
  - Returns `builder` for chaining
- [ ] Update sample MAUI app's `MauiProgram.cs`: `builder.UseMermaidNet()`
- [ ] XAML namespace: verify full `clr-namespace` + `assembly` string

### 7.5 Phase 7 Commit
- [ ] Library builds for all 4 MAUI platforms without errors
- [ ] Basic flowchart renders correctly on simulator/emulator
- [ ] Pan/zoom works on touch device
- [ ] **Git commit:** `feat(maui): SkiaSharp rendering library with MermaidSKView control`

---

## Phase 8 — Blazor Rendering Library
> **Goal:** Implement `MermaidNet.Rendering.Blazor` — an RCL that renders diagrams as inline SVG without requiring JS interop.

### 8.1 Project Setup
- [ ] Create `MermaidNet.Rendering.Blazor.csproj` using `Microsoft.NET.Sdk.Razor`:
  - `<TargetFrameworks>net8.0</TargetFrameworks>`
  - `<PackageId>MermaidNet.Rendering.Blazor</PackageId>`
- [ ] Add `Microsoft.AspNetCore.Components.Web` package reference
- [ ] Add project reference to `MermaidNet.Core`
- [ ] Create `_Imports.razor` with namespace imports
- [ ] Add to solution

### 8.2 SVG Render Context (`MermaidNet.Rendering.Blazor/`)
- [ ] `SvgRenderContext.cs` — implements `IRenderContext` building SVG markup:
  - Internal `StringBuilder` for SVG element accumulation
  - State stack for `PushTransform`/`PopTransform` → `<g transform="translate/scale/rotate">` groups
  - Clip stack → `<clipPath>` + `<g clip-path="url(#...)">` groups
  - `DrawLine` → `<line x1 y1 x2 y2 style="..."/>`
  - `DrawRect` → `<rect x y width height rx ry style="..."/>`
  - `DrawRoundedRect` → `<rect ... rx="{radius}"/>`
  - `DrawEllipse` → `<ellipse cx cy rx ry style="..."/>`
  - `DrawPolygon` → `<polygon points="x1,y1 x2,y2 ..."/>`
  - `DrawPath` → `<path d="{svgPathData}" style="..."/>`
  - `DrawBezierCurve` → `<path d="M x y C cp1x cp1y cp2x cp2y ex ey"/>`
  - `DrawText` → `<text x y style="..." text-anchor="...">{escaped_text}</text>`
  - `MeasureText` — approximation using font-size heuristics (or embed measurement via JS interop as optional enhancement)
  - `DrawArrow` → composed `<line>` + `<polygon>` for arrowhead
  - `ToSvgString()` → wraps accumulated elements in `<svg>` root with `viewBox` + `xmlns`
- [ ] `SvgStyleBuilder.cs` — converts `StrokeStyle`/`FillStyle`/`TextStyle` to CSS `style=""` attribute strings
- [ ] `SvgIdGenerator.cs` — generates unique IDs for `<defs>`, `<clipPath>`, `<marker>` elements
- [ ] `SvgDefs.cs` — generates `<defs>` section: arrowhead `<marker>` elements for all arrow types, gradient defs

### 8.3 Blazor Component (`MermaidNet.Rendering.Blazor/`)
- [ ] `MermaidDiagram.razor` — primary component:
  - `[Parameter] string? Source` — raw Mermaid text
  - `[Parameter] string Width = "100%"` — CSS width
  - `[Parameter] string Height = "auto"` — CSS height
  - `[Parameter] MermaidTheme Theme = MermaidTheme.Default`
  - `[Parameter] bool EnablePanZoom = false` — opt-in JS-based pan/zoom
  - `[Parameter] EventCallback<string> OnNodeClick` — fires with node ID on click
  - Renders to SVG via `SvgRenderContext` in `OnParametersSet`
  - Wraps SVG in `<div>` container with scoped CSS
  - Error boundary: shows `ParseError` info when parse fails
- [ ] `MermaidDiagram.razor.css` — scoped CSS: container sizing, SVG responsive behavior, error state styling
- [ ] `MermaidErrorDisplay.razor` — component for showing parse errors with line/column info

### 8.4 Optional JS Interop for Enhanced Blazor Features
- [ ] `wwwroot/js/mermaidnet.js` — ES module:
  - `initPanZoom(svgElement)` — adds pan/zoom behavior using pointer events
  - `measureText(text, fontFamily, fontSize)` — returns `{width, height}` for accurate text measurement
  - `addClickHandlers(svgElement, dotNetRef)` — wires SVG element clicks back to .NET
- [ ] `MermaidJsInterop.cs` — `IJSRuntime` wrapper:
  - `ValueTask InitPanZoomAsync(ElementReference svgRef)`
  - `ValueTask<MermaidSize> MeasureTextAsync(string text, TextStyle style)`
  - `ValueTask AddClickHandlersAsync(ElementReference svgRef)`
  - Implements `IAsyncDisposable`

### 8.5 Service Registration
- [ ] `ServiceCollectionExtensions.cs` — `AddMermaidNet(this IServiceCollection services)`:
  - Registers `MermaidJsInterop` as scoped
  - Can be expanded for DI-driven theming

### 8.6 Phase 8 Commit
- [ ] Library builds; `MermaidDiagram` component renders SVG for all diagram types
- [ ] Works on both Blazor Server and Blazor WASM
- [ ] **Git commit:** `feat(blazor): SVG rendering library with MermaidDiagram Razor component`

---

## Phase 9 — Sample MAUI Application
> **Goal:** A polished, runnable MAUI sample app demonstrating all diagram types, live editing, pan/zoom, and theming.

### 9.1 Project Setup
- [ ] Create `MermaidNet.Sample.Maui` MAUI app project targeting all 4 platforms
- [ ] Reference `MermaidNet.Rendering.Maui` project
- [ ] Call `builder.UseMermaidNet()` in `MauiProgram.cs`
- [ ] Configure app icons, splash screen, and basic navigation shell (`AppShell.xaml`)

### 9.2 Pages & Features
- [ ] **`GalleryPage.xaml`** — scrollable grid of all 23 diagram type thumbnails with names; tap to navigate to detail
- [ ] **`DiagramDetailPage.xaml`** — full-screen `MermaidSKView` for a selected diagram; shows pan/zoom hint overlay
- [ ] **`LiveEditorPage.xaml`**:
  - Top split: `Editor` (multi-line text input) with syntax highlighting hint
  - Bottom split: `MermaidSKView` with live preview updating on text change (debounced 300ms)
  - Theme picker dropdown
  - Error panel (shown when `ParseError` is set)
  - Copy/share source button
- [ ] **`ThemeDemoPage.xaml`** — shows same flowchart rendered in all 5 themes side by side (or as swipeable carousel)
- [ ] **`InteractionDemoPage.xaml`** — demonstrates `SelectedNode` binding and `OnTap` event callback with a toast showing the tapped node ID

### 9.3 Sample Diagrams
- [ ] Embed a canonical `.mmd` file for each of the 23 diagram types as embedded resources in `Resources/Diagrams/`
- [ ] `SampleDiagramProvider.cs` — loads and returns sample source strings by `DiagramType`

### 9.4 Phase 9 Commit
- [ ] Sample app runs on Android emulator and/or iOS simulator
- [ ] All 23 diagram types render without crashing
- [ ] **Git commit:** `feat(sample-maui): complete MAUI sample application with gallery, live editor, and theme demos`

---

## Phase 10 — Sample Blazor Application
> **Goal:** A runnable Blazor Web App (interactive server + WASM compatible) demonstrating all diagram types, live editing, and theming.

### 10.1 Project Setup
- [ ] Create `MermaidNet.Sample.Blazor` Blazor Web App (`.NET 8`, Interactive Auto render mode)
- [ ] Reference `MermaidNet.Rendering.Blazor` project
- [ ] Call `services.AddMermaidNet()` in `Program.cs`
- [ ] Configure layout, navigation, and Bootstrap / Tailwind styling

### 10.2 Pages & Features
- [ ] **`/gallery`** — responsive card grid of all 23 diagram types with small previews rendered as SVG
- [ ] **`/diagram/{type}`** — full-page view of a diagram with theme selector
- [ ] **`/editor`** — side-by-side live editor:
  - Left: `<textarea>` or Monaco editor embed for Mermaid source
  - Right: `<MermaidDiagram>` that updates on input (debounced)
  - Theme dropdown
  - Export SVG button (downloads the rendered SVG string)
  - Error display with line/column info
- [ ] **`/docs`** — embedded documentation page with all diagram type syntax examples

### 10.3 Responsive Design & SEO
- [ ] Mobile-responsive layout using CSS Grid
- [ ] `<PageTitle>` and meta description for each page
- [ ] Loading spinner while diagram is rendering

### 10.4 Phase 10 Commit
- [ ] Sample Blazor app runs with `dotnet run`
- [ ] All 23 diagram types render as SVG in browser
- [ ] **Git commit:** `feat(sample-blazor): complete Blazor sample application with gallery and live editor`

---

## Phase 11 — Testing & Quality
> **Goal:** Achieve comprehensive test coverage across parsing, layout, rendering, and both platform libraries.

### 11.1 Core Unit Tests (`MermaidNet.Core.Tests`)
- [ ] Parser tests (from Phase 3 — move/expand here):
  - 1 test class per diagram type
  - `Parse_MinimalSyntax_ReturnsCorrectModel` for each type
  - `Parse_FullSyntax_AllFeatures` for each type
  - `Parse_MalformedInput_ReturnsParseError` for each type
  - `DetectType_AllKeywords_ReturnsCorrectEnum`
- [ ] Layout engine tests:
  - `ComputeLayout_SimpleGraph_NoOverlappingNodes` for each engine
  - `ComputeLayout_DirectionLR_CorrectOrientation`
  - `ComputeLayout_EmptyModel_ReturnsSafeDefaults`
- [ ] Model tests:
  - Immutability / record equality
  - `null` safety

### 11.2 Renderer Snapshot Tests (`MermaidNet.Core.Tests`)
- [ ] Implement `TestSvgRenderContext.cs` — captures all draw calls to a normalized string
- [ ] Snapshot test for each of the 23 renderers:
  - Parse canonical sample → render → compare to stored SVG snapshot
  - Use `Verify` NuGet package (or similar) for snapshot management
- [ ] Tests for theming: same model renders with correct colors per theme

### 11.3 MAUI Rendering Tests (`MermaidNet.Rendering.Maui.Tests`)
- [ ] `SkiaRenderContext_DrawRect_ProducesExpectedSKRect` — unit test for each `IRenderContext` method
- [ ] `MermaidSKView_SourceChange_TriggersInvalidateSurface`
- [ ] `MermaidSKView_NullSource_DoesNotThrow`
- [ ] `MermaidSKView_ParseError_ExposesErrorProperty`
- [ ] Integration test: render a flowchart to `SKBitmap` offscreen and verify pixel dimensions

### 11.4 Blazor Rendering Tests (`MermaidNet.Rendering.Blazor.Tests`)
- [ ] `SvgRenderContext_DrawRect_ProducesValidSvgRectElement`
- [ ] `SvgRenderContext_DrawText_EscapesSpecialCharacters`
- [ ] `MermaidDiagram_ValidSource_RendersNonEmptySvg` — using `bunit` for Razor component testing
- [ ] `MermaidDiagram_ParseError_RendersErrorComponent`
- [ ] `MermaidDiagram_ThemeChange_UpdatesColors`

### 11.5 Code Quality
- [ ] Enable `<Nullable>enable</Nullable>` with zero nullable warnings
- [ ] Enable `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>` in all projects
- [ ] Run `dotnet format` and confirm no style violations
- [ ] Run `dotnet analyze` (Roslyn analyzers) with zero warnings

### 11.6 Phase 11 Commit
- [ ] All tests pass; coverage reported in CI
- [ ] **Git commit:** `test: comprehensive test suite for all libraries`

---

## Phase 12 — NuGet Packaging, Documentation & Release Prep
> **Goal:** Prepare release-quality NuGet packages with source link, symbols, and complete documentation.

### 12.1 NuGet Package Metadata
- [ ] Verify `Directory.Build.props` has all required NuGet metadata
- [ ] Add `README.md` per package (copied from `/docs/packages/{package}.md`)
- [ ] Add package icon (`icon.png` 128×128 or `icon.svg`)
- [ ] Verify `<PackageLicenseExpression>MIT</PackageLicenseExpression>` is set
- [ ] Create `CHANGELOG.md` with version history
- [ ] Validate packages with `NuGet.Client` tooling: `dotnet nuget verify`

### 12.2 XML Documentation
- [ ] `<GenerateDocumentationFile>true</GenerateDocumentationFile>` in all library projects
- [ ] Ensure all `public` and `protected` members have XML `<summary>` and `<param>` doc comments
- [ ] Resolve all `CS1591` missing documentation warnings

### 12.3 Source Link
- [ ] Verify `Microsoft.SourceLink.GitHub` is applied via `Directory.Build.props`
- [ ] Test step-through debugging in a consumer project by referencing the `.snupkg`

### 12.4 README & Documentation
- [ ] Root `README.md`:
  - Project overview + architecture diagram (ASCII or Mermaid of course!)
  - Quick start for MAUI (5-line setup)
  - Quick start for Blazor (5-line setup)
  - Supported diagram types table
  - Screenshot/GIF of sample apps
  - License badge
- [ ] `docs/architecture.md` — detailed architecture decision record
- [ ] `docs/supported-diagrams.md` — all 23 types with syntax examples and limitations
- [ ] `docs/theming.md` — theming system usage guide
- [ ] `docs/contributing.md` — contribution guidelines, PR process

### 12.5 CI/CD — Full Pipeline
- [ ] Update `.github/workflows/ci.yml`:
  - Build + test on every push
  - Publish NuGet packages on tag push `v*`
  - Build MAUI app for Android + Windows on PR
  - Publish Blazor sample app to GitHub Pages
- [ ] Add `.github/workflows/codeql.yml` for security scanning

### 12.6 Final Validation
- [ ] Create a blank new MAUI app, add `MermaidNet.Rendering.Maui` from local NuGet feed, verify end-to-end render
- [ ] Create a blank new Blazor WASM app, add `MermaidNet.Rendering.Blazor` from local feed, verify end-to-end render
- [ ] Verify no internal types are accidentally exported as public API

### 12.7 Phase 12 Commit & PR
- [ ] Merge feature branch into `development`
- [ ] Tag `v0.1.0-alpha.1` on `development`
- [ ] **Git commit:** `chore: release preparation — NuGet packaging, documentation, CI/CD pipeline`

---

## Appendix A — Diagram Type Reference

| # | Type | Keyword(s) | Status | Layout Algorithm |
|---|------|-----------|--------|-----------------|
| 1 | Flowchart | `flowchart`, `graph` | Stable | Sugiyama |
| 2 | Sequence | `sequenceDiagram` | Stable | Timeline/Column |
| 3 | Class | `classDiagram` | Stable | Sugiyama |
| 4 | State | `stateDiagram`, `stateDiagram-v2` | Stable | Sugiyama |
| 5 | ER | `erDiagram` | Stable | Force-directed |
| 6 | User Journey | `journey` | Stable | Horizontal Timeline |
| 7 | Gantt | `gantt` | Stable | Date-axis Timeline |
| 8 | Pie | `pie` | Stable | Radial Sectors |
| 9 | Quadrant | `quadrantChart` | Stable | 2×2 Cartesian |
| 10 | Requirement | `requirementDiagram` | Stable | Sugiyama |
| 11 | GitGraph | `gitgraph` | Stable | Branch Lanes |
| 12 | C4 Context | `C4Context` | Experimental | Hierarchical |
| 13 | C4 Container | `C4Container` | Experimental | Hierarchical |
| 14 | C4 Component | `C4Component` | Experimental | Hierarchical |
| 15 | C4 Dynamic | `C4Dynamic` | Experimental | Hierarchical |
| 16 | C4 Deployment | `C4Deployment` | Experimental | Hierarchical |
| 17 | Mindmap | `mindmap` | Stable | Reingold-Tilford Radial |
| 18 | Timeline | `timeline` | Stable | Chronological Linear |
| 19 | ZenUML | `zenuml` | Stable (external) | Sequence/Timeline |
| 20 | Sankey | `sankey` | Graduated | Sankey Flow |
| 21 | XY Chart | `xychart` | Graduated | Cartesian |
| 22 | Block | `block` | Newer | Grid/Column |
| 23 | Packet | `packet` | Newer | Horizontal Bit-field |
| 24 | Kanban | `kanban` | Newer | Vertical Columns |
| 25 | Architecture | `architecture-beta` | Beta | Group-containment |
| 26 | Radar | `radar-beta` | Beta | Radial Spokes |
| 27 | Treemap | `treemap-beta` | Beta | Squarified Treemap |

---

## Appendix B — NuGet Package Structure

| Package | Target Frameworks | Key Dependencies |
|---------|------------------|-----------------|
| `MermaidNet.Core` | `netstandard2.0;net8.0` | `Pidgin` (parser) |
| `MermaidNet.Rendering.Maui` | `net8.0-android;net8.0-ios;net8.0-maccatalyst;net8.0-windows` | `MermaidNet.Core`, `SkiaSharp`, `SkiaSharp.Views.Maui.Controls` |
| `MermaidNet.Rendering.Blazor` | `net8.0` | `MermaidNet.Core`, `Microsoft.AspNetCore.Components.Web` |

---

## Appendix C — Branch & Commit Strategy

```
main  ←── development  ←── feature/phase-0-solution-setup
                       ←── feature/phase-1-core-foundation
                       ←── feature/phase-2-lexer-parser
                       ←── feature/phase-3-diagram-parsers
                       ←── feature/phase-4-layout-engines
                       ←── feature/phase-5-renderers
                       ←── feature/phase-6-theming
                       ←── feature/phase-7-maui-rendering
                       ←── feature/phase-8-blazor-rendering
                       ←── feature/phase-9-sample-maui
                       ←── feature/phase-10-sample-blazor
                       ←── feature/phase-11-testing
                       ←── feature/phase-12-packaging
```

Each phase:
1. Branch from `development`
2. Implement checklist items
3. Open PR → code review
4. Merge to `development`
5. Tag release candidates from `development`
