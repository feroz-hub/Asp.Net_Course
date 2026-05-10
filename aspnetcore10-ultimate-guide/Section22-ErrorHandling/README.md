# Section 22 — Error Handling: MVC and Web API

> **Lectures:** 7  |  **Duration:** 59min

## Learning Objectives

- Configure UseDeveloperExceptionPage in Dev.
- Use UseExceptionHandler in Production.
- Return RFC7807 ProblemDetails for APIs.
- Handle 404 with UseStatusCodePagesWithReExecute.
- Build a custom IExceptionHandler.

## Topics Covered

- UseExceptionHandler
- UseDeveloperExceptionPage
- ProblemDetails
- Custom error pages
- 404 handling

## Key Concepts

This section dives into **Error Handling: MVC and Web API** in ASP.NET Core 10. The material follows a *concept → demo → practice* loop:

1. **Concept** — short theory grounded in the official docs.
2. **Demo** — instructor walkthrough you should re-type, never copy-paste.
3. **Practice** — see [`practice/`](./practice/) and complete every exercise in [`practice/exercises.md`](./practice/exercises.md).

Use the [`cheatsheet.md`](./cheatsheet.md) as a quick reference and capture personal observations in [`notes.md`](./notes.md).

## Lecture List

1. Error handling overview
2. UseDeveloperExceptionPage
3. UseExceptionHandler
4. ProblemDetails
5. Status code pages
6. Custom error pages
7. IExceptionHandler

## Interview Questions

1. How do you handle exceptions globally in ASP.NET Core?
2. What is ProblemDetails?
3. Difference between UseExceptionHandler and UseDeveloperExceptionPage?
4. What is UseStatusCodePagesWithReExecute?
5. What is IExceptionHandler?
6. How do you customize 404 in MVC?
7. How do filters compare to global exception handling?
8. How do you log exceptions globally?
9. What's the role of HostingEnvironment in error handling?
10. How do you map exceptions to status codes?

## Resources

- [Microsoft Docs — ASP.NET Core](https://learn.microsoft.com/aspnet/core)
- [.NET 10 release notes](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-10)
- Course Q&A on Udemy
- Add your own links here

---
> **Tip:** Don't move on until you can answer every interview question above *out loud* without notes.
