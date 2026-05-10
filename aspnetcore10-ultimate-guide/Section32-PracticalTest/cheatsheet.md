# Section 32 — Practical Test · Cheat Sheet

| Symbol / Concept | Meaning |
|------------------|---------|
| `Plan` | Sketch architecture before coding. |
| `Domain first` | Model entities, then use cases. |
| `Tests` | Unit + integration. |
| `Security` | AuthN, AuthZ, validation. |
| `Observability` | Logs, metrics, errors. |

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
// Tiny end-to-end example for Practical Test
// minimal example here
```
