# ErrorHandlingDemo — Practice for Section 22

This is a starter project for the **Error Handling: MVC and Web API** section. Use it to experiment with concepts as you watch the lectures.

## How to run

```bash
cd practice/ErrorHandlingDemo
dotnet run
```

## Exercises

- [ ] Configure UseExceptionHandler('/Error') and a custom Error view.
- [ ] Implement IExceptionHandler returning ProblemDetails for /api/*.
- [ ] Add a custom 404 page via UseStatusCodePagesWithReExecute.

## Where to look in the docs
- https://learn.microsoft.com/aspnet/core
- https://learn.microsoft.com/dotnet/csharp/

## What "done" looks like

- The project compiles (`dotnet build`).
- Each exercise above is checked off.
- You wrote a one-paragraph reflection in [`../notes.md`](../notes.md).
