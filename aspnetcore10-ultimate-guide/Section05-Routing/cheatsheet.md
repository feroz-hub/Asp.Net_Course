# Section 05 — Routing: MVC and Web API · Cheat Sheet

| Symbol / Concept | Meaning |
|------------------|---------|
| `UseRouting` | Adds endpoint matching middleware. |
| `UseEndpoints` | Executes matched endpoint (auto-added). |
| `MapControllerRoute` | Conventional route registration. |
| `[Route("...")]` | Attribute route on controller/action. |
| `{id:int}` | Constraint - integer. |
| `{slug:alpha}` | Constraint - alphabetic. |
| `{name:regex(...)}` | Constraint - regex. |
| `[controller]/[action]` | Token replacement. |

## ASCII Mental Model

```
URL → Route Match → Endpoint Selector → Action
```

## Common pitfalls

- Forgetting to register services in DI.
- Confusing similar-named APIs (e.g. `Use` vs `Run`).
- Skipping cleanup in async code.
- Not handling cancellation tokens.

## Speed-run snippet

```csharp
// Tiny end-to-end example for Routing: MVC and Web API
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
```
