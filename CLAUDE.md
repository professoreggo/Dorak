# Dorak

Virtual queue for small businesses. The owner shows a QR code, customers scan it,
get a ticket number and see their live position. The owner dashboard has a "Next" button.

## Stack

- ASP.NET Core Web API
- EF Core + PostgreSQL
- Redis (later)
- xUnit + Testcontainers for tests

## Architecture

Clean architecture with CQRS (MediatR). Layers:

- **Domain**: entities, value objects and business rules. Depends on nothing.
- **Application**: commands, queries and handlers (MediatR), plus interfaces for infrastructure. Depends only on Domain.
- **Infrastructure**: EF Core, PostgreSQL, Redis and other external services. Implements the Application interfaces.
- **Api**: ASP.NET Core endpoints. Turns HTTP requests into commands and queries.

Dependencies point inward only. Domain and Application never reference Infrastructure or Api.

Layout: `src/Dorak.{Domain,Application,Infrastructure,Api}`, `tests/Dorak.IntegrationTests`. SDK pinned to .NET 10 in `global.json`. NuGet packages must use **10.x** versions: the latest ones target .NET 11 and won't restore.

## Commands

```bash
cp .env.example .env                 # once; set POSTGRES_PASSWORD
docker compose up -d                 # local PostgreSQL on :5432
dotnet user-secrets set "ConnectionStrings:Dorak" \
  "Host=127.0.0.1;Port=5432;Database=dorak;Username=dorak;Password=<same as .env>" \
  --project src/Dorak.Api            # once; 127.0.0.1, not localhost: on Windows, localhost (::1) can hit a WSL port instead of Docker
dotnet tool restore                  # once; installs the pinned dotnet-ef (dotnet-tools.json)
dotnet build
# Migrations live in src/Dorak.Infrastructure/Persistence/Migrations.
# Don't pass --no-build right after adding a migration: the old DLL won't contain it.
dotnet ef migrations add <Name> --project src/Dorak.Infrastructure --startup-project src/Dorak.Api --output-dir Persistence/Migrations
dotnet ef database update --project src/Dorak.Infrastructure --startup-project src/Dorak.Api
dotnet test                          # needs Docker running (Testcontainers starts its own Postgres)
dotnet run --project src/Dorak.Api   # GET http://localhost:5073/health
```

## Rules

- **Ticket numbers must be unique under concurrency.** Two customers joining the same queue at the same time must never get the same ticket number. Back this with a database guarantee (for example a unique constraint, row locking or an atomic counter), not only with application code, and cover it with a concurrency integration test against real PostgreSQL (Testcontainers).
- **Every feature comes with tests.** A task is not done until its tests are written and the whole test suite passes.
- **No secrets in the repo.** Secrets come from environment variables. Never commit `.env` files, connection strings with passwords, keys or tokens.
- **Never commit memory files.** Memory files (`CLAUDE.local.md`, `MEMORY.md`, `memory/`, `.claude/memory/`, `.claude/settings.local.json` and any other AI memory or notes) stay local. They are listed in `.gitignore`. Do not remove them from `.gitignore`, do not `git add -f` them, and check `git status` before every commit to make sure none are staged.
- Put personal or machine-specific notes in `CLAUDE.local.md` (git-ignored), not in this file.

## Deployment

- **Docker**: multi-stage Dockerfile for the API. Docker Compose runs `api`, `worker`, `postgres`, `redis` and `caddy` (Caddy handles HTTPS).
- **Hosting**: Oracle Cloud free-tier VM (Ubuntu), on our own domain with HTTPS.
- **Secrets**: environment variables only, never in the repo.

## CI/CD (GitHub Actions)

- **On every pull request**: build, then run the unit and integration tests.
- **On merge to main**: build the image, push it to GitHub Container Registry, run the database migrations, then deploy to the Oracle VM over SSH.

## How to work with me

I'm a junior to mid-level engineer learning backend development in depth. Many of these topics are new to me, especially deployment, Docker and CI/CD. The goal of this project is to learn a lot of concepts by building something real.

### Keep it simple, but not too simple

- **Don't overcode.** Write the simplest code that solves the problem properly. No speculative abstractions, no "we might need this later" layers, no extra libraries unless they teach something or solve a real problem we have now.
- **Not too simple either.** Don't skip the real-world practice that gives the project its learning value (for example proper concurrency handling, real integration tests, migrations, health checks, HTTPS). If a shortcut would hide an important concept, take the proper route and explain it.
- **When in doubt, ask yourself:** "Does this teach a concept a mid-level engineer should know, or is it just complexity?" Keep the first, drop the second.
- **Build in small steps.** Introduce one new concept at a time, get it working and tested, then move on.

### Explain as you go

When you write or change code:

- Explain the reason behind each design choice, including the alternatives and why this one won.
- Name the pattern when you use one (for example Repository, Unit of Work, Mediator, Optimistic Concurrency) and say briefly what problem it solves.
- Don't skip concepts to save time. If something depends on an idea I may not know yet, explain that idea too.
