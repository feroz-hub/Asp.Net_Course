# Section 07 — Model Binding and Validations: MVC and Web API

> **Lectures:** 23  |  **Duration:** 3hr 59min

## Learning Objectives

- Understand model binding from route, query, body, header, and form.
- Apply [FromX] attributes correctly for clarity.
- Validate models using Data Annotations.
- Build custom validation attributes.
- Integrate FluentValidation as an alternative.

## Topics Covered

- Model binding sources
- [FromBody]
- [FromQuery]
- [FromRoute]
- [FromForm]
- Custom model binders
- Data Annotations
- FluentValidation
- ModelState
- Custom validators

## Key Concepts

This section dives into **Model Binding and Validations: MVC and Web API** in ASP.NET Core 10. The material follows a *concept → demo → practice* loop:

1. **Concept** — short theory grounded in the official docs.
2. **Demo** — instructor walkthrough you should re-type, never copy-paste.
3. **Practice** — see [`practice/`](./practice/) and complete every exercise in [`practice/exercises.md`](./practice/exercises.md).

Use the [`cheatsheet.md`](./cheatsheet.md) as a quick reference and capture personal observations in [`notes.md`](./notes.md).

## Lecture List

1. Model binding basics
2. Binding sources
3. [FromRoute]
4. [FromQuery]
5. [FromForm]
6. [FromBody]
7. [FromHeader]
8. Complex object binding
9. Custom model binder
10. ModelState
11. Data Annotations: Required, StringLength, Range
12. RegularExpression, EmailAddress, Phone
13. Compare attribute
14. Custom validation attribute
15. IValidatableObject
16. Validation in API vs MVC
17. Client-side validation
18. Remote validation
19. FluentValidation intro
20. FluentValidation rules
21. FluentValidation registration
22. Localizing validation messages
23. Putting it together

## Interview Questions

1. What is model binding?
2. Difference between [FromBody] and [FromForm]?
3. Default binding source for action parameters?
4. What is ModelState?
5. How do you write a custom model binder?
6. What are the most common Data Annotations?
7. How do you create a custom validation attribute?
8. Difference between Data Annotations and FluentValidation?
9. What is IValidatableObject?
10. How does client-side validation work?

## Resources

- [Microsoft Docs — ASP.NET Core](https://learn.microsoft.com/aspnet/core)
- [.NET 10 release notes](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-10)
- Course Q&A on Udemy
- Add your own links here

---
> **Tip:** Don't move on until you can answer every interview question above *out loud* without notes.
