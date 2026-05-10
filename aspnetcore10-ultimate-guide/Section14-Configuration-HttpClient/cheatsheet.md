# Section 14 — Configuration & HttpClient: MVC and Web API · Cheat Sheet

| Symbol / Concept | Meaning |
|------------------|---------|
| `IConfiguration` | Read config values/sections. |
| `Configure<T>(section)` | Register options binding. |
| `IOptions<T>` | Singleton, never reloaded. |
| `IOptionsSnapshot<T>` | Per-request, reloaded. |
| `IOptionsMonitor<T>` | Long-lived w/ change notifications. |
| `AddHttpClient<TClient>` | Register typed client. |
| `IHttpClientFactory` | Pooled handlers, no socket leak. |
| `dotnet user-secrets` | Manage local dev secrets. |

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
// Tiny end-to-end example for Configuration & HttpClient: MVC and Web API
// minimal example here
```
