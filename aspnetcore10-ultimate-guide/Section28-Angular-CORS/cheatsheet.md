# Section 28 — Angular and CORS · Cheat Sheet

| Symbol / Concept | Meaning |
|------------------|---------|
| `AddCors` | Register CORS services. |
| `UseCors(policy)` | Apply policy in pipeline. |
| `AddPolicy("X", b => b.WithOrigins(...))` | Define policy. |
| `AllowCredentials` | Send cookies on cross-origin. |
| `Preflight` | OPTIONS request from browser. |
| `Access-Control-Allow-Origin` | Server response header. |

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
// Tiny end-to-end example for Angular and CORS
// minimal example here
```
