# Todo & Team Collaboration Platform

Design-first repository for a task management application where individuals manage personal todos and teams collaborate in shared workspaces.

> **Status: design phase.** This repository currently contains the product, architecture, and technical design documents plus shared .NET build configuration. `todo.app.slnx` is empty and there is no application source code yet. The v2 documents are the source of truth; the v1 SAD/TTD are kept for history only.

## Product capabilities

The target product supports:

- Personal todos with titles, descriptions, subtasks, categories, and tags
- Shared workspaces with membership roles and invitations
- Assignment of todos, comments, and activity history
- Reminders, recurring tasks, and email/in-app notifications
- Personal and workspace dashboards and exports
- Account management with secure authentication and authorization

## Planned architecture

| Concern | Design |
| --- | --- |
| Style | Vertical Slice Architecture: one deployable application, no module boundaries |
| Backend | ASP.NET Core Web API; one `Todo.Server` project with `api`, `worker`, and `all` run roles |
| Frontend | Vue 3 + TypeScript + Vite SPA, served with the API under one site |
| Data | PostgreSQL, one `app` schema, one EF Core `AppDbContext`, real foreign keys |
| Authentication | ASP.NET Core Identity with first-party cookie auth and CSRF protection |
| Background work | Small worker slices for email queue, reminders, recurrence, and cleanup |
| Consistency | One transaction per slice; side effects written in the same save |
| Testing | Slice integration tests, architecture tests enforcing slice isolation, and frontend e2e tests |

The full design is described in the documents below.

## Documentation

| Document | Purpose |
| --- | --- |
| [SRD](<plans/01. SRD — Business Requirements.md>) | Business requirements, actors, rules, and success metrics |
| [SAD v2](<plans/02. SAD.v2 — Solution Architecture.md>) | **Current architecture**; supersedes SAD v1 |
| [USAC](<plans/03. USAC - User Story & Acceptance Criteria.md>) | User stories and acceptance criteria; see SAD v2 §17 for the required updates |
| [TTD v2](<plans/04. TTD.v2 - Technical Design Document.md>) | **Current implementation design**; supersedes TTD v1 |
| [SAD v1](<plans/02. SAD — Solution Architecture.md>) | Superseded modular-monolith architecture |
| [TTD v1](<plans/04. TTD - Technical Design Document.md>) | Superseded modular-monolith technical design |

Document chain: **SRD** (what) → **SAD v2** (structure) → **USAC** (stories) → **TTD v2** (how).

## Repository layout

Current:

```text
.
├── Directory.Build.props       # shared build settings
├── Directory.Build.targets
├── Directory.Packages.props    # central package versions
├── NuGet.config
├── global.json                 # pins the .NET SDK version
├── plans/                      # design documents (source of truth for now)
├── todo.app.slnx               # solution file; no projects registered yet
└── LICENSE
```

Planned once implementation starts, per SAD v2:

```text
src/Todo.Server/
├── Common/           # results, HTTP, validation, paging, security, time
├── Domain/           # entities and enums shared by slices
├── Infrastructure/   # persistence, email, identity
├── Services/         # shared application services used by slices
└── Features/         # one folder per business area, one file per slice
tests/
├── Todo.Server.Tests/
└── Todo.Architecture.Tests/
web/                  # Vue 3 SPA
```

`Features/<Area>` folders are namespaces for navigation, not module boundaries. A slice owns its route, validation, authorization, business logic, queries, response, and tests. Slices never call other slices; shared behavior belongs in `Domain/`, `Services/`, or `Common/`.

## Getting started

### Current repository

Check `global.json` for the required .NET SDK version, then verify it locally:

```bash
dotnet --version
```

There are no projects in `todo.app.slnx` yet, so there is nothing to build or run. Start by reading [TTD v2](<plans/04. TTD.v2 - Technical Design Document.md>).

### Planned local setup

These commands are the intended workflow from TTD v2 appendix B.4; the projects and `docker-compose.yml` they reference are not present yet.

```bash
# 1. Prerequisites: .NET SDK, Node.js LTS, Docker
docker compose up -d db mail
dotnet run --project src/Todo.Server -- --migrate
Hosting__Role=all dotnet run --project src/Todo.Server

# In another terminal:
cd web
npm install
npm run dev
```

Tests: `dotnet test`, `npm run test`, and `npm run e2e`. Testcontainers-based tests require Docker. Secrets come from environment variables or a secret store, never from the repository.

## Key conventions

- One slice, one transaction: a handler saves once, including notifications, activity, audit, and queued email rows.
- Slices do not reference each other; reuse follows the rule-of-three and lives in shared components.
- Identifiers are UUIDv7 values generated by the server; timestamps are UTC `timestamptz`.
- APIs use RFC 9457 Problem Details with stable error codes and a correlation id.
- Hidden resources return `404`; visible-but-forbidden operations return `403`.
- Updates require `If-Match` with the ETag derived from the row version.

## License

[MIT](LICENSE) © 2026 eltowa.
