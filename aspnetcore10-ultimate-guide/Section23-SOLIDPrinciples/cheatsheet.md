# Section 23 — SOLID Principles: MVC and Web API · Cheat Sheet

| Symbol / Concept | Meaning |
|------------------|---------|
| `SRP` | One reason to change per class. |
| `OCP` | Open for extension, closed for modification. |
| `LSP` | Subtypes must be substitutable for base. |
| `ISP` | Many specific interfaces > one fat one. |
| `DIP` | Depend on abstractions, not concretions. |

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
// Tiny end-to-end example for SOLID Principles: MVC and Web API
// minimal example here
```
