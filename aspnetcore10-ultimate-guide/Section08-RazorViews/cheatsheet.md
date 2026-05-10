# Section 08 — Razor Views: MVC · Cheat Sheet

| Symbol / Concept | Meaning |
|------------------|---------|
| `@model T` | Strongly-typed view model declaration. |
| `ViewData["k"]` | Dictionary-based, request scope. |
| `ViewBag.K` | Dynamic, request scope. |
| `TempData["k"]` | Survives one redirect. |
| `_ViewStart.cshtml` | Common code per view (e.g. Layout). |
| `_ViewImports.cshtml` | @using, @addTagHelper, @inject. |
| `@section` | Inject content into named layout section. |
| `Html.Raw` | Render unencoded HTML (be careful). |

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
// Tiny end-to-end example for Razor Views: MVC
// minimal example here
```
