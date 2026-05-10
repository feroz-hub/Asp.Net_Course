# Stocks Trading App — Portfolio Project

End-to-end portfolio app exercised across the entire course. Combines MVC, Web API, EF Core, Identity, JWT, and Clean Architecture.

## Layered solution

```
StocksTradingApp/
├── StocksTradingApp.sln
├── StocksTradingApp.Core/            ← Domain entities + use cases (no framework deps)
├── StocksTradingApp.Infrastructure/  ← EF Core, external APIs, repositories
├── StocksTradingApp.UI/              ← ASP.NET Core MVC presentation
└── StocksTradingApp.Tests/           ← xUnit + Moq test project
```

## Feature checklist

- [ ] List & search stocks (live data via external API + IHttpClientFactory)
- [ ] Live price chart (server-rendered or via SignalR)
- [ ] Buy / sell order entry with validation
- [ ] Portfolio dashboard (P&L, holdings, history)
- [ ] User registration & login (ASP.NET Core Identity)
- [ ] JWT-protected Web API for SPA / mobile clients
- [ ] Repository pattern over EF Core
- [ ] Structured logging with Serilog
- [ ] Global error handling with ProblemDetails
- [ ] Unit + integration tests with xUnit + Moq + WebApplicationFactory
- [ ] Docker compose for SQL Server (optional)

## How to run

```bash
cd Projects/StocksTradingApp
dotnet restore
dotnet ef database update --project StocksTradingApp.Infrastructure --startup-project StocksTradingApp.UI
dotnet run --project StocksTradingApp.UI
```

## Architectural notes

- **Dependency rule** — UI/Tests depend on Infrastructure & Core; Infrastructure depends on Core; Core depends on nothing.
- **Use-case orchestration** lives in `Core/UseCases`.
- **Persistence-ignorant entities** in `Core/Entities`.
