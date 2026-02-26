# Architecture Decisions

## ADR-001: Parser Library — Pidgin

**Decision:** Use [Pidgin](https://github.com/benjamin-hodgson/Pidgin) (v3.x) for parser combinators.

**Rationale:**
- Pure .NET, no code generation step at build time
- Targets `netstandard2.0` — compatible with all our TFMs
- Composable, type-safe parser combinators in C#
- Good error messages with position info
- Actively maintained

**Alternatives considered:**
- ANTLR4 — powerful but requires build tooling and `.g4` grammar files compiled at build time
- Sprache — older, fewer features than Pidgin
- Hand-written recursive descent — would work but more effort than Pidgin

---

## ADR-002: Layout Engine — Custom Sugiyama

**Decision:** Implement the Sugiyama layered layout algorithm from scratch for DAG-based diagrams (flowchart, class, state, ER, requirement). Provide specialized layout engines for all other diagram types.

**Rationale:**
- Zero external dependencies in the core library
- Full control over spacing, direction, and label placement
- Mermaid's layout needs are well-defined per diagram type

**Alternatives considered:**
- Microsoft MSAGL — mature, MIT licensed, but adds a large transitive dependency to the core package
- QuikGraph — provides graph data structures but not layout

---

## ADR-003: MAUI Rendering — SkiaSharp via SKCanvasView

**Decision:** Use `SKCanvasView` (CPU) as primary control, with `MermaidGLView` based on `SKGLView` as a GPU-accelerated variant.

**Rationale:**
- SkiaSharp is the de-facto standard for cross-platform 2D graphics in .NET MAUI
- `SKCanvasView` works on all 4 MAUI platforms without native view code
- `IRenderContext` wraps `SKCanvas` cleanly — no platform leakage into core
- SkiaSharp 3.x uses the modern `SKFont` API (text properties on `SKPaint` are deprecated)

---

## ADR-004: Blazor Rendering — SVG String Builder

**Decision:** Render diagrams as inline SVG using an `SvgRenderContext` that builds an SVG string server-side, then inject it as `@((MarkupString)svg)`.

**Rationale:**
- Zero JS interop required for basic rendering
- Works identically on Blazor Server and Blazor WASM
- SVG is DOM-native — elements are accessible, selectable, and styleable
- Optional JS module added only for pan/zoom and accurate text measurement
- Much simpler than maintaining a canvas-drawing JS bridge

---

## ADR-005: Core Library Target Frameworks

**Decision:** `netstandard2.0;net8.0`

**Rationale:**
- `netstandard2.0` ensures compatibility with any consumer, including .NET Framework 4.6.1+
- `net8.0` enables modern C# features, AOT-safe APIs, and better performance
- All dependencies (Pidgin) also target `netstandard2.0`

---

## ADR-006: Theming System

**Decision:** Implement all ~80 Mermaid CSS variable equivalents as a `ThemeVariables` record, with 5 built-in themes matching Mermaid's: Default, Dark, Forest, Neutral, Base.

**Rationale:**
- Matches Mermaid's theming model exactly — users get familiar results
- Fully platform-agnostic — no CSS, just typed color/font properties
- Extensible via `ThemeBuilder` fluent API
