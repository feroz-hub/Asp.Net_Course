# Section 02 — Getting Started: MVC and Web API · Cheat Sheet

| Symbol / Concept | Meaning |
|------------------|---------|
| `dotnet new web` | Create empty ASP.NET Core app. |
| `dotnet run` | Build & run app. |
| `dotnet watch` | Run with hot reload. |
| `Kestrel` | In-process cross-platform web server. |
| `launchSettings.json` | Defines local debug profiles (only used in dev). |
| `ASPNETCORE_URLS` | Env var to override listening URLs. |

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
// Tiny end-to-end example for Getting Started: MVC and Web API
// minimal example here
```
