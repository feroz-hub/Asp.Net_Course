# Section 04 — Middleware: MVC and Web API · Cheat Sheet

| Symbol / Concept | Meaning |
|------------------|---------|
| `app.Use` | Adds middleware that may call next(). |
| `app.Run` | Terminal middleware, never calls next(). |
| `app.Map` | Branches the pipeline by path. |
| `app.MapWhen` | Branches based on predicate. |
| `app.UseWhen` | Branches but rejoins main pipeline. |
| `IMiddleware` | DI-friendly factory-based middleware. |
| `Order` | Exception → HSTS → HTTPS → Static → Routing → CORS → Auth → AuthZ → Endpoints. |

## ASCII Mental Model

```
Request → [Mw1] → [Mw2] → [Mw3] → Endpoint
           ↑                       ↓
           └────── Response ────────┘
```

## Common pitfalls

- Forgetting to register services in DI.
- Confusing similar-named APIs (e.g. `Use` vs `Run`).
- Skipping cleanup in async code.
- Not handling cancellation tokens.

## Speed-run snippet

```csharp
// Tiny end-to-end example for Middleware: MVC and Web API
app.Use(async (ctx, next) => { /* before */ await next(); /* after */ });
```
