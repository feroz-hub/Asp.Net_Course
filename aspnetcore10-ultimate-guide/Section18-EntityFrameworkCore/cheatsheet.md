# Section 18 — Entity Framework Core: MVC and Web API · Cheat Sheet

| Symbol / Concept | Meaning |
|------------------|---------|
| `DbContext` | Unit of work + identity map. |
| `DbSet<T>` | Collection per entity. |
| `Add-Migration / dotnet ef migrations add` | Create migration. |
| `Update-Database / dotnet ef database update` | Apply migration. |
| `Include` | Eager load related. |
| `AsNoTracking` | Read-only fast query. |
| `HasOne / HasMany / WithMany` | Fluent relationships. |
| `FromSqlRaw / ExecuteSqlRaw` | Raw SQL escape hatch. |

## ASCII Mental Model

```
DbContext → ChangeTracker → DbSet<T> → SQL → DB
```

## Common pitfalls

- Forgetting to register services in DI.
- Confusing similar-named APIs (e.g. `Use` vs `Run`).
- Skipping cleanup in async code.
- Not handling cancellation tokens.

## Speed-run snippet

```csharp
// Tiny end-to-end example for Entity Framework Core: MVC and Web API
var users = await db.Users.AsNoTracking().Where(u => u.Active).ToListAsync();
```
