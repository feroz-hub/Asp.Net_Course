# Section 20 — Logging and Serilog: MVC and Web API

> **Lectures:** 19  |  **Duration:** 2hr 34min

## Learning Objectives

- Use ILogger<T> via DI.
- Pick the right log level for each event.
- Replace built-in logging with Serilog.
- Write structured logs to Console, File, and Seq.
- Enrich logs with context (user, request id).

## Topics Covered

- ILogger<T>
- Log levels
- Built-in providers
- Serilog setup
- Structured logging
- Sinks
- Log enrichment

## Key Concepts

This section dives into **Logging and Serilog: MVC and Web API** in ASP.NET Core 10. The material follows a *concept → demo → practice* loop:

1. **Concept** — short theory grounded in the official docs.
2. **Demo** — instructor walkthrough you should re-type, never copy-paste.
3. **Practice** — see [`practice/`](./practice/) and complete every exercise in [`practice/exercises.md`](./practice/exercises.md).

Use the [`cheatsheet.md`](./cheatsheet.md) as a quick reference and capture personal observations in [`notes.md`](./notes.md).

## Lecture List

1. Logging in ASP.NET Core
2. ILogger<T>
3. Log levels
4. Built-in providers
5. Filtering
6. Scopes
7. Why Serilog?
8. Install Serilog
9. Serilog config
10. Console sink
11. File sink
12. Seq sink
13. Structured templates
14. Enrichers
15. Request logging middleware
16. Correlation Id
17. Filtering noisy logs
18. Performance
19. Best practices

## Interview Questions

1. What are log levels in ASP.NET Core?
2. What is structured logging?
3. What is Serilog?
4. Difference between ILogger and ILogger<T>?
5. What are sinks in Serilog?
6. What is log enrichment?
7. What is a logging scope?
8. How do you configure Serilog from appsettings.json?
9. How does request logging middleware work?
10. How do you correlate logs across requests?

## Resources

- [Microsoft Docs — ASP.NET Core](https://learn.microsoft.com/aspnet/core)
- [.NET 10 release notes](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-10)
- Course Q&A on Udemy
- Add your own links here

---
> **Tip:** Don't move on until you can answer every interview question above *out loud* without notes.
