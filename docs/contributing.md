# Contributing to MermaidNet

Thank you for your interest in contributing!

## Branch Strategy

```
main          — stable release branch; tagged on every publish
development   — integration branch; all features merge here first
feature/*     — individual feature branches branched from development
```

## Getting Started

```bash
git clone https://github.com/mermaidnet/mermaidnet
cd mermaidnet
dotnet restore
dotnet build
dotnet test tests/MermaidNet.Core.Tests/
dotnet test tests/MermaidNet.Rendering.Blazor.Tests/
```

## Adding a New Diagram Type

1. **Token**: add a `KwMyDiagram` entry to `TokenType.cs` and a keyword mapping in `MermaidLexer._keywords`.
2. **Model**: create `src/MermaidNet.Core/Models/MyDiagram/MyDiagram.cs` inheriting `DiagramModel`.
3. **Parser**: implement `IDiagramParser` in `Parsing/Parsers/MyDiagramParser.cs`; register it in `MermaidParser`.
4. **Layout engine**: implement `ILayoutEngine` in `Layout/Engines/MyDiagramLayoutEngine.cs`; register in `LayoutEngineFactory`.
5. **Renderer**: implement `IDiagramRenderer` in `Rendering/Renderers/MyDiagramRenderer.cs`; register in `RendererFactory`.
6. **Tests**: add theory cases to `ParserTests`, `LayoutEngineTests`, and `RendererTests`.

## Commit Style

Follow [Conventional Commits](https://www.conventionalcommits.org/):

```
feat(parser): add Treemap diagram support
fix(layout): reverse topological sort order in LayerAssignment
test(blazor): add bunit tests for MermaidView theme switching
docs: update supported diagram types table
chore(ci): upgrade to .NET 9
```

## Pull Request Checklist

- [ ] All existing tests pass (`dotnet test`)
- [ ] New code is covered by at least one test
- [ ] XML doc comments on all new `public` members
- [ ] No new build warnings introduced
- [ ] `CHANGELOG.md` updated under `[Unreleased]`

## Code Style

The project uses `.editorconfig` for consistent formatting.
Run `dotnet format` before submitting your PR.
