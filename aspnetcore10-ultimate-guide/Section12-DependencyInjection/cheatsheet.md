# Section 12 — Dependency Injection: MVC and Web API · Cheat Sheet

| Symbol / Concept | Meaning |
|------------------|---------|
| `Transient` | New instance every request. |
| `Scoped` | One per HTTP request. |
| `Singleton` | One per app. |
| `AddTransient<I,T>()` | Register transient. |
| `AddScoped<I,T>()` | Register scoped. |
| `AddSingleton<I,T>()` | Register singleton. |
| `[FromServices]` | Inject into action method. |
| `IServiceProvider` | Service locator (use sparingly). |

## ASCII Mental Model

```
Request → DI Scope created → Services injected → Disposed at end
```

## Common pitfalls

- Forgetting to register services in DI.
- Confusing similar-named APIs (e.g. `Use` vs `Run`).
- Skipping cleanup in async code.
- Not handling cancellation tokens.

## Speed-run snippet

```csharp
// Tiny end-to-end example for Dependency Injection: MVC and Web API
builder.Services.AddScoped<IClock, SystemClock>();
```
