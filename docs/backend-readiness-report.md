# Backend Readiness Report

## Existing Architecture

The backend solution contains four projects:

- `SCMS.Core`
- `SCMS.Application`
- `SCMS.Infrastructure`
- `SCMS.API`

The API project references Application and Infrastructure. Application references Core. Infrastructure references Core and Application.

## Existing Dependencies

- `Swashbuckle.AspNetCore` 6.6.2
- `Microsoft.EntityFrameworkCore` 8.0.34
- `Microsoft.EntityFrameworkCore.Design` 8.0.34
- `Microsoft.EntityFrameworkCore.Tools` 8.0.34
- `Npgsql.EntityFrameworkCore.PostgreSQL` 8.0.11

## Completed Inspection

- Inspected all four project files.
- Inspected `Program.cs`, Swagger configuration, and the default `WeatherForecastController`.
- Inspected `docs/scms.sql`.
- Inspected the approved data dictionary PDF.
- Inspected user stories and role coverage.
- Inspected frontend TypeScript types, constants, services, and permission structure.
- Compared SQL schema, data dictionary, user stories, frontend model, and proposed role matrix.

## Existing Facts

- The solution builds successfully.
- No domain entities exist.
- No `DbContext` exists.
- No EF Core configurations or migrations exist.
- No business controllers exist.
- No authentication or authorization implementation exists.
- No database connection is configured.
- The SQL schema defines 20 tables and all major relationships.
- The approved data dictionary defines constraints and indexes that are not present in the SQL script.

## Missing Components

- Domain entities and enums.
- Application DTOs and service interfaces.
- EF Core `DbContext`.
- Entity configurations.
- PostgreSQL migrations.
- API controllers.
- Authentication and JWT integration.
- Authorization policies.
- Audit logging implementation.
- Transaction handling.
- Concurrency control for stock updates.
- Validation and error handling.

## Unresolved Decisions

- Whether retail products can be sold in fractional quantities.
- Whether product categories can be nested.
- Whether loyalty discounts are reusable offers, customer-specific awards, or both.
- Whether all sales require full payment before completion.
- Whether product unit should be added to the approved schema.
- How frontend product `Cost` should map to purchase cost history.
- Alignment of follow-up and purchase status labels between frontend and database.
- Whether additional audit detail fields are needed beyond `old_values` and `new_values`.

## Recommended Backend Implementation Sequence

1. Confirm schema decisions, especially product unit and status label alignment.
2. Create domain enums and entities in `SCMS.Core`.
3. Create DTOs and service interfaces in `SCMS.Application`.
4. Configure EF Core entities and `DbContext` in `SCMS.Infrastructure`.
5. Generate and review the initial PostgreSQL migration.
6. Add authentication and JWT support.
7. Add authorization policies.
8. Implement controllers and service logic.
9. Add transactional business rules.
10. Add audit logging.
11. Integrate frontend service modules with the API.
12. Run end-to-end tests.

## Planning-Only Boundary

This stage creates documentation only. No backend implementation, authentication, migration, controller, or database connection has been added.
