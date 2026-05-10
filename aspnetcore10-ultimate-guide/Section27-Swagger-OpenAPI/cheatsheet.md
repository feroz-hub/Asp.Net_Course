# Section 27 — Swagger / OpenAPI · Cheat Sheet

| Symbol / Concept | Meaning |
|------------------|---------|
| `AddSwaggerGen` | Register OpenAPI generator. |
| `UseSwagger` | Serve /swagger/v1/swagger.json. |
| `UseSwaggerUI` | Interactive UI. |
| `[ProducesResponseType(typeof(...))]` | Document responses. |
| `AddSecurityDefinition` | Define JWT scheme. |
| `AddSecurityRequirement` | Apply scheme to ops. |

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
// Tiny end-to-end example for Swagger / OpenAPI
// minimal example here
```
