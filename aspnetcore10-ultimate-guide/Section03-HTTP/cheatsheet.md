# Section 03 — HTTP: MVC and Web API · Cheat Sheet

| Symbol / Concept | Meaning |
|------------------|---------|
| `GET` | Retrieve resource. Safe + idempotent. |
| `POST` | Create resource. Not idempotent. |
| `PUT` | Replace resource. Idempotent. |
| `PATCH` | Partial update. Not necessarily idempotent. |
| `DELETE` | Remove resource. Idempotent. |
| `200 OK` | Success. |
| `201 Created` | Resource created. |
| `204 No Content` | Success, no body. |
| `400 Bad Request` | Client validation error. |
| `401 Unauthorized` | Auth required. |
| `403 Forbidden` | Authenticated but not allowed. |
| `404 Not Found` | Resource missing. |
| `500 Internal Server Error` | Unhandled server-side exception. |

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
// Tiny end-to-end example for HTTP: MVC and Web API
// minimal example here
```
