# Section 13 — Environments: MVC and Web API

> **Lectures:** 7  |  **Duration:** 59 min

## Learning Objectives

- Understand the role of environments.
- Set ASPNETCORE_ENVIRONMENT in different ways.
- Use IWebHostEnvironment in code.
- Use environment-specific appsettings files.
- Branch middleware/UI per environment.

## Topics Covered

- Development/Staging/Production
- ASPNETCORE_ENVIRONMENT
- IWebHostEnvironment
- Environment-specific configuration

## Key Concepts

This section dives into **Environments: MVC and Web API** in ASP.NET Core 10. The material follows a *concept → demo → practice* loop:

1. **Concept** — short theory grounded in the official docs.
2. **Demo** — instructor walkthrough you should re-type, never copy-paste.
3. **Practice** — see [`practice/`](./practice/) and complete every exercise in [`practice/exercises.md`](./practice/exercises.md).

Use the [`cheatsheet.md`](./cheatsheet.md) as a quick reference and capture personal observations in [`notes.md`](./notes.md).

## Lecture List

1. What is an environment?
2. Default environments
3. ASPNETCORE_ENVIRONMENT variable
4. IWebHostEnvironment
5. appsettings.{Environment}.json
6. Per-env middleware (UseDeveloperExceptionPage)
7. Environment tag helper

## Interview Questions

1. How does ASP.NET Core determine the current environment?
2. What are the default environment names?
3. What is IWebHostEnvironment?
4. How do environment-specific appsettings files work?
5. What is UseDeveloperExceptionPage?
6. How do you branch middleware by environment?
7. What is the <environment> tag helper?
8. How do you set ASPNETCORE_ENVIRONMENT in production?
9. Difference between IWebHostEnvironment and IHostEnvironment?
10. Can you create custom environment names?

## Resources

- [Microsoft Docs — ASP.NET Core](https://learn.microsoft.com/aspnet/core)
- [.NET 10 release notes](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-10)
- Course Q&A on Udemy
- Add your own links here

---
> **Tip:** Don't move on until you can answer every interview question above *out loud* without notes.
