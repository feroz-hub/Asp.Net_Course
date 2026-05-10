# Section 30 — Minimal API · Cheat Sheet

| Symbol / Concept | Meaning |
|------------------|---------|
| `app.MapGet("/x", () => ...)` | Define GET endpoint. |
| `MapPost / Put / Delete / Patch` | Other verbs. |
| `Results.Ok(obj)` | Return 200. |
| `TypedResults.NotFound()` | Strongly-typed result. |
| `MapGroup("/api")` | Route group. |
| `AddEndpointFilter` | Add filter to endpoint. |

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
// Tiny end-to-end example for Minimal API
app.MapGet("/api/ping", () => Results.Ok("pong"));
```
