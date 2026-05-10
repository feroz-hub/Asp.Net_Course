# Section 19 — Advanced Unit Testing: Moq & Repository Pattern

> **Lectures:** 24  |  **Duration:** 5hr 48min

## Learning Objectives

- Implement a generic repository pattern.
- Mock dependencies with Moq.
- Write expressive verifications and setups.
- Use AutoFixture to reduce boilerplate test data.
- Write integration tests using mocked external services.

## Topics Covered

- Repository pattern
- IRepository<T>
- Moq framework
- Mocking dependencies
- Testing with mocks
- AutoFixture

## Key Concepts

This section dives into **Advanced Unit Testing: Moq & Repository Pattern** in ASP.NET Core 10. The material follows a *concept → demo → practice* loop:

1. **Concept** — short theory grounded in the official docs.
2. **Demo** — instructor walkthrough you should re-type, never copy-paste.
3. **Practice** — see [`practice/`](./practice/) and complete every exercise in [`practice/exercises.md`](./practice/exercises.md).

Use the [`cheatsheet.md`](./cheatsheet.md) as a quick reference and capture personal observations in [`notes.md`](./notes.md).

## Lecture List

1. Why the repository pattern?
2. Generic IRepository<T>
3. EF Core implementation
4. Service layer
5. Unit of Work
6. Moq introduction
7. Setup / Returns
8. Verify
9. Callback
10. It.IsAny / It.Is
11. Mocking async methods
12. Mocking properties
13. Strict vs Loose
14. AutoFixture
15. AutoFixture + Moq
16. Test data builders
17. Fixture customization
18. Mocking IConfiguration
19. Mocking ILogger
20. Mocking HttpClient
21. Integration vs unit
22. When NOT to mock
23. Anti-patterns
24. Wrap-up

## Interview Questions

1. What is the Repository Pattern?
2. Why mock dependencies in unit tests?
3. What is Moq?
4. Difference between Setup and Verify?
5. What is a Strict mock vs a Loose mock?
6. What is AutoFixture?
7. How do you mock an HttpClient?
8. What is Unit of Work?
9. When should you NOT mock?
10. What is the difference between Mock<T> and Stub?

## Resources

- [Microsoft Docs — ASP.NET Core](https://learn.microsoft.com/aspnet/core)
- [.NET 10 release notes](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-10)
- Course Q&A on Udemy
- Add your own links here

---
> **Tip:** Don't move on until you can answer every interview question above *out loud* without notes.
