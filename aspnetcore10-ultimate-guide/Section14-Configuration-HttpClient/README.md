# Section 14 — Configuration & HttpClient: MVC and Web API

> **Lectures:** 17  |  **Duration:** 2hr 49min

## Learning Objectives

- Read configuration from JSON, env vars, secrets, command line.
- Bind configuration to strongly-typed POCOs via IOptions<T>.
- Manage user secrets in development.
- Use IHttpClientFactory for resilient HTTP calls.
- Distinguish basic, named, and typed HttpClients.

## Topics Covered

- appsettings.json
- IConfiguration
- Options pattern
- Environment variables
- Secrets
- HttpClient
- IHttpClientFactory
- Named/typed clients

## Key Concepts

This section dives into **Configuration & HttpClient: MVC and Web API** in ASP.NET Core 10. The material follows a *concept → demo → practice* loop:

1. **Concept** — short theory grounded in the official docs.
2. **Demo** — instructor walkthrough you should re-type, never copy-paste.
3. **Practice** — see [`practice/`](./practice/) and complete every exercise in [`practice/exercises.md`](./practice/exercises.md).

Use the [`cheatsheet.md`](./cheatsheet.md) as a quick reference and capture personal observations in [`notes.md`](./notes.md).

## Lecture List

1. Configuration providers
2. appsettings.json
3. Hierarchical config
4. IConfiguration
5. GetSection / GetValue<T>
6. Options pattern (IOptions, IOptionsSnapshot, IOptionsMonitor)
7. User Secrets
8. Environment variables
9. Command line args
10. Reloading config
11. HttpClient pitfalls
12. IHttpClientFactory
13. Basic usage
14. Named clients
15. Typed clients
16. Polly resilience (intro)
17. Best practices

## Interview Questions

1. What is the Options pattern?
2. Difference between IOptions, IOptionsSnapshot, IOptionsMonitor?
3. What problem does IHttpClientFactory solve?
4. Difference between named and typed HttpClient?
5. How do User Secrets work?
6. Order of configuration providers?
7. How do environment variables override appsettings?
8. How do you reload configuration without restart?
9. What is socket exhaustion?
10. How do you add Polly retry to HttpClient?

## Resources

- [Microsoft Docs — ASP.NET Core](https://learn.microsoft.com/aspnet/core)
- [.NET 10 release notes](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-10)
- Course Q&A on Udemy
- Add your own links here

---
> **Tip:** Don't move on until you can answer every interview question above *out loud* without notes.
