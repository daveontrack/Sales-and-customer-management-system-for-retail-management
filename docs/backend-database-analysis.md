# Backend Database Analysis

## Existing Backend Architecture

The solution uses four projects:

- `SCMS.Core` - intended for domain entities, enums, and domain rules.
- `SCMS.Application` - intended for DTOs, service interfaces, use cases, and validation contracts.
- `SCMS.Infrastructure` - intended for EF Core `DbContext`, entity configurations, repositories, and PostgreSQL persistence.
- `SCMS.API` - intended for controllers, middleware, dependency injection, Swagger, authentication, and authorization.

Current implementation state:

- `SCMS.API` contains the default `WeatherForecastController`, Swagger, HTTPS redirection, and authorization middleware.
- `SCMS.Application`, `SCMS.Core`, and `SCMS.Infrastructure` each contain only the generated `Class1.cs`.
- No `DbContext`, entity, migration, controller, authentication implementation, or database integration exists yet.
- Existing package references are limited to Swashbuckle.AspNetCore, EF Core, EF Core Design/Tools, and Npgsql EF Core.

## Approved SQL Schema Summary

The approved schema is `docs/scms.sql`. It defines 20 tables:

1. `Roles`
2. `Users`
3. `AuditLogs`
4. `Categories`
5. `Products`
6. `Customers`
7. `Suppliers`
8. `Sales`
9. `SaleItems`
10. `Payments`
11. `PurchaseOrders`
12. `PurchaseOrderItems`
13. `PurchaseReceipts`
14. `PurchaseReceiptItems`
15. `StockMovements`
16. `StockReconciliations`
17. `StockReconciliationItems`
18. `CustomerFeedback`
19. `FollowUps`
20. `LoyaltyDiscounts`

The schema uses UUID primary keys, PostgreSQL data types, foreign keys, unique constraints, default values, and comments. It does not contain CHECK constraints or secondary indexes beyond primary and unique constraints.

## SQL and Data Dictionary Comparison

The SQL script and `SCMS_Deliverable_2_Logical_Schema_and_Complete_Data_Dictionary.pdf` are broadly consistent. The following points require attention:

- The SQL script contains no explicit CHECK constraints for status values, payment methods, positive quantities, non-negative money, feedback ratings, or date ranges. The data dictionary states these should be enforced in the database or API.
- The SQL script contains no secondary indexes beyond primary keys and unique constraints. The data dictionary recommends indexes on foreign keys and frequently searched fields.
- The data dictionary describes `StockMovements.quantity_change` as non-zero. The SQL column is `integer NOT NULL`, but no CHECK constraint enforces non-zero.
- The data dictionary describes `SaleItems.quantity`, `PurchaseOrderItems.quantity_ordered`, and `PurchaseReceiptItems.quantity_received` as greater than zero. The SQL columns are `integer NOT NULL`, but no CHECK constraints enforce positivity.
- The data dictionary describes money fields as `NUMERIC(12,2)` and non-negative. The SQL columns use `numeric(12,2)`, but no CHECK constraints enforce non-negative values.
- The data dictionary describes `CustomerFeedback.rating` as between 1 and 5 when supplied. The SQL column is nullable integer with no CHECK constraint.
- The data dictionary describes `LoyaltyDiscounts.valid_until` as later than `valid_from` when both are supplied. The SQL schema has no CHECK constraint.
- The SQL schema has no `unit` column on `Products`. The approved data dictionary also does not define a product unit. The frontend currently stores a product `Unit` value, so this is an unresolved frontend/schema difference rather than an approved database field.
- The SQL schema stores current stock only through `StockMovements`, as required by the data dictionary. The frontend displays stock as a product attribute, but the backend must derive it.
- The SQL schema stores product cost through `PurchaseOrderItems.unit_cost`, not as a product attribute. The frontend product form currently contains a `Cost` field, so that field must be mapped to purchase-cost history rather than a product column.
- The SQL schema stores sale payment methods in `Payments`, not in `Sales`. The frontend `Sale.method` field represents payment method and must be mapped to payment records.
- The SQL schema's `FollowUps.status` default is `Open` with allowed values `Open`, `InProgress`, `Completed`, and `Cancelled`. The frontend currently uses `Pending`, `In Progress`, `Completed`, and `Cancelled`.
- The SQL schema's `PurchaseOrders.order_status` default is `Draft` with allowed values `Draft`, `Ordered`, `PartiallyReceived`, `Received`, and `Cancelled`. The frontend currently uses `Pending`, `Partially Received`, and `Received`.
- The SQL schema's `Sales.sale_status` default is `Draft` with allowed values `Draft`, `Completed`, and `Cancelled`. This matches the frontend sale status values.

## Table Relationships

Major relationships defined by foreign keys:

- `Roles 1 -> many Users`
- `Users 1 -> many Sales` through `cashier_id`
- `Users 1 -> many PurchaseOrders` through `created_by`
- `Users 1 -> many StockMovements` through `recorded_by`
- `Users 1 -> many AuditLogs` through `actor_user_id`
- `Categories 1 -> many Products`
- `Customers 1 -> many Sales`
- `Customers 1 -> many CustomerFeedback`
- `Customers 1 -> many FollowUps`
- `Customers 0..1 -> many LoyaltyDiscounts`
- `Sales 1 -> many SaleItems`
- `Products 1 -> many SaleItems`
- `Sales 1 -> many Payments`
- `LoyaltyDiscounts 0..1 -> many Sales`
- `Suppliers 1 -> many PurchaseOrders`
- `PurchaseOrders 1 -> many PurchaseOrderItems`
- `Products 1 -> many PurchaseOrderItems`
- `PurchaseOrders 1 -> many PurchaseReceipts`
- `PurchaseReceipts 1 -> many PurchaseReceiptItems`
- `PurchaseOrderItems 1 -> many PurchaseReceiptItems`
- `Products 1 -> many StockMovements`
- `StockReconciliations 1 -> many StockReconciliationItems`
- `Products 1 -> many StockReconciliationItems`
- `Users 1 -> many StockReconciliations` through `counted_by`
- `Users 0..1 -> many FollowUps` through `assigned_to`
- `Users 1 -> many CustomerFeedback` through `recorded_by`

Polymorphic references that are not conventional foreign keys:

- `AuditLogs.entity_name + entity_id`
- `StockMovements.reference_type + reference_id`

## Missing Requirements and Risks

- No backend implementation currently exists beyond the default template.
- No EF Core `DbContext`, entity configuration, repository, or migration exists.
- The SQL schema has no CHECK constraints or secondary indexes.
- Product unit is not present in the approved schema but exists in the frontend.
- Product cost is not a product attribute in the approved schema; cost comes from purchase order lines.
- Current stock is derived from `StockMovements`; the frontend's product stock field must be calculated, not stored independently.
- Frontend status values for purchases and follow-ups do not match approved database values.
- The frontend audit log display uses `Actor`, `Entity`, `Action`, `Details`, `Date`, and `Time`, while the database stores `actor_user_id`, `action`, `entity_name`, `entity_id`, `old_values`, `new_values`, and `created_at`.
- Concurrency control for stock updates is required by the data dictionary but not represented in the SQL schema.
- Returns are not modeled; cancellation reversals are the approved mechanism.
- Loyalty discount redemption limits may require extra fields if required by the final scope.

## 31 User Story Database Coverage

| User Story | Required Data | Existing Tables | Coverage | Missing Requirements |
|---|---|---|---|---|
| 01 Create employee accounts and assign roles | Employee identity, role, active status | `Users`, `Roles` | Full | None |
| 02 Deactivate or reactivate employee accounts | Active flag | `Users.is_active` | Full | None |
| 03 Log in with username and password | Username, password hash, active status | `Users` | Full | Password hashing implementation |
| 04 Change own password | Password hash | `Users.password_hash` | Full | Password verification rules |
| 05 Create product categories | Category name, description, active status | `Categories` | Full | None |
| 06 Create products with details, prices, and opening stock | Product, category, SKU, price, reorder level | `Products`, `StockMovements` | Full | Opening stock must be recorded as
| 07 Update product details and prices | Product fields | `Products` | Full | None |
| 08 Deactivate products while retaining history | Active flag and historical FKs | `Products.is_active` | Full | None |
| 09 Search and filter products | Product and category fields | `Products`, `Categories` | Full | Indexes recommended |
| 10 Create customer records | Customer profile | `Customers` | Full | None |
| 11 View customer purchase history | Customer, sales, sale items | `Customers`, `Sales`, `SaleItems` | Full | None |
| 12 Create a draft sale | Sale header and Draft status | `Sales` | Full | None |
| 13 Add items to a draft sale | Sale line items | `SaleItems` | Full | None |
| 14 Update or remove draft sale items | Sale line items | `SaleItems` | Full | None |
| 15 Record one or more payments | Payment records | `Payments` | Full | None |
| 16 Complete a sale only when payment and stock are sufficient | Sale, items, payments, stock movements | `Sales`, `SaleItems`, `Payments`, `StockMovements` | Full | Transactional enforcement |
| 17 Cancel a sale and restore stock | Sale status, reversal movements | `Sales`, `StockMovements` | Full | Exactly-once reversal logic |
| 18 View sale details and receipt | Sale, items, payments | `Sales`, `SaleItems`, `Payments` | Full | None |
| 19 Create supplier purchase orders | Purchase order and items | `PurchaseOrders`, `PurchaseOrderItems` | Full | None |
| 20 Receive purchased items and increase stock | Receipts, receipt items, stock movements | `PurchaseReceipts`, `PurchaseReceiptItems`, `StockMovements` | Full | Cumulative quantity validation |
| 21 View purchase history | Purchase orders and receipts | `PurchaseOrders`, `PurchaseOrderItems`, `PurchaseReceipts`, `PurchaseReceiptItems` | Full | None |
| 22 Adjust stock with a reason | Stock movement | `StockMovements` | Full | None |
| 23 View stock levels and movement history | Products and movements | `Products`, `StockMovements` | Full | Stock derived by summing movements |
| 24 Reconcile physical stock with system stock | Reconciliation header and items | `StockReconciliations`, `StockReconciliationItems`, `StockMovements` | Full | Posting-once enforcement |
| 25 View daily sales report | Sales and items | `Sales`, `SaleItems` | Full | None |
| 26 View current stock report | Products and movements | `Products`, `StockMovements` | Full | None |
| 27 View payment summary report | Payments | `Payments` | Full | None |
| 28 View audit logs | Audit logs | `AuditLogs` | Full | None |
| 29 Record customer feedback | Feedback | `CustomerFeedback` | Full | None |
| 30 Manage customer feedback follow-ups | Follow-ups | `FollowUps` | Full | None |
| 31 Apply loyalty discounts | Discounts and sale reference | `LoyaltyDiscounts`, `Sales` | Full | Redemption-limit decision pending |
