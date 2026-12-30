# Votera — Voting System

A small, focused voting system built with **Blazor Web App** and **.NET**, organized in a layered architecture. Users sign in, cast their votes for one or more candidates, and leave — every vote is persisted in the database, so results can be reported and audited afterwards.

## How it works

1. A voter opens the application and sees the list of candidates.
2. The voter selects one or more candidates and submits the ballot.
3. The vote is stored in the database.
4. Results can be aggregated and reported from the stored votes at any time.

## Features

- Candidate selection with support for choosing multiple candidates in a single ballot
- Votes persisted in a relational database
- Result reporting based on the stored votes
- Layered architecture that keeps domain rules independent of the UI and infrastructure

## Architecture

The solution follows a layered (clean-architecture style) structure:

| Project | Responsibility |
| --- | --- |
| `Votera.Domain` | Core domain model and voting rules, with no external dependencies |
| `Votera.Application` | Application services and use cases built on the domain |
| `Votera.Infrastructure` | Database access and other infrastructure concerns |
| `VoteraSystem` | Blazor Web App — the user interface voters interact with |

## Tech stack

- C# / .NET
- Blazor Web App
- Entity Framework Core
- SQL Server

## Getting started

Prerequisites: .NET SDK and SQL Server (LocalDB or Express is fine).

```bash
git clone https://github.com/Mrjackabasi/Votera.git
cd Votera
dotnet run --project VoteraSystem
```

Set the database connection string in `VoteraSystem/appsettings.json` before the first run, and apply the EF Core migrations to create the schema.

## Roadmap

- [ ] Voter authentication and one-ballot-per-voter enforcement
- [ ] Election management (create elections, add candidates, open/close voting)
- [ ] Live results dashboard with charts
- [ ] Exportable result reports

## Author

Built by [Hosein Abasian](https://github.com/Mrjackabasi) — exploring architecture and engineering approaches in .NET, including layered design, EF Core, and Blazor.
