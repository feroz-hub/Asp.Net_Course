# Section 18 — Entity Framework Core: MVC and Web API

> **Lectures:** 28  |  **Duration:** 6hr 22min

## Learning Objectives

- Model a database with DbContext + DbSet<T>.
- Use Code First with migrations.
- Configure relationships (1:1, 1:N, M:N).
- Query data using LINQ-to-Entities.
- Optimize EF Core queries (AsNoTracking, projection, eager/lazy loading).

## Topics Covered

- DbContext
- DbSet
- Code First
- Migrations
- LINQ queries
- Relationships
- Fluent API
- Seeding
- Async operations
- Stored procedures

## Key Concepts

This section dives into **Entity Framework Core: MVC and Web API** in ASP.NET Core 10. The material follows a *concept → demo → practice* loop:

1. **Concept** — short theory grounded in the official docs.
2. **Demo** — instructor walkthrough you should re-type, never copy-paste.
3. **Practice** — see [`practice/`](./practice/) and complete every exercise in [`practice/exercises.md`](./practice/exercises.md).

Use the [`cheatsheet.md`](./cheatsheet.md) as a quick reference and capture personal observations in [`notes.md`](./notes.md).

## Lecture List

1. EF Core overview
2. Install EF Core packages
3. DbContext + DbSet
4. Connection strings
5. Code First model
6. Initial migration
7. Update database
8. Insert data
9. Read data
10. Update data
11. Delete data
12. LINQ basics
13. LINQ method syntax
14. Filtering & projection
15. Eager loading (Include)
16. Lazy loading
17. Explicit loading
18. AsNoTracking
19. 1:1 relationship
20. 1:N relationship
21. M:N relationship
22. Fluent API
23. Data annotations vs Fluent
24. Seeding data
25. Async APIs
26. Stored procedures
27. Raw SQL
28. Best practices

## Interview Questions

1. What is DbContext?
2. What is the difference between Code First and Database First?
3. What is a migration?
4. Difference between eager, lazy, and explicit loading?
5. What is AsNoTracking() and when to use it?
6. How do you configure a many-to-many relationship in EF Core?
7. Difference between Add, Attach, Update?
8. What is the change tracker?
9. How do you call a stored procedure with EF Core?
10. Async vs sync EF Core methods?

## Resources

- [Microsoft Docs — ASP.NET Core](https://learn.microsoft.com/aspnet/core)
- [.NET 10 release notes](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-10)
- Course Q&A on Udemy
- Add your own links here

---
> **Tip:** Don't move on until you can answer every interview question above *out loud* without notes.
