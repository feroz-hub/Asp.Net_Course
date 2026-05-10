# Section 09 — Layout Views: MVC · Cheat Sheet

| Symbol / Concept | Meaning |
|------------------|---------|
| `@RenderBody()` | Renders the child view's body. |
| `@RenderSection("name", required: false)` | Renders an optional named section. |
| `@section name { ... }` | Defines section in child view. |
| `Layout = "_Layout"` | Set layout per view. |
| `Layout = null` | Disable layout (e.g. for partials). |

## ASCII Mental Model

```
Concept → Code → Test → Refactor
```

## Common pitfalls

- Forgetting to register services in DI.
- Confusing similar-named APIs (e.g. `Use` vs `Run`).
- Skipping cleanup in async code.
- Not handling cancellation tokens.

## Speed-run snippet

```csharp
// Tiny end-to-end example for Layout Views: MVC
// minimal example here
```
