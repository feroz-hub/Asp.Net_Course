# Section 31 — C# Essentials (Optional) · Cheat Sheet

| Symbol / Concept | Meaning |
|------------------|---------|
| `public static class X` | Hosts extension methods. |
| `this T param` | Marks first param as extension. |
| `record Person(...)` | Positional record. |
| `init` | Init-only property. |
| `is { Prop: > 5 }` | Pattern matching. |
| `IEnumerable<T>` | In-memory iteration. |
| `IQueryable<T>` | Translatable expressions (EF, Linq2Sql). |
| `async Task<T>` | Async method. |
| `CancellationToken` | Cooperative cancellation. |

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
// Tiny end-to-end example for C# Essentials (Optional)
// minimal example here
```
