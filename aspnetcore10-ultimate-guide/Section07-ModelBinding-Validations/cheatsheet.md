# Section 07 — Model Binding and Validations: MVC and Web API · Cheat Sheet

| Symbol / Concept | Meaning |
|------------------|---------|
| `[FromRoute]` | Bind from route values. |
| `[FromQuery]` | Bind from query string. |
| `[FromForm]` | Bind from form fields. |
| `[FromBody]` | Bind from JSON request body. |
| `[FromHeader]` | Bind from HTTP header. |
| `ModelState.IsValid` | Check validation result. |
| `[Required]` | Field cannot be null. |
| `[StringLength(50)]` | Limit length. |
| `[Range(1,100)]` | Numeric range. |
| `[RegularExpression(...)]` | Pattern match. |
| `FluentValidation` | Rule-based fluent validators. |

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
// Tiny end-to-end example for Model Binding and Validations: MVC and Web API
// minimal example here
```
