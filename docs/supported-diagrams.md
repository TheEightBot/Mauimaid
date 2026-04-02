# Supported Diagram Types

MermaidNet supports all 23+ official Mermaid diagram types.
Each diagram is parsed into a typed model, laid out by a dedicated engine,
and rendered through the platform's `IRenderContext`.

## Full Support

| Type | Keyword | Notes |
|------|---------|-------|
| Flowchart / Graph | `flowchart`, `graph` | TD / LR / BT / RL directions, all node shapes, edge labels |
| Sequence Diagram | `sequenceDiagram` | Participants, messages, notes, loops, alt/opt/par/break/critical fragments |
| Class Diagram | `classDiagram` | Inheritance, composition, associations, method/field annotations |
| State Diagram | `stateDiagram-v2` | Composite states, history, fork/join, concurrent regions |
| ER Diagram | `erDiagram` | Cardinality, relationship labels, entity attribute blocks |
| User Journey | `journey` | Sections, tasks, actor scores |
| Gantt Chart | `gantt` | Sections, tasks, milestones, date formatting, dependencies |
| Pie Chart | `pie` | Labels, values, `showData` mode |
| Quadrant Chart | `quadrantChart` | X/Y axis labels, quadrant labels, point plotting |
| Requirement Diagram | `requirementDiagram` | Requirements, elements, relationships |
| GitGraph | `gitGraph` | Branches, commits (with `id:/msg:/tag:/type:`), merges |
| C4 Context | `C4Context` | Person, System, Rel |
| C4 Container | `C4Container` | Container, SystemDb, Boundary |
| C4 Component | `C4Component` | Component |
| C4 Dynamic | `C4Dynamic` | Dynamic flow |
| C4 Deployment | `C4Deployment` | Deployment nodes |
| Mindmap | `mindmap` | Root node, nested children, shapes (`()`, `(())`, `[]`, `{{}}`) |
| Timeline | `timeline` | Title, sections/periods, events |
| ZenUML | `zenuml` | Parsed as generic model; rendering deferred |
| Sankey Diagram | `sankey-beta` | CSV-style link definitions `A,B,value` |
| XY Chart | `xychart-beta` | Bar and line series, named/numeric axes |
| Block Diagram | `block-beta` | Blocks, links |
| Packet Diagram | `packet-beta` | Bit-field ranges with labels |
| Kanban | `kanban` | Columns and task items |
| Architecture | `architecture-beta` | Services, groups, edges |
| Radar Chart | `radar-beta` | Axes, data series |
| Treemap | `treemap-beta` | Nested value tree |

## Front Matter

All diagram types support YAML front matter:

```
---
title: My Diagram
config:
  theme: dark
---
flowchart LR
    A --> B
```

The `title` key is exposed on every `DiagramModel.Title` property.

## Parser Behaviour

- **Lenient** — unknown tokens are silently skipped rather than throwing
- **Case-insensitive** keywords (`flowchart` / `Flowchart` / `FLOWCHART`)
- **Compound keywords** (`sankey-beta`, `xychart-beta`, etc.) recognised as single tokens
- `MermaidParser.TryParse` returns `false` + an error object on failure instead of throwing
