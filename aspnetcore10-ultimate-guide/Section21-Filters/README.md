# Section 21 — Filters: MVC and Web API

> **Lectures:** 29  |  **Duration:** 7hr 11min

## Learning Objectives

- Understand the filter pipeline and ordering.
- Build authorization, resource, action, exception, and result filters.
- Apply filters globally / per-controller / per-action.
- Use sync vs async filter interfaces.
- Distinguish filters from middleware.

## Topics Covered

- Authorization filters
- Resource filters
- Action filters
- Exception filters
- Result filters
- Filter pipeline order
- IActionFilter
- IAsyncActionFilter
- Global/controller/action scope
- Built-in filters

## Key Concepts

This section dives into **Filters: MVC and Web API** in ASP.NET Core 10. The material follows a *concept → demo → practice* loop:

1. **Concept** — short theory grounded in the official docs.
2. **Demo** — instructor walkthrough you should re-type, never copy-paste.
3. **Practice** — see [`practice/`](./practice/) and complete every exercise in [`practice/exercises.md`](./practice/exercises.md).

Use the [`cheatsheet.md`](./cheatsheet.md) as a quick reference and capture personal observations in [`notes.md`](./notes.md).

## Lecture List

1. Filter pipeline overview
2. Filter order
3. Authorization filters
4. Resource filters
5. Action filters - sync
6. Action filters - async
7. Result filters
8. Exception filters
9. Service vs TypeFilter vs ServiceFilter
10. Order property
11. Scopes
12. ActionExecutingContext
13. ActionExecutedContext
14. ResultExecutingContext
15. ExceptionContext
16. Built-in [Authorize]
17. Built-in [Consumes]
18. Built-in [Produces]
19. Custom logging filter
20. Custom timing filter
21. Global registration
22. Filters in API vs MVC
23. Filters vs Middleware
24. Endpoint filters (Minimal API)
25. Testing filters
26. Anti-patterns
27. Performance
28. Real-world examples
29. Wrap-up

## Interview Questions

1. What is the filter pipeline?
2. Difference between Middleware and Filters?
3. Order of filter types?
4. What is a resource filter?
5. How do you write an async action filter?
6. What is ServiceFilter vs TypeFilter?
7. How do filters compare to attributes?
8. How do you register a filter globally?
9. What's the difference between IExceptionFilter and global exception middleware?
10. Can filters short-circuit the pipeline?

## Resources

- [Microsoft Docs — ASP.NET Core](https://learn.microsoft.com/aspnet/core)
- [.NET 10 release notes](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-10)
- Course Q&A on Udemy
- Add your own links here

---
> **Tip:** Don't move on until you can answer every interview question above *out loud* without notes.
