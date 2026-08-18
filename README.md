# Smartboxx

Smartboxx is a modular-monolith foundation with one ASP.NET Core API host, an Angular web shell, and independently bounded capability modules. This baseline intentionally contains no business functionality.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (the repository's `global.json` accepts the latest installed .NET 8 feature band)
- [Node.js 20.11 or newer](https://nodejs.org/) and npm 10 or newer

## Setup

From the repository root:

```bash
dotnet restore Smartboxx.sln
npm install
```

## Build

```bash
dotnet build Smartboxx.sln --no-restore
npm run build
```

## Test

```bash
dotnet test Smartboxx.sln --no-build
npm test
```

## Format checks

```bash
dotnet format Smartboxx.sln --verify-no-changes --no-restore
npm run format:check
```

## Run locally

Use two terminals from the repository root:

```bash
dotnet run --project apps/api/Smartboxx.Api.csproj
```

```bash
npm run start:web
```

The API listens on the URL printed by ASP.NET Core and exposes `GET /health` and `GET /api/modules`. The Angular development server defaults to <http://localhost:4200>.

## Repository map

- `apps/api` — the single ASP.NET Core composition root.
- `apps/web` — the Angular application shell.
- `platform` — vendor-neutral shared contracts and primitives.
- `modules` — documents, contact-centre, software-delivery, testing, api-intelligence, and value capability boundaries.
- `providers`, `workers`, `clients`, `prompts`, and `evaluations` — extension-point placeholders.
- `tests` — cross-cutting and host-level tests.
- `deploy` and `tools` — deployment and engineering automation placeholders.
- `docs` — architecture decisions and supporting documentation.

See [the architecture overview](docs/architecture/overview.md) and [ADR 0001](docs/adr/0001-modular-monolith.md).
