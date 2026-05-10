# Section 06 — Controllers & IActionResult: MVC and Web API · Cheat Sheet

| Symbol / Concept | Meaning |
|------------------|---------|
| `Controller` | Base class for MVC controllers. |
| `ControllerBase` | Base for Web API controllers (no view support). |
| `View()` | Returns ViewResult. |
| `Json(obj)` | Returns JsonResult. |
| `Content("...")` | Returns ContentResult. |
| `File(bytes, mime)` | Returns FileResult. |
| `Redirect(url)` | Returns RedirectResult. |
| `RedirectToAction(...)` | Redirect to action by name. |
| `Ok() / BadRequest() / NotFound()` | Common HTTP-status helpers. |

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
// Tiny end-to-end example for Controllers & IActionResult: MVC and Web API
public IActionResult Index() => Ok(new { ok = true });
```
