# Section 26 — ASP.NET Core Web API · Cheat Sheet

| Symbol / Concept | Meaning |
|------------------|---------|
| `[ApiController]` | Conventions for APIs. |
| `ControllerBase` | API controllers don't need View(). |
| `ActionResult<T>` | Strongly-typed result. |
| `[ProducesResponseType]` | Document response types. |
| `ProblemDetails` | Standard error body. |
| `ApiVersion` | Versioning via URL/header. |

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
// Tiny end-to-end example for ASP.NET Core Web API
// minimal example here
```
