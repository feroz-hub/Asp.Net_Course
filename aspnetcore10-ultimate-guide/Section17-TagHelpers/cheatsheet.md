# Section 17 — Tag Helpers: MVC · Cheat Sheet

| Symbol / Concept | Meaning |
|------------------|---------|
| `asp-controller / asp-action` | Generate URLs in form/anchor. |
| `asp-for` | Bind input to model property. |
| `asp-validation-for` | Field-level validation msg. |
| `asp-validation-summary` | Form-level summary. |
| `environment` | Render content per env. |
| `cache` | Server-side fragment caching. |
| `[HtmlTargetElement]` | Define custom tag helper target. |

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
// Tiny end-to-end example for Tag Helpers: MVC
// minimal example here
```
