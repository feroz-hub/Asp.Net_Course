# Section 21 — Filters: MVC and Web API · Cheat Sheet

| Symbol / Concept | Meaning |
|------------------|---------|
| `Authorization` | Runs first, can short-circuit. |
| `Resource` | Wraps everything else, near pipeline. |
| `Action` | Around action method execution. |
| `Exception` | Catches unhandled exceptions in action. |
| `Result` | Around IActionResult execution. |
| `[ServiceFilter(typeof(X))]` | Resolved from DI. |
| `[TypeFilter(typeof(X))]` | Created with parameters via DI. |

## ASCII Mental Model

```
AuthZ → Resource → Action → Result
                  ↑↓ Exception filters
```

## Common pitfalls

- Forgetting to register services in DI.
- Confusing similar-named APIs (e.g. `Use` vs `Run`).
- Skipping cleanup in async code.
- Not handling cancellation tokens.

## Speed-run snippet

```csharp
// Tiny end-to-end example for Filters: MVC and Web API
[ServiceFilter(typeof(LoggingFilter))]
public IActionResult Index() => View();
```
