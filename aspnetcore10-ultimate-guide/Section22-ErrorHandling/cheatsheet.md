# Section 22 — Error Handling: MVC and Web API · Cheat Sheet

| Symbol / Concept | Meaning |
|------------------|---------|
| `UseDeveloperExceptionPage` | Verbose stack trace - dev only. |
| `UseExceptionHandler` | Centralized prod error handler. |
| `ProblemDetails` | RFC 7807 error format for APIs. |
| `UseStatusCodePagesWithReExecute` | Re-execute pipeline for 4xx/5xx. |
| `IExceptionHandler` | Modern (NET 8+) hook for custom handling. |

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
// Tiny end-to-end example for Error Handling: MVC and Web API
// minimal example here
```
