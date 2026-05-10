# ASP.NET Core 10 (.NET 10) — True Ultimate Guide · Personal Learning Repo

> Companion repository for the Udemy course **"ASP.NET Core 10 (.NET 10) | True Ultimate Guide"** by Harsha Vardhan (432 lectures, ~86.5 hours).
>
> _This repo is a self-paced study + hands-on practice scaffold. Every section has a README, personal notes, a cheatsheet, and at least one runnable practice project._

## Tech Stack

![.NET 10](https://img.shields.io/badge/.NET-10-blueviolet)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-10-512BD4)
![EF Core](https://img.shields.io/badge/EF_Core-10-2C8EBB)
![xUnit](https://img.shields.io/badge/xUnit-2.x-23272F)
![Serilog](https://img.shields.io/badge/Serilog-3.x-2E7D32)
![Moq](https://img.shields.io/badge/Moq-4.x-9E9E9E)
![JWT](https://img.shields.io/badge/JWT-Bearer-000000)
![Swagger](https://img.shields.io/badge/Swagger-OpenAPI-85EA2D)

- **Course:** [Udemy course link — paste here]
- **Instructor:** Harsha Vardhan
- **Total lectures:** 432
- **Total duration:** ~86.5 hours

## Repo Map

```
aspnetcore10-ultimate-guide/
├── README.md                  ← this file
├── PROGRESS.md                ← detailed checkbox tracker
├── .gitignore
├── global.json                ← pins .NET 10 SDK
├── AspNetCoreUltimate.sln     ← master solution linking everything
├── Section01-Introduction/
├── Section02-GettingStarted/
├── Section03-HTTP/
├── ... (33 sections in total)
├── Section33-TheEnd/
└── Projects/
    ├── StocksTradingApp/      ← portfolio MVC + Web API project
    └── PracticeApps/          ← smaller standalone practice apps
```

Each `SectionXX-*` folder contains:

| File | Purpose |
|------|---------|
| `README.md`     | Learning objectives, key concepts, lecture list, interview questions |
| `notes.md`      | Your own notes — fill it as you watch lectures |
| `cheatsheet.md` | Quick-reference card |
| `practice/`     | Runnable .NET project + written exercises |

## Progress Tracker

| §  | Section | Lectures | Duration | Status | Notes |
|----|---------|----------|----------|--------|-------|
| 01 | Introduction | 10 | 16 min | ⬜ Not started |  |
| 02 | Getting Started: MVC and Web API | 7 | 47 min | ⬜ Not started |  |
| 03 | HTTP: MVC and Web API | 14 | 1hr 58min | ⬜ Not started |  |
| 04 | Middleware: MVC and Web API | 12 | 1hr 29min | ⬜ Not started |  |
| 05 | Routing: MVC and Web API | 15 | 2hr 24min | ⬜ Not started |  |
| 06 | Controllers & IActionResult: MVC and Web API | 14 | 2hr 32min | ⬜ Not started |  |
| 07 | Model Binding and Validations: MVC and Web API | 23 | 3hr 59min | ⬜ Not started |  |
| 08 | Razor Views: MVC | 22 | 3hr 20min | ⬜ Not started |  |
| 09 | Layout Views: MVC | 12 | 1hr 23min | ⬜ Not started |  |
| 10 | Partial Views: MVC | 8 | 1hr 12min | ⬜ Not started |  |
| 11 | View Components: MVC | 10 | 1hr 32min | ⬜ Not started |  |
| 12 | Dependency Injection: MVC and Web API | 17 | 2hr 37min | ⬜ Not started |  |
| 13 | Environments: MVC and Web API | 7 | 59 min | ⬜ Not started |  |
| 14 | Configuration & HttpClient: MVC and Web API | 17 | 2hr 49min | ⬜ Not started |  |
| 15 | xUnit Testing: MVC and Web API | 33 | 6 hr | ⬜ Not started |  |
| 16 | CRUD Operations: MVC | 14 | 2hr 56min | ⬜ Not started |  |
| 17 | Tag Helpers: MVC | 13 | 2hr 27min | ⬜ Not started |  |
| 18 | Entity Framework Core: MVC and Web API | 28 | 6hr 22min | ⬜ Not started |  |
| 19 | Advanced Unit Testing: Moq & Repository Pattern | 24 | 5hr 48min | ⬜ Not started |  |
| 20 | Logging and Serilog: MVC and Web API | 19 | 2hr 34min | ⬜ Not started |  |
| 21 | Filters: MVC and Web API | 29 | 7hr 11min | ⬜ Not started |  |
| 22 | Error Handling: MVC and Web API | 7 | 59 min | ⬜ Not started |  |
| 23 | SOLID Principles: MVC and Web API | 12 | 1hr 54min | ⬜ Not started |  |
| 24 | Clean Architecture: MVC and Web API | 9 | 1hr 18min | ⬜ Not started |  |
| 25 | Identity, Authorization, Security | 24 | 5hr 3min | ⬜ Not started |  |
| 26 | ASP.NET Core Web API | 14 | 2hr 27min | ⬜ Not started |  |
| 27 | Swagger / OpenAPI | 9 | 1hr 15min | ⬜ Not started |  |
| 28 | Angular and CORS | 16 | 2hr 36min | ⬜ Not started |  |
| 29 | JWT & Web API Authentication | 14 | 4hr 10min | ⬜ Not started |  |
| 30 | Minimal API | 11 | 1hr 46min | ⬜ Not started |  |
| 31 | C# Essentials (Optional) | 18 | 4hr 31min | ⬜ Not started |  |
| 32 | Practical Test | 2 | — | ⬜ Not started |  |
| 33 | The End | 2 | 2 min | ⬜ Not started |  |

> Update **Status** as you go: ⬜ Not started · 🟡 In progress · ✅ Done.
> The granular per-topic checkboxes live in [`PROGRESS.md`](./PROGRESS.md).

## How to Use This Repo

1. **Clone**
   ```bash
   git clone https://github.com/<you>/aspnetcore10-ultimate-guide.git
   cd aspnetcore10-ultimate-guide
   ```
2. **Install the .NET 10 SDK** (the version is pinned in `global.json`).
3. **Open the solution** in VS / Rider, or run `dotnet build` from the root.
4. **Pick a section folder.** Read its `README.md`, watch the lectures, then jump into `practice/`.
5. **Capture notes** in `notes.md` *in your own words*.
6. **Tick boxes** in `PROGRESS.md` as you finish.
7. **Answer interview questions out loud** before moving to the next section.

### Suggested daily loop (≈2 hours)

| Block | Time | What to do |
|-------|------|-----------|
| Watch | 50m  | Lectures for one sub-topic |
| Code  | 50m  | Replicate the demo + extend it in `practice/` |
| Note  | 10m  | Update `notes.md` and `cheatsheet.md` |
| Quiz  | 10m  | Answer 2-3 interview questions out loud |

## Projects Built

| Project | Lives in | Description |
|---------|----------|-------------|
| **StocksTradingApp** | `Projects/StocksTradingApp/` | Portfolio app — MVC + Web API + EF Core + Identity + Clean Architecture |
| **HelloWorldApp / HttpDemo / MiddlewareDemo / RoutingDemo / ...** | each `SectionXX/practice/` | Small focused apps per section |
| **PracticeApps/** | `Projects/PracticeApps/` | Bonus mini-apps (kata-style) |

## Solution

`AspNetCoreUltimate.sln` is a master solution that references every section's practice project and the Stocks Trading App. Add your own projects with:

```bash
dotnet sln AspNetCoreUltimate.sln add path/to/YourProject.csproj
```

## License & Disclaimer

This repo is **personal study material**. It contains scaffolded notes, exercise prompts, and starter code. No proprietary course content is reproduced.

> _Happy hacking — see you on the other side of all 432 lectures._
