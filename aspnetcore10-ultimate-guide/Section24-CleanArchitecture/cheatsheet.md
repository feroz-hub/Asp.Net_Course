# Section 24 — Clean Architecture: MVC and Web API · Cheat Sheet

| Symbol / Concept | Meaning |
|------------------|---------|
| `Domain` | Entities + value objects (no deps). |
| `Application` | Use cases / interfaces (depends on Domain). |
| `Infrastructure` | EF, file IO, HTTP, etc. |
| `Presentation` | MVC / API / UI. |
| `Dependency Rule` | Source code dependencies point inward only. |

## ASCII Mental Model

```
[Domain] ← [Application] ← [Infrastructure]
                              ← [Presentation]
```

## Common pitfalls

- Forgetting to register services in DI.
- Confusing similar-named APIs (e.g. `Use` vs `Run`).
- Skipping cleanup in async code.
- Not handling cancellation tokens.

## Speed-run snippet

```csharp
// Tiny end-to-end example for Clean Architecture: MVC and Web API
// minimal example here
```
