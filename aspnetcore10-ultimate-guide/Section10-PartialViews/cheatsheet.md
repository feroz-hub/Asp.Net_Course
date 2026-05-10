# Section 10 — Partial Views: MVC · Cheat Sheet

| Symbol / Concept | Meaning |
|------------------|---------|
| `Html.Partial` | Returns IHtmlContent (string-based). |
| `Html.RenderPartial` | Writes directly to response, no buffer. |
| `Html.PartialAsync` | Async preferred variant. |
| `<partial name="_X" />` | Tag helper form (preferred today). |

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
// Tiny end-to-end example for Partial Views: MVC
// minimal example here
```
