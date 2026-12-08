# Backend Entity Mapping

## Existing Project State

- `SCMS.Core` currently contains only `Class1.cs`.
- `SCMS.Application` currently contains only `Class1.cs`.
- `SCMS.Infrastructure` currently contains only `Class1.cs`.
- No EF Core entities, `DbContext`, configurations, or migrations exist.

The following mapping is a proposed implementation guide based on `docs/scms.sql` and the approved data dictionary.

## Mapping Conventions

- PostgreSQL `uuid` maps to C# `Guid`.
- PostgreSQL `varchar(n)` maps to C# `string`.
- PostgreSQL `text` maps to C# `string`.
- PostgreSQL `boolean` maps to C# `bool`.
- PostgreSQL `integer` maps to C# `int`.
- PostgreSQL `numeric(12,2)` maps to C# `decimal`.
- PostgreSQL `date` maps to C# `DateOnly`.
- PostgreSQL `timestamptz` maps to C# `DateTime`.
- PostgreSQL `jsonb` maps to C# `string` or a dedicated JSON type, depending on implementation.
- All monetary values use `decimal`, never floating-point types.
- Money precision is `NUMERIC(12,2)` in PostgreSQL and `decimal` in C#.

## Entity Mapping

### Role

- Table: `Roles`
- Entity: `Role`
- Properties:
  - `RoleId` Guid, PK, NOT NULL
  - `RoleName` string, NOT NULL, unique, max 30
  - `Description` string?, NULL, max 255
- Navigation: `Users`

### User

- Table: `Users`
- Entity: `User` or `EmployeeAccount`
- Properties:
  - `UserId` Guid, PK, NOT NULL
  - `RoleId` Guid, FK, NOT NULL
  - `Username` string, NOT NULL, unique, max 80
  - `PasswordHash` string, NOT NULL
  - `FullName` string, NOT NULL, max 150
  - `Phone` string?, NULL, unique when supplied, max 30
  - `Email` string?, NULL, unique when supplied, max 150
  - `IsActive` bool, NOT NULL, default true
  - `CreatedAt` DateTime, NOT NULL
  - `UpdatedAt` DateTime, NOT NULL
- Navigation: `Role`, `Sales`, `PurchaseOrders`, `StockMovements`, `AuditLogs`, `StockReconciliations`, `CustomerFeedback`, `FollowUps` assigned
- Unique indexes: `Username`, `Phone`, `Email`

### AuditLog

- Table: `AuditLogs`
- Entity: `AuditLog`
- Properties:
  - `AuditLogId` Guid, PK, NOT NULL
  - `ActorUserId` Guid?, FK, NULL
  - `Action` string, NOT NULL, max 60
  - `EntityName` string, NOT NULL, max 80
  - `EntityId` Guid?, NULL
  - `OldValues` string?, NULL, JSONB
  - `NewValues` string?, NULL, JSONB
  - `CreatedAt` DateTime, NOT NULL
- Navigation: `ActorUser`
- Note: `EntityId` is polymorphic and cannot be a conventional FK.

### Category

- Table: `Categories`
- Entity: `Category`
- Properties:
  - `CategoryId` Guid, PK, NOT NULL
  - `CategoryName` string, NOT NULL, unique, max 100
  - `Description` string?, NULL
  - `IsActive` bool, NOT NULL, default true
  - `CreatedAt` DateTime, NOT NULL
- Navigation: `Products`

### Product

- Table: `Products`
- Entity: `Product`
- Properties:
  - `ProductId` Guid, PK, NOT NULL
  - `CategoryId` Guid, FK, NOT NULL
  - `Sku` string, NOT NULL, unique, max 60
  - `ProductName` string, NOT NULL, max 160
  - `Description` string?, NULL
  - `SellingPrice` decimal, NOT NULL, precision 12, scale 2
  - `ReorderLevel` int, NOT NULL, default 0
  - `IsActive` bool, NOT NULL, default true
  - `CreatedAt` DateTime, NOT NULL
  - `UpdatedAt` DateTime, NOT NULL
- Navigation: `Category`, `SaleItems`, `PurchaseOrderItems`, `StockMovements`, `StockReconciliationItems`
- Note: Current stock is derived from `StockMovements`; no stock column exists.
- Note: Product cost is not stored on this entity; cost comes from `PurchaseOrderItems.UnitCost`.
- Note: Product unit is not part of the approved schema.

### Customer

- Table: `Customers`
- Entity: `Customer`
- Properties:
  - `CustomerId` Guid, PK, NOT NULL
  - `FullName` string, NOT NULL, max 150
  - `Phone` string?, NULL, unique when supplied, max 30
  - `Email` string?, NULL, max 150
  - `Address` string?, NULL
  - `Notes` string?, NULL
  - `IsActive` bool, NOT NULL, default true
  - `CreatedAt` DateTime, NOT NULL
- Navigation: `Sales`, `CustomerFeedback`, `FollowUps`, `LoyaltyDiscounts`

### Supplier

- Table: `Suppliers`
- Entity: `Supplier`
- Properties:
  - `SupplierId` Guid, PK, NOT NULL
  - `SupplierName` string, NOT NULL, max 160
  - `ContactPerson` string?, NULL, max 150
  - `Phone` string?, NULL, max 30
  - `Email` string?, NULL, max 150
  - `Address` string?, NULL
  - `IsActive` bool, NOT NULL, default true
  - `CreatedAt` DateTime, NOT NULL
- Navigation: `PurchaseOrders`

### Sale

- Table: `Sales`
- Entity: `Sale`
- Properties:
  - `SaleId` Guid, PK, NOT NULL
  - `CustomerId` Guid?, FK, NULL
  - `CashierId` Guid, FK, NOT NULL
  - `LoyaltyDiscountId` Guid?, FK, NULL
  - `SaleNumber` string, NOT NULL, unique, max 40
  - `SaleStatus` string or enum, NOT NULL, default `Draft`
  - `Subtotal` decimal, NOT NULL, default 0, precision 12, scale 2
  - `DiscountAmount` decimal, NOT NULL, default 0, precision 12, scale 2
  - `TotalAmount` decimal, NOT NULL, default 0, precision 12, scale 2
  - `CreatedAt` DateTime, NOT NULL
  - `CompletedAt` DateTime?, NULL
  - `CancelledAt` DateTime?, NULL
  - `CancellationReason` string?, NULL
- Navigation: `Customer`, `Cashier`, `LoyaltyDiscount`, `SaleItems`, `Payments`
- Note: Payment method is stored on `Payments`, not on `Sales`.

### SaleItem

- Table: `SaleItems`
- Entity: `SaleItem`
- Properties:
  - `SaleItemId` Guid, PK, NOT NULL
  - `SaleId` Guid, FK, NOT NULL
  - `ProductId` Guid, FK, NOT NULL
  - `Quantity` int, NOT NULL, greater than zero
  - `UnitPrice` decimal, NOT NULL, precision 12, scale 2
  - `LineTotal` decimal, NOT NULL, precision 12, scale 2
  - `CreatedAt` DateTime, NOT NULL
- Navigation: `Sale`, `Product`

### Payment

- Table: `Payments`
- Entity: `Payment`
- Properties:
  - `PaymentId` Guid, PK, NOT NULL
  - `SaleId` Guid, FK, NOT NULL
  - `PaymentMethod` string or enum, NOT NULL, max 30
  - `Amount` decimal, NOT NULL, greater than zero, precision 12, scale 2
  - `PaymentStatus` string or enum, NOT NULL, default `Recorded`, max 20
  - `ReferenceNumber` string?, NULL, max 100
  - `PaidAt` DateTime, NOT NULL
  - `RecordedBy` Guid, FK, NOT NULL
  - `Notes` string?, NULL
- Navigation: `Sale`, `RecordedByUser`

### PurchaseOrder

- Table: `PurchaseOrders`
- Entity: `PurchaseOrder`
- Properties:
  - `PurchaseOrderId` Guid, PK, NOT NULL
  - `SupplierId` Guid, FK, NOT NULL
  - `CreatedBy` Guid, FK, NOT NULL
  - `OrderNumber` string, NOT NULL, unique, max 40
  - `OrderStatus` string or enum, NOT NULL, default `Draft`, max 20
  - `OrderDate` DateOnly, NOT NULL
  - `ExpectedDate` DateOnly?, NULL
  - `Notes` string?, NULL
  - `CreatedAt` DateTime, NOT NULL
- Navigation: `Supplier`, `CreatedByUser`, `PurchaseOrderItems`, `PurchaseReceipts`

### PurchaseOrderItem

- Table: `PurchaseOrderItems`
- Entity: `PurchaseOrderItem`
- Properties:
  - `PurchaseOrderItemId` Guid, PK, NOT NULL
  - `PurchaseOrderId` Guid, FK, NOT NULL
  - `ProductId` Guid, FK, NOT NULL
  - `QuantityOrdered` int, NOT NULL, greater than zero
  - `UnitCost` decimal, NOT NULL, precision 12, scale 2
  - `LineTotal` decimal, NOT NULL, precision 12, scale 2
  - `CreatedAt` DateTime, NOT NULL
- Navigation: `PurchaseOrder`, `Product`, `PurchaseReceiptItems`

### PurchaseReceipt

- Table: `PurchaseReceipts`
- Entity: `PurchaseReceipt`
- Properties:
  - `PurchaseReceiptId` Guid, PK, NOT NULL
  - `PurchaseOrderId` Guid, FK, NOT NULL
  - `ReceivedBy` Guid, FK, NOT NULL
  - `ReceiptNumber` string, NOT NULL, unique, max 40
  - `ReceivedAt` DateTime, NOT NULL
  - `Notes` string?, NULL
- Navigation: `PurchaseOrder`, `ReceivedByUser`, `PurchaseReceiptItems`

### PurchaseReceiptItem

- Table: `PurchaseReceiptItems`
- Entity: `PurchaseReceiptItem`
- Properties:
  - `PurchaseReceiptItemId` Guid, PK, NOT NULL
  - `PurchaseReceiptId` Guid, FK, NOT NULL
  - `PurchaseOrderItemId` Guid, FK, NOT NULL
  - `QuantityReceived` int, NOT NULL, greater than zero
  - `UnitCost` decimal, NOT NULL, precision 12, scale 2
- Navigation: `PurchaseReceipt`, `PurchaseOrderItem`

### StockMovement

- Table: `StockMovements`
- Entity: `StockMovement`
- Properties:
  - `StockMovementId` Guid, PK, NOT NULL
  - `ProductId` Guid, FK, NOT NULL
  - `MovementType` string, NOT NULL, max 30
  - `QuantityChange` int, NOT NULL, 
non-zero
  - `ReferenceType` string?, NULL, max 40
  - `ReferenceId` Guid?, NULL
  - `RecordedBy` Guid, FK, NOT NULL
  - `Reason` string?, NULL
  - `CreatedAt` DateTime, NOT NULL
- Navigation: `Product`, `RecordedByUser`
- Note: `ReferenceId` is polymorphic and cannot be a conventional FK.

### StockReconciliation

- Table: `StockReconciliations`
- Entity: `StockReconciliation`
- Properties:
  - `ReconciliationId` Guid, PK, NOT NULL
  - `CountedBy` Guid, FK, NOT NULL
  - `ReconciliationDate` DateOnly, NOT NULL
  - `Status` string or enum, NOT NULL, default `Draft`, max 20
  - `Notes` string?, NULL
  - `CreatedAt` DateTime, NOT NULL
  - `CompletedAt` DateTime?, NULL
- Navigation: `CountedByUser`, `StockReconciliationItems`

### StockReconciliationItem

- Table: `StockReconciliationItems`
- Entity: `StockReconciliationItem`
- Properties:
  - `ReconciliationItemId` Guid, PK, NOT NULL
  - `ReconciliationId` Guid, FK, NOT NULL
  - `ProductId` Guid, FK, NOT NULL
  - `SystemQuantity` int, NOT NULL
  - `PhysicalQuantity` int, NOT NULL
  - `DifferenceQuantity` int, NOT NULL
  - `Notes` string?, NULL
- Navigation: `StockReconciliation`, `Product`
- Rule: `DifferenceQuantity = PhysicalQuantity - SystemQuantity`

### CustomerFeedback

- Table: `CustomerFeedback`
- Entity: `CustomerFeedback`
- Properties:
  - `FeedbackId` Guid, PK, NOT NULL
  - `CustomerId` Guid, FK, NOT NULL
  - `RecordedBy` Guid, FK, NOT NULL
  - `Rating` int?, NULL, range 1-5 when supplied
  - `FeedbackText` string, NOT NULL
  - `CreatedAt` DateTime, NOT NULL
- Navigation: `Customer`, `RecordedByUser`

### FollowUp

- Table: `FollowUps`
- Entity: `FollowUp`
- Properties:
  - `FollowUpId` Guid, PK, NOT NULL
  - `CustomerId` Guid, FK, NOT NULL
  - `AssignedTo` Guid?, FK, NULL
  - `CreatedBy` Guid, FK, NOT NULL
  - `Subject` string, NOT NULL, max 160
  - `Description` string?, NULL
  - `DueAt` DateTime?, NULL
  - `Status` string or enum, NOT NULL, default `Open`, max 20
  - `CompletedAt` DateTime?, NULL
  - `CreatedAt` DateTime, NOT NULL
- Navigation: `Customer`, `AssignedToUser`, `CreatedByUser`

### LoyaltyDiscount

- Table: `LoyaltyDiscounts`
- Entity: `LoyaltyDiscount`
- Properties:
  - `DiscountId` Guid, PK, NOT NULL
  - `CustomerId` Guid?, FK, NULL
  - `DiscountName` string, NOT NULL, max 120
  - `DiscountType` string or enum, NOT NULL, max 20
  - `DiscountValue` decimal, NOT NULL, precision 12, scale 2
  - `MinimumPurchase` decimal, NOT NULL, default 0, precision 12, scale 2
  - `IsActive` bool, NOT NULL, default true
  - `ValidFrom` DateTime?, NULL
  - `ValidUntil` DateTime?, NULL
- Navigation: `Customer`, `Sales`
- Note: Redemption limits may require additional fields if the final scope requires them.

## Constraints and Indexes

The SQL schema currently provides primary keys and unique constraints. The following should be added during implementation:

- CHECK constraints for positive quantities.
- CHECK constraints for non-negative money.
- CHECK constraints for valid status values.
- CHECK constraints for valid payment methods.
- CHECK constraints for feedback rating range.
- CHECK constraints for loyalty discount date range.
- Foreign-key indexes.
- Search indexes for username, SKU, product name, sale number, customer phone, and transaction dates.

## EF Core Notes

- Use `HasPrecision(12, 2)` for all monetary fields.
- Use `timestamptz` for `DateTime` properties.
- Use `date` for `DateOnly` properties.
- Use `jsonb` for audit value snapshots.
- Configure polymorphic `AuditLogs.EntityId` and `StockMovements.ReferenceId` without conventional foreign keys.
- Use database transactions for sale completion, cancellation, purchase receiving, and reconciliation.
