# Section 20 — Logging and Serilog: MVC and Web API · Cheat Sheet

| Symbol / Concept | Meaning |
|------------------|---------|
| `Trace` | Most verbose. |
| `Debug` | Dev-only diagnostics. |
| `Information` | Normal app flow. |
| `Warning` | Unexpected but handled. |
| `Error` | Failure of one operation. |
| `Critical` | App-wide failure. |
| `Serilog.AspNetCore` | ASP.NET Core integration. |
| `WriteTo.Console / File / Seq` | Sinks. |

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
// Tiny end-to-end example for Logging and Serilog: MVC and Web API
// minimal example here
```
