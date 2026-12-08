# Sales & Customer Management System for Retail (SCMS)

SCMS is a full-stack retail management application that combines a **React 19 + Vite** frontend with an **ASP.NET Core 8 Web API** backend. It helps small-to-medium retail stores manage products, inventory, sales (POS), customers, suppliers, purchase orders, employees/roles, and reporting from a single web interface.

## Features

- **Authentication & roles** — JWT-based login with four roles: `Administrator`, `Manager`, `Cashier`, `Inventory Staff`. Inactive accounts are blocked even with a valid token.
- **Point of Sale (POS)** — Draft/completed/cancelled sales, line items, discounts, multiple payment methods, receipts.
- **Products & Categories** — SKU, cost/selling price, reorder levels, active/inactive status.
- **Inventory** — Stock movements, adjustments, reconciliations, low-stock alerts.
- **Purchasing** — Suppliers, purchase orders, receipts, expected dates.
- **Customers** — Profiles, feedback, follow-ups, loyalty discounts.
- **Employees & Roles** — User management with role-based access control.
- **Reports & Audit Logs** — Sales performance charts, audit trail of actions.
- **Settings** — Store configuration.

## Tech Stack

| Layer | Technology |
|---|---|
| Frontend | React 19, React Router 7, Vite 8, Tailwind CSS v4, TypeScript 5.7 |
| Backend | ASP.NET Core 8, Entity Framework Core 8, Npgsql (PostgreSQL) |
| Auth | JWT Bearer (Microsoft.AspNetCore.Authentication.JwtBearer) |
| API docs | Swagger / Swashbuckle |
| Database | PostgreSQL (Supabase-friendly connection string normalization) |

## Project Structure

```
.
├── frontend/          # React + Vite app (dev server on port 8443)
│   ├── src/           # Components, pages, services, types
│   └── README.md      # Frontend-specific run instructions
├── SCMS.API/          # ASP.NET Core 8 Web API
│   ├── Controllers/   # REST controllers
│   ├── Models/        # EF Core entities
│   ├── Data/          # DbContext + migrations
│   └── Services/      # Auth, audit, seeder
├── docs/              # SRS, data dictionary, SQL schema, diagrams
└── README.md
```

## Prerequisites

- Node.js 22 (see `frontend/.mise.toml`)
- pnpm 10 (or npm 11)
- .NET SDK 8.0
- PostgreSQL 14+ (or a Supabase connection string)

## Getting Started

### Backend

```bash
cd SCMS.API

# Configure connection string (optional — defaults to local Postgres)
# Set SUPABASE_CONNECTION_STRING or DATABASE_URL, or edit appsettings.json
cp .env.example .env 2>/dev/null || true

dotnet restore
dotnet run
```

The API runs at `http://localhost:5000` by default (Swagger at `/swagger` in development). Database migrations and seeding run automatically on startup.

### Frontend

```bash
cd frontend
pnpm install          # or: npm install
cp .env.example .env  # set VITE_API_BASE_URL=http://localhost:5000/api
pnpm dev              # http://localhost:8443
```

Type-check + build:

```bash
pnpm exec tsc --noEmit && pnpm build
```

## Environment Variables

| Variable | Where | Description |
|---|---|---|
| `VITE_API_BASE_URL` | frontend `.env` | Base URL of the API (e.g. `http://localhost:5000/api`) |
| `VITE_API_TIMEOUT_MS` | frontend `.env` | Optional request timeout (default 30000) |
| `SUPABASE_CONNECTION_STRING` / `DATABASE_URL` | SCMS.API `.env` | PostgreSQL connection string (URI or key/value) |
| `JWT__Key` / `JWT_KEY` | SCMS.API `.env` | JWT signing key |
| `JWT__Issuer` / `JWT_ISSUER` | SCMS.API `.env` | JWT issuer/audience |

## Roles & Access

| Role | Capabilities |
|---|---|
| Administrator | Full access to all modules |
| Manager | Sales, products, customers, reports, inventory oversight |
| Cashier | POS / sales entry |
| Inventory Staff | Products, inventory, stock movements |

## License

This project is provided for educational/retail management use. See repository for details.
EOF