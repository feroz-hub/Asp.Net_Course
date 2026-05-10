# Section 28 — Angular and CORS

> **Lectures:** 16  |  **Duration:** 2hr 36min

## Learning Objectives

- Understand the same-origin policy and CORS.
- Configure CORS in ASP.NET Core.
- Call ASP.NET Core APIs from Angular.
- Handle preflight requests.
- Debug common CORS errors.

## Topics Covered

- CORS policy
- AllowSpecificOrigin
- Angular HttpClient
- Calling Web API from Angular

## Key Concepts

This section dives into **Angular and CORS** in ASP.NET Core 10. The material follows a *concept → demo → practice* loop:

1. **Concept** — short theory grounded in the official docs.
2. **Demo** — instructor walkthrough you should re-type, never copy-paste.
3. **Practice** — see [`practice/`](./practice/) and complete every exercise in [`practice/exercises.md`](./practice/exercises.md).

Use the [`cheatsheet.md`](./cheatsheet.md) as a quick reference and capture personal observations in [`notes.md`](./notes.md).

## Lecture List

1. Same-origin policy
2. What is CORS?
3. Preflight requests
4. AddCors / UseCors
5. Default policy
6. Named policy
7. AllowAnyOrigin pitfalls
8. AllowCredentials
9. Angular project setup
10. HttpClientModule
11. GET request
12. POST request
13. Error handling
14. Interceptors
15. Environment files
16. Putting it together

## Interview Questions

1. What is CORS?
2. What is a preflight request?
3. How do you configure CORS in ASP.NET Core?
4. Difference between AllowAnyOrigin and SetIsOriginAllowed?
5. Can you allow credentials with AllowAnyOrigin?
6. What headers does the browser send for CORS?
7. What is the OPTIONS method?
8. How do you debug a CORS error?
9. Where does UseCors go in the pipeline?
10. What is an Angular HTTP interceptor?

## Resources

- [Microsoft Docs — ASP.NET Core](https://learn.microsoft.com/aspnet/core)
- [.NET 10 release notes](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-10)
- Course Q&A on Udemy
- Add your own links here

---
> **Tip:** Don't move on until you can answer every interview question above *out loud* without notes.
