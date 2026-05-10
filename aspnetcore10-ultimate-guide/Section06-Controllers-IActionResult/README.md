# Section 06 — Controllers & IActionResult: MVC and Web API

> **Lectures:** 14  |  **Duration:** 2hr 32min

## Learning Objectives

- Create controllers and action methods.
- Return all flavors of IActionResult and understand them.
- Choose between ActionResult<T> and IActionResult.
- Understand model binding from action parameters.
- Implement file/redirect/status results.

## Topics Covered

- Controller base class
- Action methods
- IActionResult types
- ContentResult
- JsonResult
- ViewResult

## Key Concepts

This section dives into **Controllers & IActionResult: MVC and Web API** in ASP.NET Core 10. The material follows a *concept → demo → practice* loop:

1. **Concept** — short theory grounded in the official docs.
2. **Demo** — instructor walkthrough you should re-type, never copy-paste.
3. **Practice** — see [`practice/`](./practice/) and complete every exercise in [`practice/exercises.md`](./practice/exercises.md).

Use the [`cheatsheet.md`](./cheatsheet.md) as a quick reference and capture personal observations in [`notes.md`](./notes.md).

## Lecture List

1. What is a controller?
2. Controller base class
3. Action methods
4. IActionResult overview
5. ContentResult
6. JsonResult
7. ViewResult
8. FileResult
9. RedirectResult / RedirectToActionResult
10. StatusCodeResult
11. OkResult / BadRequestResult / NotFoundResult
12. ActionResult<T>
13. Async action methods
14. Convention vs ApiController

## Interview Questions

1. What is IActionResult?
2. Difference between IActionResult and ActionResult<T>?
3. When would you return ContentResult vs ViewResult?
4. What is JsonResult? When to use it?
5. How do you return a file from an action?
6. What is the difference between Ok() and Json()?
7. What does NotFound() do under the hood?
8. Why use async action methods?
9. What is [ApiController] and what does it enable?
10. How does model binding feed action parameters?

## Resources

- [Microsoft Docs — ASP.NET Core](https://learn.microsoft.com/aspnet/core)
- [.NET 10 release notes](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-10)
- Course Q&A on Udemy
- Add your own links here

---
> **Tip:** Don't move on until you can answer every interview question above *out loud* without notes.
