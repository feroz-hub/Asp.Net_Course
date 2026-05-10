# Section 29 — JWT & Web API Authentication

> **Lectures:** 14  |  **Duration:** 4hr 10min

## Learning Objectives

- Understand the parts of a JWT.
- Generate signed JWTs in ASP.NET Core.
- Validate JWTs via JwtBearerAuthentication.
- Implement refresh tokens.
- Secure endpoints by role/policy.

## Topics Covered

- JWT structure
- JwtBearerAuthentication
- Token generation
- Refresh tokens
- Claims in JWT
- Securing endpoints

## Key Concepts

This section dives into **JWT & Web API Authentication** in ASP.NET Core 10. The material follows a *concept → demo → practice* loop:

1. **Concept** — short theory grounded in the official docs.
2. **Demo** — instructor walkthrough you should re-type, never copy-paste.
3. **Practice** — see [`practice/`](./practice/) and complete every exercise in [`practice/exercises.md`](./practice/exercises.md).

Use the [`cheatsheet.md`](./cheatsheet.md) as a quick reference and capture personal observations in [`notes.md`](./notes.md).

## Lecture List

1. What is JWT?
2. Header / Payload / Signature
3. Symmetric vs asymmetric signing
4. Generating JWTs
5. JwtBearerAuthentication
6. TokenValidationParameters
7. Claims
8. Login endpoint
9. Protect endpoints
10. Refresh tokens
11. Logout / revocation
12. Storing tokens (cookie vs localStorage)
13. Common pitfalls
14. Wrap-up

## Interview Questions

1. What is JWT?
2. What are the 3 parts of a JWT token?
3. What is a refresh token?
4. Symmetric vs asymmetric JWT signing?
5. Why is the secret never embedded in the token?
6. How do you revoke a JWT?
7. Where should you store JWTs in a SPA?
8. What is TokenValidationParameters?
9. Difference between cookies and JWTs for auth?
10. What are common JWT mistakes?

## Resources

- [Microsoft Docs — ASP.NET Core](https://learn.microsoft.com/aspnet/core)
- [.NET 10 release notes](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-10)
- Course Q&A on Udemy
- Add your own links here

---
> **Tip:** Don't move on until you can answer every interview question above *out loud* without notes.
