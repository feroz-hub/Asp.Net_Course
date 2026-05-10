# Section 25 — Identity, Authorization, Security: MVC and Web API

> **Lectures:** 24  |  **Duration:** 5hr 3min

## Learning Objectives

- Add ASP.NET Core Identity to an app.
- Implement registration, login, logout flows.
- Use roles, claims, and policies.
- Configure cookie authentication.
- Mitigate common web vulnerabilities (XSS, CSRF, etc.).

## Topics Covered

- ASP.NET Core Identity
- User registration/login
- Roles
- Claims
- Policies
- [Authorize]
- Cookie auth
- JWT with Identity
- Data protection
- HTTPS
- CSRF

## Key Concepts

This section dives into **Identity, Authorization, Security: MVC and Web API** in ASP.NET Core 10. The material follows a *concept → demo → practice* loop:

1. **Concept** — short theory grounded in the official docs.
2. **Demo** — instructor walkthrough you should re-type, never copy-paste.
3. **Practice** — see [`practice/`](./practice/) and complete every exercise in [`practice/exercises.md`](./practice/exercises.md).

Use the [`cheatsheet.md`](./cheatsheet.md) as a quick reference and capture personal observations in [`notes.md`](./notes.md).

## Lecture List

1. Authentication vs Authorization
2. ASP.NET Core Identity overview
3. Add Identity packages
4. Identity DbContext
5. Register user
6. Login user
7. Logout
8. Email confirmation
9. Password reset
10. Roles
11. Claims
12. Policies
13. [Authorize]
14. AllowAnonymous
15. Cookie authentication
16. External providers (Google)
17. Data Protection API
18. HTTPS / HSTS
19. CSRF / Anti-forgery
20. XSS
21. Headers (CSP, X-Frame-Options)
22. Rate limiting
23. Account lockout
24. Best practices

## Interview Questions

1. What is ASP.NET Core Identity?
2. Difference between Authentication and Authorization?
3. What are Claims?
4. Difference between Roles and Policies?
5. What is cookie authentication?
6. What is the Data Protection API?
7. What is CSRF and how do you prevent it?
8. What is XSS and how do you prevent it?
9. How do you implement external login (e.g. Google)?
10. How do you implement account lockout?

## Resources

- [Microsoft Docs — ASP.NET Core](https://learn.microsoft.com/aspnet/core)
- [.NET 10 release notes](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-10)
- Course Q&A on Udemy
- Add your own links here

---
> **Tip:** Don't move on until you can answer every interview question above *out loud* without notes.
