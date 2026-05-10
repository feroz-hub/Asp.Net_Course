# Section 15 — xUnit Testing: MVC and Web API · Cheat Sheet

| Symbol / Concept | Meaning |
|------------------|---------|
| `[Fact]` | Single test. |
| `[Theory]` | Parameterized test. |
| `[InlineData(...)]` | Inline data row. |
| `[MemberData(nameof(X))]` | Static data source. |
| `Assert.Equal / NotEqual` | xUnit assert API. |
| `FluentAssertions` | x.Should().Be(y). |
| `IClassFixture<T>` | Per-class shared fixture. |
| `WebApplicationFactory` | Boots TestServer for integration tests. |
| `UseInMemoryDatabase("name")` | EF in-memory provider. |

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
// Tiny end-to-end example for xUnit Testing: MVC and Web API
// minimal example here
```
