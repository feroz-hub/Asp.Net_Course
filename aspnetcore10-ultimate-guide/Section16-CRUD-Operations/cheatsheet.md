# Section 16 — CRUD Operations: MVC · Cheat Sheet

| Symbol / Concept | Meaning |
|------------------|---------|
| `PRG` | POST → 303 Redirect → GET. |
| `[ValidateAntiForgeryToken]` | Protect form posts. |
| `@Html.AntiForgeryToken()` | Emit anti-forgery token. |
| `TempData` | One-redirect flash. |
| `ModelState.IsValid` | Pre-save check. |
| `RedirectToAction` | Post-success redirect. |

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
// Tiny end-to-end example for CRUD Operations: MVC
// minimal example here
```
