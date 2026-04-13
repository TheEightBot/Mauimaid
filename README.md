# MermaidNet

[![Build](https://github.com/mstonis/MermaidNet/actions/workflows/ci.yml/badge.svg)](https://github.com/mstonis/MermaidNet/actions)
[![NuGet](https://img.shields.io/nuget/v/MermaidNet.Core.svg)](https://www.nuget.org/packages/MermaidNet.Core)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![.NET 9](https://img.shields.io/badge/.NET-9.0-purple.svg)](https://dotnet.microsoft.com/en-us/download/dotnet/9.0)

**Parse, lay out, and render [Mermaid](https://mermaid.js.org/) diagrams natively in .NET — no JavaScript, no WebView, no Mermaid.js.**

MermaidNet is a pure-.NET library that brings all 23+ Mermaid diagram types to .NET MAUI (via SkiaSharp) and Blazor (via SVG). It ships a full single-pass lexer, Pidgin-powered parser, platform-agnostic layout engines, and a thin `IRenderContext` abstraction that keeps the core completely decoupled from any UI framework.

```
flowchart LR
    A[MermaidNet.Core] --> B[MermaidNet.Rendering.Maui]
    A --> C[MermaidNet.Rendering.Blazor]
    B --> D[MAUI — SkiaSharp SKCanvas]
    C --> E[Blazor — Inline SVG]
```

---

## Table of Contents

- [Features](#features)
- [Packages](#packages)
- [Installation](#installation)
- [Quick Start](#quick-start)
  - [MAUI](#maui)
  - [Blazor](#blazor)
- [Supported Diagram Types](#supported-diagram-types)
- [Parsing](#parsing)
- [Theming](#theming)
- [Layout](#layout)
- [Rendering](#rendering)
- [API Reference](#api-reference)
- [Architecture](#architecture)
- [Samples](#samples)
- [Contributing](#contributing)
- [License](#license)

---

## Features

- 🚀 **Zero JavaScript** — pure .NET rendering, no Mermaid.js or browser dependency
- 📐 **23+ diagram types** — every diagram Mermaid supports, including betas
- 🎨 **5 built-in themes** — Default, Dark, Forest, Neutral, Base — plus full custom theming
- 🔌 **Platform-agnostic core** — one parser and layout engine, multiple render targets
- ⚡ **Single-pass lexer** — fast tokenization with precise line/column error reporting
- 🧩 **MAUI support** — native `SKCanvasView` with pan, zoom, and data binding
- 🌐 **Blazor support** — inline SVG component for Server and WASM
- 📦 **YAML front-matter** — parses `title:` and `config:` metadata blocks
- 🔧 **Fluent theme builder** — compose custom themes from any built-in base
- ✅ **113+ tests** — xUnit + bunit coverage across parser, layout, and renderer

---

## Packages

| Package | Description | Target | NuGet |
|---------|-------------|--------|-------|
| `MermaidNet.Core` | Parser, layout engines, rendering contracts | `net9.0` | *(coming soon)* |
| `MermaidNet.Rendering.Maui` | SkiaSharp renderer + `MermaidSKView` control | `net9.0-android/ios/maccatalyst/windows` | *(coming soon)* |
| `MermaidNet.Rendering.Blazor` | SVG renderer + `MermaidView` Razor component | `net9.0` | *(coming soon)* |

---

## Installation

**.NET MAUI**

```xml
<PackageReference Include="MermaidNet.Rendering.Maui" Version="0.1.0-alpha.1" />
```

**Blazor**

```xml
<PackageReference Include="MermaidNet.Rendering.Blazor" Version="0.1.0-alpha.1" />
```

**Core only** (parsing and layout without a UI renderer)

```xml
<PackageReference Include="MermaidNet.Core" Version="0.1.0-alpha.1" />
```

---

## Quick Start

### MAUI

**1. Register MermaidNet in `MauiProgram.cs`**

```csharp
var builder = MauiApp.CreateBuilder();
builder
    .UseMauiApp<App>()
    .UseMermaidNet();  // ← one line
```

**2. Add the view in XAML**

```xml
<ContentPage xmlns:mermaid="clr-namespace:MermaidNet.Rendering.Maui;assembly=MermaidNet.Rendering.Maui">
    <mermaid:MermaidSKView
        Source="flowchart TD&#x0A;    A[Start] --&gt; B{Decision}&#x0A;    B --&gt;|Yes| C[Done]"
        MermaidTheme="Dark"
        RenderScale="1.5"
        EnablePanZoom="True" />
</ContentPage>
```

**Or in code**

```csharp
var view = new MermaidSKView
{
    Source = """
        flowchart TD
            A[Start] --> B{Decision}
            B -->|Yes| C[Done]
            B -->|No| D[End]
        """,
    MermaidTheme = MermaidTheme.Dark,
    EnablePanZoom = true
};
```

---

### Blazor

**1. Register services in `Program.cs`** *(optional — component is self-contained)*

```csharp
builder.Services.AddMermaidNet();
```

**2. Use the component**

```razor
@using MermaidNet.Rendering.Blazor

<MermaidView Source="@diagram"
             Theme="MermaidTheme.Default"
             Width="800"
             Height="400" />

@code {
    private string diagram = """
        sequenceDiagram
            Alice->>Bob: Hello!
            Bob-->>Alice: Hi there!
        """;
}
```

---

## Supported Diagram Types

| # | Type | Keyword | Status |
|---|------|---------|--------|
| 1 | Flowchart / Graph | `flowchart` / `graph` | ✅ Stable |
| 2 | Sequence Diagram | `sequenceDiagram` | ✅ Stable |
| 3 | Class Diagram | `classDiagram` | ✅ Stable |
| 4 | State Diagram v1 | `stateDiagram` | ✅ Stable |
| 5 | State Diagram v2 | `stateDiagram-v2` | ✅ Stable |
| 6 | Entity Relationship | `erDiagram` | ✅ Stable |
| 7 | User Journey | `journey` | ✅ Stable |
| 8 | Gantt Chart | `gantt` | ✅ Stable |
| 9 | Pie Chart | `pie` | ✅ Stable |
| 10 | Quadrant Chart | `quadrantChart` | ✅ Stable |
| 11 | Requirement Diagram | `requirementDiagram` | ✅ Stable |
| 12 | Git Graph | `gitGraph` | ✅ Stable |
| 13 | C4 Context | `C4Context` | ✅ Stable |
| 14 | C4 Container | `C4Container` | ✅ Stable |
| 15 | C4 Component | `C4Component` | ✅ Stable |
| 16 | C4 Dynamic | `C4Dynamic` | ✅ Stable |
| 17 | C4 Deployment | `C4Deployment` | ✅ Stable |
| 18 | Mindmap | `mindmap` | ✅ Stable |
| 19 | Timeline | `timeline` | ✅ Stable |
| 20 | ZenUML | `zenuml` | ✅ Stable |
| 21 | Sankey | `sankey-beta` | ✅ Stable |
| 22 | XY Chart | `xychart-beta` | ✅ Stable |
| 23 | Block Diagram | `block-beta` | ✅ Stable |
| 24 | Packet Diagram | `packet-beta` | ✅ Stable |
| 25 | Kanban | `kanban` | ✅ Stable |
| 26 | Architecture Diagram | `architecture-beta` | 🧪 Beta |
| 27 | Radar Chart | `radar-beta` | 🧪 Beta |
| 28 | Treemap | `treemap-beta` | 🧪 Beta |

---

## Parsing

The `MermaidParser` class is the main entry point for parsing Mermaid source text into a strongly-typed model.

```csharp
using MermaidNet.Core.Parsing;
using MermaidNet.Core.Models;
using MermaidNet.Core.Models.Flowchart;
```

### Parse

```csharp
// Throws ParseException on invalid input
DiagramModel diagram = MermaidParser.Parse("""
    flowchart LR
        A[Client] --> B[Server]
        B --> C[(Database)]
    """);

var flowchart = (FlowchartDiagram)diagram;
Console.WriteLine(flowchart.Direction);           // LeftRight
Console.WriteLine(flowchart.Nodes["A"].Label);    // Client
Console.WriteLine(flowchart.Edges.Count);         // 2
```

### TryParse

```csharp
if (MermaidParser.TryParse(userInput, out DiagramModel? model, out ParseError? error))
{
    // Success — use model
    Console.WriteLine($"Detected: {model.Type}");
}
else
{
    // Failure — inspect error
    Console.WriteLine($"Error at line {error.Line}, col {error.Column}: {error.Message}");
    Console.WriteLine($"  {error.SourceSnippet}");
}
```

### DetectType

Fast type detection without a full parse:

```csharp
DiagramType type = MermaidParser.DetectType(source);
if (type == DiagramType.Flowchart)
{
    // Handle flowchart path
}
```

### Front Matter & Directives

MermaidNet parses YAML front matter and `%%{init}%%` directives automatically:

```csharp
var source = """
    ---
    title: My Architecture
    config:
      theme: dark
      fontFamily: monospace
    ---
    flowchart TD
        A --> B
    """;

var diagram = MermaidParser.Parse(source);
Console.WriteLine(diagram.Title);                        // My Architecture
Console.WriteLine(diagram.FrontMatter?.Config["theme"]); // dark
Console.WriteLine(diagram.Config?.Theme);                // dark
```

`%%{init}%%` directives are also supported:

```
%%{init: {'theme': 'forest', 'flowchart': {'curve': 'basis'}}}%%
flowchart TD
    A --> B
```

### Error Handling

```csharp
try
{
    var diagram = MermaidParser.Parse(invalidSource);
}
catch (ParseException ex)
{
    Console.WriteLine(ex.Error.Line);
    Console.WriteLine(ex.Error.Column);
    Console.WriteLine(ex.Error.Message);
    Console.WriteLine(ex.Error.SourceSnippet);
}
```

---

## Theming

MermaidNet ships five built-in themes and a fluent `ThemeBuilder` for full customization.

### Built-in Themes

```csharp
using MermaidNet.Core.Common;

// Use a built-in theme
var options = new RenderOptions { Theme = MermaidTheme.Dark };
```

| Value | Description |
|-------|-------------|
| `MermaidTheme.Default` | Light blue — matches Mermaid.js default |
| `MermaidTheme.Dark` | Dark background with light nodes |
| `MermaidTheme.Forest` | Green-toned nature theme |
| `MermaidTheme.Neutral` | Minimal gray palette |
| `MermaidTheme.Base` | Stripped-down base for full custom builds |

### Custom Themes with ThemeBuilder

```csharp
ThemeVariables customTheme = ThemeBuilder
    .From(MermaidTheme.Dark)
    .WithPrimaryColor("#6366f1")
    .WithPrimaryTextColor("#ffffff")
    .WithPrimaryBorderColor("#4f46e5")
    .WithLineColor("#94a3b8")
    .WithBackground("#0f172a")
    .WithFontFamily("JetBrains Mono, monospace")
    .WithFontSize(13f)
    .WithPieChartColors("#6366f1", "#8b5cf6", "#ec4899", "#f43f5e")
    .Build();

var options = new RenderOptions
{
    Theme = MermaidTheme.Base,
    ThemeOverride = customTheme
};
```

### ThemeVariables Reference

`ThemeVariables` exposes every token used by the renderers:

| Category | Properties |
|----------|-----------|
| **Primary palette** | `PrimaryColor`, `PrimaryTextColor`, `PrimaryBorderColor`, `SecondaryColor`, `TertiaryColor` |
| **Structural** | `LineColor`, `TextColor`, `MainBkg`, `NodeBorder`, `Background` |
| **Cluster/subgraph** | `ClusterBkg`, `ClusterBorder` |
| **Labels** | `TitleColor`, `EdgeLabelBackground` |
| **Sequence actors** | `ActorBkg`, `ActorBorder`, `ActorTextColor`, `ActorLineColor` |
| **Sequence signals** | `SignalColor`, `SignalTextColor`, `LoopTextColor` |
| **Notes** | `NoteBkgColor`, `NoteBorderColor`, `NoteTextColor` |
| **Git graph** | `GitBranchColors[]`, `GitTagLabelColor`, `GitTagBkgColor` |
| **Charts** | `PieChartColors[]` |
| **Typography** | `FontFamily`, `FontSize`, `LabelFontFamily`, `LabelFontSize` |
| **Strokes** | `LineWidth`, `NodeBorderWidth` |

Get a baseline set of variables for any built-in theme:

```csharp
ThemeVariables vars = ThemeManager.GetTheme(MermaidTheme.Forest);
```

---

## Layout

Layout engines are resolved by `DiagramType` and compute node positions and edge routes independently of any rendering surface.

```csharp
using MermaidNet.Core.Layout;

var engine = LayoutEngineFactory.GetRequiredEngine(DiagramType.Flowchart);

var layoutOptions = new LayoutOptions
{
    Direction        = LayoutDirection.LeftRight,
    NodeSpacingX     = 100f,
    NodeSpacingY     = 60f,
    NodePaddingX     = 16f,
    NodePaddingY     = 12f,
    EdgeRouting      = EdgeRouting.Spline,
    MinimizeCrossings = true,
    // Provide a platform-specific text measurer for accurate node sizing
    TextMeasurer     = text => new MermaidSize(text.Length * 7f, 20f)
};

DiagramLayout layout = await engine.ComputeLayoutAsync(diagram, layoutOptions);

Console.WriteLine(layout.ContentBounds);  // MermaidRect(x, y, w, h)

foreach (NodeLayout node in layout.Nodes.Values)
{
    Console.WriteLine($"{node.NodeId}: {node.Bounds}");
}

foreach (EdgeLayout edge in layout.Edges)
{
    Console.WriteLine($"{edge.SourceId} → {edge.TargetId}: {edge.RoutedPoints.Count} waypoints");
}
```

### LayoutOptions Reference

| Option | Default | Description |
|--------|---------|-------------|
| `Direction` | `TopDown` | Graph traversal direction |
| `EdgeRouting` | `Orthogonal` | `Straight`, `Orthogonal`, `Spline`, `BasisSpline` |
| `NodeSpacingX` | `50f` | Horizontal gap between nodes |
| `NodeSpacingY` | `50f` | Vertical gap between nodes |
| `NodePaddingX` | `16f` | Horizontal padding inside nodes |
| `NodePaddingY` | `12f` | Vertical padding inside nodes |
| `MinimizeCrossings` | `true` | Enable Sugiyama crossing reduction |
| `MinNodeWidth` | `40f` | Floor for auto-sized nodes |
| `MinNodeHeight` | `30f` | Floor for auto-sized nodes |
| `TextMeasurer` | `null` | Custom `Func<string, MermaidSize>` |

---

## Rendering

### RenderOptions

Control output dimensions, background, theme, and scale:

```csharp
var options = new RenderOptions
{
    Width         = 1200f,    // 0 = auto-fit content
    Height        = 800f,     // 0 = auto-fit content
    Padding       = 24f,
    Background    = MermaidColor.White,
    Theme         = MermaidTheme.Default,
    ThemeOverride = customTheme,  // overrides Theme when set
    Scale         = 2f            // @2x for high-DPI export
};
```

### Custom Renderer

Implement `IDiagramRenderer` and `IRenderContext` to target any surface (e.g., PDF, canvas, image):

```csharp
public sealed class MyRenderer : IDiagramRenderer
{
    public DiagramType DiagramType => DiagramType.Flowchart;

    public ValueTask<DiagramLayout> RenderAsync(
        DiagramModel diagram,
        IRenderContext context,
        RenderOptions options,
        CancellationToken cancellationToken = default)
    {
        // Use context.DrawRect, context.DrawText, context.DrawLine, etc.
        context.DrawText("Hello", new MermaidPoint(10, 10), new TextStyle { FontSize = 14f });
        return ValueTask.FromResult(new DiagramLayout());
    }
}
```

### IRenderContext Primitives

| Method | Description |
|--------|-------------|
| `DrawRect` | Filled/stroked rectangle |
| `DrawRoundRect` | Rectangle with corner radii |
| `DrawEllipse` | Filled/stroked ellipse |
| `DrawLine` | Single line segment |
| `DrawPolyline` | Multi-segment polyline |
| `DrawPolygon` | Closed filled/stroked polygon |
| `DrawBezier` | Cubic Bézier curve |
| `DrawPath` | Composite path (`RenderPath`) |
| `DrawArrowHead` | Typed arrowhead at a point |
| `DrawText` | Text with alignment and wrapping |
| `MeasureText` | Returns `MermaidSize` for a string |
| `DrawImage` | Embed raw image bytes |
| `Save` / `Restore` | Push/pop transform state |
| `Translate` / `Scale` / `Rotate` | Transform the current matrix |
| `ClipRect` | Set a rectangular clipping region |
| `Clear` | Fill with a background color |

---

## API Reference

### MermaidParser

```csharp
// MermaidNet.Core.Parsing
DiagramModel          MermaidParser.Parse(string source)
bool                  MermaidParser.TryParse(string source, out DiagramModel? model, out ParseError? error)
DiagramType           MermaidParser.DetectType(string source)
```

### Diagram Models

All diagram models inherit from `DiagramModel`:

```csharp
abstract class DiagramModel
{
    DiagramType  Type        { get; }
    string?      Title       { get; set; }
    FrontMatter? FrontMatter { get; set; }
    DiagramConfig? Config    { get; set; }
    string?      SourceText  { get; set; }
}
```

Concrete types per diagram:

| Model | Namespace | Key Members |
|-------|-----------|-------------|
| `FlowchartDiagram` | `…Models.Flowchart` | `Direction`, `Nodes`, `Edges`, `Subgraphs`, `ClassDefs` |
| `SequenceDiagram` | `…Models.Sequence` | `Participants`, `Elements`, `AutoNumber` |
| `ClassDiagram` | `…Models.Class` | `Classes`, `Relationships`, `Namespaces` |
| `StateDiagram` | `…Models.State` | `States`, `Transitions`, `InitialState`, `FinalStates`, `IsV2` |
| `ErDiagram` | `…Models.Er` | `Entities`, `Relationships` |
| `GanttDiagram` | `…Models.Gantt` | `Sections`, `DateFormat`, `AxisFormat`, `ExcludeWeekends` |
| `PieDiagram` | `…Models.Pie` | `Sections`, `ShowData` |

### Flowchart Details

```csharp
var fc = (FlowchartDiagram)MermaidParser.Parse(source);

// Nodes
FlowchartNode node = fc.Nodes["A"];
node.Label      // display text
node.Shape      // NodeShape enum
node.Style      // NodeStyle (fill, stroke, etc.)
node.CssClasses // applied classDef names
node.ClickTarget
node.Tooltip

// Edges
FlowchartEdge edge = fc.Edges[0];
edge.SourceId
edge.TargetId
edge.Label
edge.EdgeType    // Directed, Bidirectional, Undirected, SelfLoop
edge.TargetArrow // ArrowHeadType enum
edge.StrokeKind  // Solid, Dashed, Dotted, Thick, Invisible

// Subgraphs
FlowchartSubgraph sub = fc.Subgraphs["cluster1"];
sub.Label
sub.Nodes
sub.Edges
sub.Subgraphs    // nested

// ClassDefs
NodeStyle style = fc.ClassDefs["highlight"];
```

**Node Shapes:**

`Rectangle` · `RoundedRectangle` · `Stadium` · `Cylinder` · `Circle` · `Asymmetric` · `Rhombus` · `Hexagon` · `Parallelogram` · `ParallelogramAlt` · `Trapezoid` · `TrapezoidAlt` · `DoubleCircle` · `Subroutine` · `Card` · `LeanRight` · `LeanLeft` · `CrossCircle` · `BowTie`

### Sequence Diagram Details

```csharp
var seq = (SequenceDiagram)MermaidParser.Parse(source);

seq.AutoNumber           // autonumber keyword present
seq.Participants         // List<SequenceParticipant>
seq.Elements             // List<object> — SequenceMessage | SequenceNote | SequenceFragment

// Participant
participant.Id
participant.Label
participant.Shape        // "actor" or "participant"

// Message
msg.FromId
msg.ToId
msg.Label
msg.ArrowType            // SolidFilled, DashedOpen, etc.
msg.Activates
msg.Deactivates

// Fragment (loop, alt, opt, par, critical, break, rect)
fragment.Type
fragment.Elements

// Note
note.Position            // "left", "right", "over"
note.ParticipantId
note.Text
```

### Class Diagram Details

```csharp
var cd = (ClassDiagram)MermaidParser.Parse(source);

ClassModel cls = cd.Classes["Animal"];
cls.IsAbstract
cls.IsInterface
cls.Classifier           // "<<interface>>", "<<abstract>>"
cls.Members              // List<ClassMember>
cls.Note

// Member
member.Name
member.Type
member.Visibility        // Public, Private, Protected, Package
member.IsMethod
member.Parameters
member.IsStatic
member.IsAbstract

// Relationship
rel.SourceId
rel.TargetId
rel.Type                 // Inheritance, Composition, Aggregation, Association, etc.
rel.SourceCardinality
rel.TargetCardinality
rel.Label
```

### Gantt Diagram Details

```csharp
var gantt = (GanttDiagram)MermaidParser.Parse(source);
gantt.DateFormat          // e.g. "YYYY-MM-DD"
gantt.AxisFormat
gantt.TickInterval
gantt.ExcludeWeekends

foreach (GanttSection section in gantt.Sections)
{
    foreach (GanttTask task in section.Tasks)
    {
        task.Id
        task.Description
        task.Status       // NotStarted, Done, Active, Critical, Milestone
        task.Start        // DateTimeOffset?
        task.End          // DateTimeOffset?
    }
}
```

### State Diagram Details

```csharp
var sd = (StateDiagram)MermaidParser.Parse(source);
sd.IsV2
sd.InitialState
sd.FinalStates

StateModel state = sd.States["Idle"];
state.IsComposite
state.NestedStates
state.InternalTransitions

StateTransition t = sd.Transitions[0];
t.SourceId
t.TargetId
t.Label
```

### ER Diagram Details

```csharp
var er = (ErDiagram)MermaidParser.Parse(source);

ErEntity entity = er.Entities["Customer"];
entity.Attributes        // List<ErAttribute>

ErAttribute attr = entity.Attributes[0];
attr.Type                // e.g. "int"
attr.Name
attr.Key                 // "PK", "FK", etc.

ErRelationship rel = er.Relationships[0];
rel.LeftEntity
rel.RightEntity
rel.LeftCardinality
rel.RightCardinality
rel.Label
```

### Color & Geometry Primitives

```csharp
// MermaidColor
var red   = MermaidColor.Parse("#ff0000");
var rgba  = MermaidColor.FromBytes(255, 128, 0, 200);
var color = new MermaidColor(0.5f, 0.5f, 0.5f, 1f);
color.ToHex();       // "#808080ff"
color.ToCssRgba();   // "rgba(128,128,128,1.00)"
color.WithAlpha(0.5f);

// MermaidPoint
var p = new MermaidPoint(100f, 200f);
p.DistanceTo(other);
p.MidpointTo(other);
p.Translate(10f, -5f);

// MermaidRect
var r = new MermaidRect(0f, 0f, 400f, 300f);
r.Center;            // MermaidPoint(200, 150)
r.Right;             // 400
r.Bottom;            // 300
r.Inflate(10f, 10f);
r.Translate(50f, 0f);
r.Contains(point);
r.Intersects(other);
MermaidRect.FromCorners(topLeft, bottomRight);
MermaidRect.Centered(center, 200f, 100f);
```

### FillStyle & StrokeStyle

```csharp
// Fills
FillStyle.Solid(MermaidColor.Blue);
new FillStyle
{
    Color = MermaidColor.Parse("#4f46e5"),
    Kind  = FillKind.LinearGradient,
    GradientEndColor = MermaidColor.Parse("#7c3aed"),
    GradientAngle    = 135f
};

// Strokes
StrokeStyle.Solid(MermaidColor.Black, width: 2f);
StrokeStyle.Dashed(MermaidColor.Gray, width: 1f);
new StrokeStyle
{
    Color       = MermaidColor.Red,
    Width       = 1.5f,
    Kind        = StrokeKind.Dotted,
    DashPattern = new[] { 4f, 4f },
    Cap         = LineCap.Round,
    Join        = LineJoin.Round
};
```

### RenderPath

Build composite paths for custom shapes:

```csharp
var path = new RenderPath()
    .MoveTo(0f, 0f)
    .LineTo(100f, 0f)
    .CubicTo(100f, 50f, 50f, 100f, 0f, 100f)
    .Close();

context.DrawPath(path, FillStyle.Solid(MermaidColor.Blue), StrokeStyle.Solid(MermaidColor.Black));
```

---

## Architecture

```
src/
├── MermaidNet.Core                     (net9.0)
│   ├── Common/         MermaidColor, MermaidPoint, MermaidRect, MermaidSize
│   │                   MermaidTheme, ThemeVariables, ThemeManager, ThemeBuilder
│   ├── Models/         DiagramModel, DiagramType, NodeModel, EdgeModel
│   │                   + per-diagram types (Flowchart, Sequence, Class, State, …)
│   ├── Parsing/        MermaidLexer, MermaidParser, DiagramTypeDetector
│   │                   ParseError, ParseException
│   ├── Layout/         ILayoutEngine, LayoutOptions, DiagramLayout, LayoutEngineFactory
│   │                   Sugiyama engine + specialised engines per diagram type
│   └── Rendering/      IRenderContext, IDiagramRenderer, RenderOptions
│                       FillStyle, StrokeStyle, TextStyle, RenderPath, ArrowHeadType
│                       RendererFactory + renderer implementations for all types
│
├── MermaidNet.Rendering.Maui           (net9.0-android/ios/maccatalyst/windows)
│   ├── SkiaRenderContext.cs   IRenderContext → SKCanvas
│   ├── MermaidSKView.cs       SKCanvasView + pan/zoom gestures
│   └── MauiExtensions.cs      UseMermaidNet() app builder extension
│
└── MermaidNet.Rendering.Blazor         (net9.0, Razor Class Library)
    ├── SvgRenderContext.cs    IRenderContext → SVG string
    └── MermaidView.razor      Razor component rendering inline <svg>
```

**Key design decisions:**

- **`IRenderContext`** decouples all diagram logic from platform-specific drawing APIs
- **`ILayoutEngine`** / **`IDiagramRenderer`** are `ValueTask`-based for zero allocation on synchronous paths
- **`RendererFactory`** and **`LayoutEngineFactory`** provide O(1) lookup by `DiagramType`
- **Pidgin** parser combinators keep grammar definitions readable and compositional
- **Nullable reference types** are enabled throughout; the public API is fully annotated

---

## Samples

Two reference applications ship with the repository:

### MAUI Sample (`samples/MermaidNet.Sample.Maui`)

A three-tab app running on Android, iOS, Mac Catalyst, and Windows:

| Tab | Description |
|-----|-------------|
| **Gallery** | Browse 15 embedded `.mmd` files covering all diagram types |
| **Editor** | Live editor with real-time preview and error display |
| **Themes** | Side-by-side comparison of all five built-in themes |

### Blazor Sample (`samples/MermaidNet.Sample.Blazor`)

A three-page Blazor Server app:

| Page | Description |
|------|-------------|
| **Gallery** | Embedded example diagrams for all supported types |
| **Editor** | Monaco-style textarea with 300 ms debounced live preview |
| **Themes** | Theme showcase rendered via `SvgRenderContext` |

---

## Contributing

See [docs/contributing.md](docs/contributing.md) for guidelines. Issues and pull requests are welcome.

---

## Documentation

- [Supported Diagram Types](docs/supported-diagrams.md)
- [Theming Guide](docs/theming.md)
- [Architecture Decisions](docs/architecture-decisions.md)
- [Changelog](CHANGELOG.md)

---

## License

MIT — see [LICENSE](LICENSE)
