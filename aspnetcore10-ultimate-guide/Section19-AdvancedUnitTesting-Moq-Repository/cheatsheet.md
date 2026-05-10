# Section 19 — Advanced Unit Testing: Moq & Repository Pattern · Cheat Sheet

| Symbol / Concept | Meaning |
|------------------|---------|
| `Mock<T>` | Create mock object. |
| `.Setup(x => x.M()).Returns(...)` | Stub a method. |
| `.Verify(x => x.M(), Times.Once)` | Assert call. |
| `It.IsAny<int>()` | Match any argument. |
| `It.Is<int>(i => i > 5)` | Match by predicate. |
| `AutoFixture` | Generates anonymous test data. |
| `Repository` | Encapsulates persistence per aggregate. |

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
// Tiny end-to-end example for Advanced Unit Testing: Moq & Repository Pattern
// minimal example here
```
