# Section 04 — Middleware: MVC and Web API

> **Lectures:** 12  |  **Duration:** 1hr 29min

## Learning Objectives

- Understand what middleware is and how the pipeline executes.
- Differentiate Run / Use / Map / MapWhen / UseWhen.
- Author inline, class-based, and conventional middleware.
- Order middleware correctly (auth, static files, routing, endpoints).
- Build a re-usable middleware extension method.

## Topics Covered

- Middleware pipeline
- app.Run
- app.Use
- Custom middleware class
- Custom middleware extensions
- Conventional middleware
- UseWhen
- Order of middleware

## Key Concepts

This section dives into **Middleware: MVC and Web API** in ASP.NET Core 10. The material follows a *concept → demo → practice* loop:

1. **Concept** — short theory grounded in the official docs.
2. **Demo** — instructor walkthrough you should re-type, never copy-paste.
3. **Practice** — see [`practice/`](./practice/) and complete every exercise in [`practice/exercises.md`](./practice/exercises.md).

Use the [`cheatsheet.md`](./cheatsheet.md) as a quick reference and capture personal observations in [`notes.md`](./notes.md).

## Lecture List

1. What is middleware?
2. Request delegate basics
3. app.Run vs app.Use
4. Building a middleware chain
5. Custom middleware class
6. IMiddleware interface
7. Conventional middleware
8. Extension methods for middleware
9. Map and MapWhen
10. UseWhen branching
11. Middleware order best practices
12. Built-in middleware tour

## Interview Questions

1. What is middleware in ASP.NET Core?
2. Difference between app.Run, app.Use and app.Map?
3. What is the difference between Map and UseWhen?
4. Why does middleware order matter?
5. What is the IMiddleware interface?
6. How do you create a custom middleware?
7. What is the difference between conventional and factory-based middleware?
8. Where in the pipeline should authentication go?
9. Can you skip the rest of the pipeline? How?
10. How do you write reusable extension methods for middleware?

## Resources

- [Microsoft Docs — ASP.NET Core](https://learn.microsoft.com/aspnet/core)
- [.NET 10 release notes](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-10)
- Course Q&A on Udemy
- Add your own links here

---
> **Tip:** Don't move on until you can answer every interview question above *out loud* without notes.
