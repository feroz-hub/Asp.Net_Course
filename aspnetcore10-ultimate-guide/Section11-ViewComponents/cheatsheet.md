# Section 11 — View Components: MVC · Cheat Sheet

| Symbol / Concept | Meaning |
|------------------|---------|
| `ViewComponent` | Base class with View() helper. |
| `InvokeAsync(...)` | Convention method to render. |
| `Views/Shared/Components/Name/Default.cshtml` | Default view location. |
| `<vc:cart-summary />` | Tag-helper form. |
| `@await Component.InvokeAsync("X", new { p = 1 })` | Inline invocation. |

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
// Tiny end-to-end example for View Components: MVC
// minimal example here
```
