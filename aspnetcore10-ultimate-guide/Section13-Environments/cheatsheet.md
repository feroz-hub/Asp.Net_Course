# Section 13 — Environments: MVC and Web API · Cheat Sheet

| Symbol / Concept | Meaning |
|------------------|---------|
| `ASPNETCORE_ENVIRONMENT` | Env var that selects environment. |
| `Development` | Default debug-friendly env. |
| `Staging` | Pre-prod. |
| `Production` | Live env. |
| `env.IsDevelopment()` | Check current env. |
| `appsettings.{env}.json` | Env-specific config overlay. |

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
// Tiny end-to-end example for Environments: MVC and Web API
// minimal example here
```
