# Section 29 — JWT & Web API Authentication · Cheat Sheet

| Symbol / Concept | Meaning |
|------------------|---------|
| `AddAuthentication(JwtBearerDefaults...)` | Register scheme. |
| `AddJwtBearer` | Configure validation. |
| `TokenValidationParameters` | Issuer/Audience/Lifetime/Key checks. |
| `JwtSecurityToken` | Build a token. |
| `WriteToken` | Serialize JWT. |
| `[Authorize]` | Require valid token. |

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
// Tiny end-to-end example for JWT & Web API Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
```
