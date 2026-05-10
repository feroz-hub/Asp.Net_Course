# Section 15 — xUnit Testing: MVC and Web API

> **Lectures:** 33  |  **Duration:** 6hr

## Learning Objectives

- Write idiomatic xUnit unit tests with [Fact] and [Theory].
- Use FluentAssertions for readable assertions.
- Test ASP.NET Core controllers and services.
- Run integration tests with WebApplicationFactory.
- Use in-memory EF Core for fast tests.

## Topics Covered

- xUnit fundamentals
- Fact/Theory
- Arrange-Act-Assert
- FluentAssertions
- Testing controllers
- Testing services
- Integration tests
- WebApplicationFactory
- In-memory database

## Key Concepts

This section dives into **xUnit Testing: MVC and Web API** in ASP.NET Core 10. The material follows a *concept → demo → practice* loop:

1. **Concept** — short theory grounded in the official docs.
2. **Demo** — instructor walkthrough you should re-type, never copy-paste.
3. **Practice** — see [`practice/`](./practice/) and complete every exercise in [`practice/exercises.md`](./practice/exercises.md).

Use the [`cheatsheet.md`](./cheatsheet.md) as a quick reference and capture personal observations in [`notes.md`](./notes.md).

## Lecture List

1. Why test?
2. Test pyramid
3. xUnit setup
4. [Fact]
5. [Theory] + [InlineData]
6. [Theory] + MemberData
7. Arrange-Act-Assert
8. FluentAssertions
9. Test fixture (IClassFixture)
10. Collection fixtures
11. Mocking basics
12. Testing a service
13. Testing a controller
14. Testing model validation
15. Testing filters
16. Custom WebApplicationFactory
17. Integration testing endpoints
18. EF Core in-memory
19. Sqlite in-memory
20. Test data builders
21. Snapshot testing
22. Code coverage
23. Test categories
24. Continuous test runner
25. Naming conventions
26. Bug-driven testing
27. TDD vs BDD
28. Refactoring under tests
29. Avoiding flakiness
30. Parallelization
31. Logging in tests
32. Best practices
33. Wrap-up

## Interview Questions

1. What is xUnit?
2. Difference between [Fact] and [Theory]?
3. What is the AAA pattern?
4. What is FluentAssertions?
5. Difference between unit and integration testing?
6. What is WebApplicationFactory?
7. How do you isolate tests from the database?
8. What is a test fixture?
9. How do xUnit and NUnit differ?
10. How do you run tests in parallel?

## Resources

- [Microsoft Docs — ASP.NET Core](https://learn.microsoft.com/aspnet/core)
- [.NET 10 release notes](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-10)
- Course Q&A on Udemy
- Add your own links here

---
> **Tip:** Don't move on until you can answer every interview question above *out loud* without notes.
