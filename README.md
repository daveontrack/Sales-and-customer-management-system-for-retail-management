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

## Project Objectives

**General:** SCMS is a web-based sales and customer management system for a single-branch Ethiopian retail shop. It digitizes product, stock, customer, sales, purchase, and payment operations currently tracked on paper, giving staff accurate real-time stock levels and reliable financial records in Ethiopian Birr (ETB).

**Specific:**

- Authenticate users and enforce role-based access for Administrator, Manager, Cashier, and Inventory Staff.
- Manage products, categories, customers, and suppliers with validated, unique identifiers.
- Process sales and payments end to end while decreasing stock accurately and transactionally.
- Record purchases and receiving so stock increases and supplier/cost history is preserved.
- Track all stock movements and prevent negative stock through transactional updates and constraints.
- Generate sales, stock, and payment reports for decision-making and audit.

## System Scope

- **Architecture:** Layered full-stack web app (React frontend, ASP.NET Core Web API, PostgreSQL on Supabase), accessed via browser on desktop. Single branch only; no multi-branch or multi-tenant support in initial scope.
- **Currency:** Ethiopian Birr (ETB) with decimal precision.
- **Payment methods (recorded):** Cash, Bank Transfer, Telebirr, Chapa. Telebirr/Chapa are recorded manually in this scope; live gateway integration is not claimed unless implemented.
- **In scope:** User authentication/authorization; employee account management; product & category management; customer & supplier management; sales/checkout (draft, line items, totals, payments, completion, cancellation with reversal); purchase orders & receiving; inventory (current stock, movements, adjustments, reversal, low-stock flags, reconciliation); payments with status/reference; reporting (daily sales, stock levels, payment summary, dashboard); audit logging; customer relationship features (feedback, follow-ups, loyalty discounts, activity).
- **Out of scope:** Multi-branch/multi-tenant; multi-currency; offline mode; native mobile apps; external payment gateway API integration; advanced accounting/tax/VAT engine and general ledger; custom permission groups (single role per user).

## Assumptions & Constraints

- Single branch, single currency (ETB), English UI.
- One role per user.
- Telebirr/Chapa recorded manually first; API integration is future work.
- No offline mode and no native mobile app in initial scope.
- Tax/VAT handling not specified; assumed out of scope.
- Database: Supabase PostgreSQL (instructor-approved).
- Secrets provided via configuration/user-secrets; never committed.

## User Classes

| Role | Responsibilities |
|---|---|
| Administrator | Creates/manages employee accounts and roles; full access to all data and reports |
| Manager | Oversees sales, inventory, purchases, and reports; cannot manage user accounts |
| Cashier | Processes sales, payments, and receipts at checkout; limited product/customer view |
| Inventory Staff | Manages products, categories, stock adjustments, purchases, and receiving |

## Roles & Access

| Role | Capabilities |
|---|---|
| Administrator | Full access to all modules |
| Manager | Sales, products, customers, reports, inventory oversight |
| Cashier | POS / sales entry |
| Inventory Staff | Products, inventory, stock movements |

## Requirements Traceability

The project is specified through 31 user stories (US-01 … US-31) with acceptance criteria and priorities (High/Medium/Low). Appendix A of the Mini SRS tracks implementation status per story; the majority are **Implemented**, with a few marked **Partial** (e.g., US-05/06/07/10/13/14/30) where an aspect such as phone uniqueness, stock availability check at add time, quantity update, or role restriction is still being hardened. Requirements are retained even where implementation is partial.

## License

This project is provided for educational/retail management use. See repository for details.
EOF