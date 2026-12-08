# SCMS — Running the Frontend and Backend

This project contains two parts:

- **Frontend**: React 19 + Vite 8 + Tailwind CSS v4 (in the project root / `src`).
- **Backend**: ASP.NET Core 8 Web API (intended location `SCMS.API/`), currently only a controller scaffold.

## Prerequisites

- Node.js 22 (see `.mise.toml`)
- pnpm 10 (or npm 11, since `package-lock.json` is also committed)
- .NET SDK 8.0 (for the backend)

## Frontend

From the project root:

```bash
# Install dependencies
pnpm install        # or: npm install

# Configure environment (optional during demo-data development)
cp .env.example .env
# Edit .env and set, e.g.:
# VITE_API_BASE_URL=http://localhost:5000/api

# Start the dev server (default port 8443)
pnpm dev            # or: npm run dev

# Type-check + production build
pnpm exec tsc --noEmit && pnpm build   # or: npx tsc --noEmit && npm run build

# Preview the production build
pnpm preview        # or: npm run preview
```

The dev server listens on `http://localhost:8443` (or `$PORT`).

## Backend (ASP.NET Core 8)

> Note: `SCMS.API/` currently ships only `Controllers/AuthController.cs`. A complete
> ASP.NET Core 8 project (`*.csproj`, `Program.cs`, `appsettings.json`, etc.) must
> be added before the backend can run. Once it exists:

```bash
cd SCMS.API

# Restore and run
dotnet restore
dotnet run

# Or build first
dotnet build
dotnet run --project SCMS.API.csproj
```

By default the API is expected at `http://localhost:5000/api` (matching
`VITE_API_BASE_URL`). Adjust the port via `ASPNETCORE_URLS` or `launchSettings.json`,
and keep it in sync with the frontend `.env`.

## Environment variables

| Variable | Where | Description |
|---|---|---|
| `VITE_API_BASE_URL` | frontend `.env` | Base URL of the ASP.NET Core API (e.g. `http://localhost:5000/api`) |
| `VITE_API_TIMEOUT_MS` | frontend `.env` | Optional request timeout in milliseconds (default 30000) |

## Current behavior

- The frontend still uses demo data; no endpoint calls are made yet.
- Service modules under `src/services/*Service.ts` are intentionally empty until the
  backend contract is agreed (see `docs/api-integration.md`).
EOF