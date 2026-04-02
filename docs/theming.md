# Theming

MermaidNet ships five built-in themes that match the official Mermaid.js colour palettes.

## Available Themes

| Theme | `MermaidTheme` value | Description |
|-------|----------------------|-------------|
| Default | `MermaidTheme.Default` | Light grey palette, blue edges — matches Mermaid's `default` |
| Dark | `MermaidTheme.Dark` | Dark background, high-contrast fills |
| Forest | `MermaidTheme.Forest` | Green-tinted palette |
| Neutral | `MermaidTheme.Neutral` | Monochrome grey palette |
| Base | `MermaidTheme.Base` | Minimal, customisation-friendly base palette |

## Using Themes

### Blazor

```razor
<MermaidView Source="@source" Theme="MermaidTheme.Dark" />
```

### MAUI

```xml
<mermaid:MermaidSKView Source="{Binding Source}" Theme="Dark" />
```

```csharp
// Code-behind
myView.Theme = MermaidTheme.Forest;
```

### Programmatic (Core)

```csharp
var opts = new RenderOptions { Theme = MermaidTheme.Neutral, Width = 800, Height = 600 };
var renderer = RendererFactory.GetRequiredRenderer(model.Type);
var ctx = new SvgRenderContext(opts.Width, opts.Height);
await renderer.RenderAsync(model, ctx, opts);
string svg = ctx.ToSvgString();
```

## Theme Resolution

Themes are resolved in `MermaidThemeResolver.Resolve(MermaidTheme)`, which returns a
`ThemePalette` record containing:

- `Background` — canvas/SVG background colour
- `NodeFill` — default node fill
- `NodeStroke` — default node border
- `NodeText` — default text colour
- `EdgeStroke` — edge/arrow colour
- `AccentFill` / `AccentStroke` — secondary colours for alternate node styles
- `ClassFill` / `ClassStroke` — colours for class diagram boxes
- `SequenceActorFill` — sequence diagram actor box fill
- `SectionFill` / `SectionAlt` — Gantt / Journey section bands

Each renderer uses the palette to select draw-call colours rather than hard-coding values.
