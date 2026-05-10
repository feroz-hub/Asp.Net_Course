# Section 12 — Dependency Injection: MVC and Web API

> **Lectures:** 17  |  **Duration:** 2hr 37min

## Learning Objectives

- Understand DI container fundamentals in ASP.NET Core.
- Differentiate Transient, Scoped, and Singleton lifetimes.
- Use constructor and method injection.
- Register services with extension methods.
- Resolve services via IServiceProvider when needed.

## Topics Covered

- DI container
- Service lifetimes
- Constructor injection
- Method injection
- IServiceCollection
- IServiceProvider

## Key Concepts

This section dives into **Dependency Injection: MVC and Web API** in ASP.NET Core 10. The material follows a *concept → demo → practice* loop:

1. **Concept** — short theory grounded in the official docs.
2. **Demo** — instructor walkthrough you should re-type, never copy-paste.
3. **Practice** — see [`practice/`](./practice/) and complete every exercise in [`practice/exercises.md`](./practice/exercises.md).

Use the [`cheatsheet.md`](./cheatsheet.md) as a quick reference and capture personal observations in [`notes.md`](./notes.md).

## Lecture List

1. What is DI?
2. DI principles and benefits
3. IServiceCollection
4. Transient lifetime
5. Scoped lifetime
6. Singleton lifetime
7. Constructor injection
8. [FromServices] / Method injection
9. Registering interfaces & impls
10. Multiple implementations
11. Replacing services
12. Captive dependency problem
13. Validation on build
14. Service descriptor
15. Scoped in Singleton problem
16. Custom DI container (intro)
17. Best practices

## Interview Questions

1. What is dependency injection?
2. Difference between Transient, Scoped, and Singleton?
3. What is captive dependency?
4. What is IServiceCollection?
5. What is IServiceProvider?
6. How does ASP.NET Core resolve constructor parameters?
7. What is method injection ([FromServices])?
8. How do you register multiple implementations of one interface?
9. Can a Singleton depend on a Scoped service? Why not?
10. What is the difference between TryAddSingleton and AddSingleton?

## Resources

- [Microsoft Docs — ASP.NET Core](https://learn.microsoft.com/aspnet/core)
- [.NET 10 release notes](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-10)
- Course Q&A on Udemy
- Add your own links here

---
> **Tip:** Don't move on until you can answer every interview question above *out loud* without notes.
