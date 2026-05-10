# Section 25 — Identity, Authorization, Security: MVC and Web API · Cheat Sheet

| Symbol / Concept | Meaning |
|------------------|---------|
| `AddIdentity<TUser, TRole>()` | Register Identity services. |
| `UserManager<T>` | Manage users. |
| `SignInManager<T>` | Sign in/out. |
| `[Authorize]` | Require authenticated user. |
| `[Authorize(Roles="X")]` | Role-based. |
| `[Authorize(Policy="X")]` | Policy-based. |
| `AntiForgeryToken` | CSRF protection. |
| `UseHsts / UseHttpsRedirection` | Force HTTPS. |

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
// Tiny end-to-end example for Identity, Authorization, Security: MVC and Web API
// minimal example here
```
