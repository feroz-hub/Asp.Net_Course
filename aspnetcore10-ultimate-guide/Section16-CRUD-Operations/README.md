# Section 16 — CRUD Operations: MVC

> **Lectures:** 14  |  **Duration:** 2hr 56min

## Learning Objectives

- Implement Create, Read, Update, Delete in MVC.
- Handle form submissions safely (anti-forgery).
- Apply Post-Redirect-Get to avoid double-submits.
- Use Tag Helpers for forms.
- Surface validation errors gracefully.

## Topics Covered

- Full CRUD with MVC
- Form submissions
- Model binding
- Validation
- Redirect after post
- PRG pattern

## Key Concepts

This section dives into **CRUD Operations: MVC** in ASP.NET Core 10. The material follows a *concept → demo → practice* loop:

1. **Concept** — short theory grounded in the official docs.
2. **Demo** — instructor walkthrough you should re-type, never copy-paste.
3. **Practice** — see [`practice/`](./practice/) and complete every exercise in [`practice/exercises.md`](./practice/exercises.md).

Use the [`cheatsheet.md`](./cheatsheet.md) as a quick reference and capture personal observations in [`notes.md`](./notes.md).

## Lecture List

1. App overview
2. Create entity
3. List view
4. Details view
5. Create form
6. POST handler
7. Anti-forgery token
8. Edit form
9. Update logic
10. Delete confirm
11. Delete logic
12. Validation flow
13. Flash messages via TempData
14. PRG pattern

## Interview Questions

1. What is the PRG (Post-Redirect-Get) pattern?
2. Why is anti-forgery needed?
3. How do you implement CRUD in MVC?
4. How do you display flash messages after redirect?
5. What's the difference between asp-action and href in forms?
6. How do you preserve invalid input on validation error?
7. Why redirect after a successful POST?
8. How do you implement soft delete?
9. How does TempData survive a redirect?
10. How do you protect against over-posting?

## Resources

- [Microsoft Docs — ASP.NET Core](https://learn.microsoft.com/aspnet/core)
- [.NET 10 release notes](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-10)
- Course Q&A on Udemy
- Add your own links here

---
> **Tip:** Don't move on until you can answer every interview question above *out loud* without notes.
