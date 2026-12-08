# Backend API Contract

## General Conventions

- Base path: `/api`
- Content type: `application/json`
- Authentication: Bearer JWT in `Authorization` header, to be implemented in a later stage.
- Money fields use decimal values with two decimal places and represent ETB.
- Dates use ISO-8601.
- Timestamps use ISO-8601 with timezone.
- UUIDs are used for entity identifiers.
- The frontend currently uses demo data; these contracts prepare future integration.

## Common Response Shapes

### Error Response

```json
{
  "message": "Validation failed.",
  "errors": {
    "fieldName": ["Error message"]
  },
  "statusCode": 400
}
```

### Paginated Response

```json
{
  "items": [],
  "pageNumber": 1,
  "pageSize": 20,
  "totalCount": 0,
  "totalPages": 0
}
```

## Authentication

### POST /api/auth/login

- Purpose: Authenticate an employee.
- Roles: Public
- Request:
  - `username` string, required
  - `password` string, required
- Response 200:
  - `accessToken` string
  - `user.userId` UUID
  - `user.username` string
  - `user.fullName` string
  - `user.role` string
- Status codes: 200, 400, 401

### POST /api/auth/change-password

- Purpose: Change the authenticated user's password.
- Roles: Authenticated
- Request:
  - `currentPassword` string, required
  - `newPassword` string, required, minimum 8 characters
- Response: 204
- Status codes: 204, 400, 401

## Roles

### GET /api/roles

- Purpose: List roles.
- Roles: Administrator
- Response 200: array of `RoleResponse`
- Status codes: 200, 401, 403

## Employees

### GET /api/employees

- Purpose: List employees.
- Roles: Administrator
- Query: `search`, `isActive`, `pageNumber`, `pageSize`
- Response 200: paginated `EmployeeResponse`
- Status codes: 200, 401, 403

### GET /api/employees/{id}

- Purpose: Get employee details.
- Roles: Administrator
- Response 200: `EmployeeResponse`
- Status codes: 200, 401, 403, 404

### POST /api/employees

- Purpose: Create an employee account.
- Roles: Administrator
- Request:
  - `username` string, required, unique
  - `password` string, required, minimum 8 characters
  - `fullName` string, required
  - `roleId` UUID, required
  - `phone` string, optional, unique when supplied
  - `email` string, optional, unique when supplied
  - `isActive` bool, optional, default true
- Response 201: `EmployeeResponse`
- Status codes: 201, 400, 401, 403, 409

### PUT /api/employees/{id}

- Purpose: Update an employee account.
- Roles: Administrator
- Request: same fields as create, password optional
- Response 200: `EmployeeResponse`
- Status codes: 200, 400, 401, 403, 404, 409

### PATCH /api/employees/{id}/status

- Purpose: Activate or deactivate an employee.
- Roles: Administrator
- Request: `isActive` bool, required
- Response 204
- Status codes: 204, 400, 401, 403, 404

### DTO: EmployeeResponse

- `employeeId` UUID
- `username` string
- `fullName` string
- `roleId` UUID
- `roleName` string
- `phone` string?
- `email` string?
- `isActive` bool
- `createdAt` DateTime
- `updatedAt` DateTime

## Categories

### GET /api/categories

- Purpose: List categories.
- Roles: Authenticated staff with read access
- Query: `search`, `isActive`
- Response 200: array of `CategoryResponse`
- Status codes: 200, 401

### GET /api/categories/{id}

- Purpose: Get category details.
- Roles: Authenticated staff with read access
- Response 200: `CategoryResponse`
- Status codes: 200, 401, 404

### POST /api/categories

- Purpose: Create a category.
- Roles: Administrator, Manager, Inventory Staff
- Request:
  - `categoryName` string, required, unique
  - `description` string, optional
  - `isActive` bool, optional, default true
- Response 201: `CategoryResponse`
- Status codes: 201, 400, 401, 403, 409

### PUT /api/categories/{id}

- Purpose: Update a category.
- Roles: Administrator, Manager, Inventory Staff
- Request: same fields as create
- Response 200: `CategoryResponse`
- Status codes: 200, 400, 401, 403, 404, 409

### DTO: CategoryResponse

- `categoryId` UUID
- `categoryName` string
- `description` string?
- `isActive` bool
- `createdAt` DateTime

## Products

### GET /api/products

- Purpose: List products.
- Roles: Authenticated staff with read access
- Query: `search`, `categoryId`, `isActive`, `lowStock`, `pageNumber`, `pageSize`
- Response 200: paginated `ProductResponse`
- Status codes: 200, 401

### GET /api/products/{id}

- Purpose: Get product details.
- Roles: Authenticated staff with read access
- Response 200: `ProductResponse`
- Status codes: 200, 401, 404

### POST /api/products

- Purpose: Create a product.
- Roles: Administrator, Manager, Inventory Staff
- Request:
  - `categoryId` UUID, required
  - `sku` string, required, unique
  - `productName` string, required
  - `description` string, optional
  - `sellingPrice` decimal, required, >= 0
  - `reorderLevel` int, optional, >= 0, default 0
  - `isActive` bool, optional, default true
- Response 201: `ProductResponse`
- Status codes: 201, 400, 401, 403, 409

### PUT /api/products/{id}

- Purpose: Update a product.
- Roles: Administrator, Manager, Inventory Staff
- Request: same fields as create
- Response 200: `ProductResponse`
- Status codes: 200, 400, 401, 403, 404, 409

### PATCH /api/products/{id}/status

- Purpose: Activate or deactivate a product.
- Roles: Administrator, Manager, Inventory Staff
- Request: `isActive` bool, required
- Response 204
- Status codes: 204, 400, 401, 403, 404

### DTO: ProductResponse

- `productId` UUID
- `categoryId` UUID
- `categoryName` string
- `sku` string
- `productName` string
- `description` string?
- `sellingPrice` decimal
- `reorderLevel` int
- `currentStock` int, derived from `StockMovements`
- `isActive` bool
- `createdAt` DateTime
- `updatedAt` DateTime

## Customers

### GET /api/customers

- Purpose: List customers.
- Roles: Administrator, Manager, Cashier
- Query: `search`, `isActive`, `pageNumber`, `pageSize`
- Response 200: paginated `CustomerResponse`
- Status codes: 200, 401, 403

### GET /api/customers/{id}

- Purpose: Get customer details.
- Roles: Administrator, Manager, Cashier
- Response 200: `CustomerResponse`
- Status codes: 200, 401, 403, 404

### GET /api/customers/{id}/sales

- Purpose: View customer purchase history.
- Roles: Administrator, Manager, Cashier
- Response 200: array of `SaleSummaryResponse`
- Status codes: 200, 401, 403, 404

### POST /api/customers

- Purpose: Create a customer.
- Roles: Administrator, Manager, Cashier
- Request:
  - `fullName` string, required
  - `phone` string, optional, unique when supplied
  - `email` string, optional
  - `address` string, optional
  - `notes` string, optional
  - `isActive` bool, optional, default true
- Response 201: `CustomerResponse`
- Status codes: 201, 400, 401, 403, 409

### PUT /api/customers/{id}

- Purpose: Update a customer.
- Roles: Administrator, Manager, Cashier
- Request: same fields as create
- Response 200: `CustomerResponse`
- Status codes: 200, 400, 401, 403, 404, 409

### DTO: CustomerResponse

- `customerId` UUID
- `fullName` string
- `phone` string?
- `email` string?
- `address` string?
- `notes` string?
- `isActive` bool
- `createdAt` DateTime

## Suppliers

### GET /api/suppliers

- Purpose: List suppliers.
- Roles: Administrator, Manager, Inventory Staff
- Query: `search`, `isActive`
- Response 200: array of `SupplierResponse`
- Status codes: 200, 401, 403

### GET /api/suppliers/{id}

- Purpose: Get supplier details.
- Roles: Administrator, Manager, Inventory Staff
- Response 200: `SupplierResponse`
- Status codes: 200, 401, 403, 404

### POST /api/suppliers

- Purpose: Create a supplier.
- Roles: Administrator, Manager, Inventory Staff
- Request:
  - `supplierName` string, required
  - `contactPerson` string, optional
  - `phone` string, optional
  - `email` string, optional
  - `address` string, optional
  - `isActive` bool, optional, default true
- Response 201: `SupplierResponse`
- Status codes: 201, 400, 401, 403

### PUT /api/suppliers/{id}

- Purpose: Update a supplier.
- Roles: Administrator, Manager, Inventory Staff
- Request: same fields as create
- Response 200: `SupplierResponse`
- Status codes: 200, 400, 401, 403, 404

### DTO: SupplierResponse

- `supplierId` UUID
- `supplierName` string
- `contactPerson` string?
- `phone` string?
- `email` string?
- `address` string?
- `isActive` bool
- `createdAt` DateTime

## Sales

### GET /api/sales

- Purpose: List sales.
- Roles: Administrator, Manager, Cashier
- Query: `status`, `customerId`, `from`, `to`, `pageNumber`, `pageSize`
- Response 200: paginated `SaleResponse`
- Status codes: 200, 401, 403

### GET /api/sales/{id}

- Purpose: Get sale details.
- Roles: Administrator, Manager, Cashier
- Response 200: `SaleResponse`
- Status codes: 200, 401, 403, 404

### POST /api/sales

- Purpose: Create a draft sale.
- Roles: Administrator, Manager, Cashier
- Request:
  - `customerId` UUID, optional
  - `discountId` UUID, optional
  - `items` array, optional
    - `productId` UUID, required
    - `quantity` int, required, > 0
    - `unitPrice` decimal, required, >= 0
- Response 201: `SaleResponse`
- Status codes: 201, 400, 401, 403

### PUT /api/sales/{id}

- Purpose: Update a draft sale.
- Roles: Administrator, Manager, Cashier
- Request: same fields as create, allowed only while status is Draft
- Response 200: `SaleResponse`
- Status codes: 200, 400, 401, 403, 404, 409

### POST /api/sales/{id}/items

- Purpose: Add an item to a draft sale.
- Roles: Administrator, Manager, Cashier
- Request:
  - `productId` UUID, required
  - `quantity` int, required, > 0
  - `unitPrice` decimal, required, >= 0
- Response 201: `SaleItemResponse`
- Status codes: 201, 400, 401, 403, 404, 409

### PUT /api/sales/{id}/items/{itemId}

- Purpose: Update a draft sale item.
- Roles: Administrator, Manager, Cashier
- Request:
  - `quantity` int, required, > 0
  - `unitPrice` decimal, required, >= 0
- Response 200: `SaleItemResponse`
- Status codes: 200, 400, 401, 403, 404, 409

### DELETE /api/sales/{id}/items/{itemId}

- Purpose: Remove an item from a draft sale.
- Roles: Administrator, Manager, Cashier
- Response 204
- Status codes: 204, 400, 401, 403, 404, 409

### POST /api/sales/{id}/payments

- Purpose: Record one or more payments for a sale.
- Roles: Administrator, Manager, Cashier
- Request:
  - `payments` array, required, at least one
    - `paymentMethod` string, required, allowed: Cash, Bank Transfer, Telebirr, Chapa
    - `amount` decimal, required, > 0
    - `referenceNumber` string, optional
    - `notes` string, optional
- Response 201: array of `PaymentResponse`
- Status codes: 201, 400, 401, 403, 404, 409

### POST /api/sales/{id}/complete

- Purpose: Complete a sale.
- Roles: Administrator, Manager, Cashier
- Validation:
  - Sale must be Draft.
  - Products must be active.
  - Sufficient stock must exist.
  - Recorded payments must cover the total.
- Response 200: `SaleResponse`
- Status codes: 200, 400, 401, 403, 404, 409

### POST /api/sales/{id}/cancel

- Purpose: Cancel a sale.
- Roles: Administrator, Manager
- Request: `cancellationReason` string, required
- Validation: completed sale cancellation creates reversal stock movements exactly once.
- Response 200: `SaleResponse`
- Status codes: 200, 400, 401, 403, 404, 409

### DTO: SaleResponse

- `saleId` UUID
- `saleNumber` string
- `customerId` UUID?
- `customerName` string?
- `cashierId` UUID
- `cashierName` string
- `loyaltyDiscountId` UUID?
- `saleStatus` string
- `subtotal` decimal
- `discountAmount` decimal
- `totalAmount` decimal
- `createdAt` DateTime
- `completedAt` DateTime?
- `cancelledAt` DateTime?
- `cancellationReason` string?
- `items` array of `SaleItemResponse`
- `payments` array of `PaymentResponse`

### DTO: SaleItemResponse

- `saleItemId` UUID
- `productId` UUID
- `productName` string
- `quantity` int
- `unitPrice` decimal
- `lineTotal` decimal
- `createdAt` DateTime

### DTO: PaymentResponse

- `paymentId` UUID
- `paymentMethod` string
- `amount` decimal
- `paymentStatus` string
- `referenceNumber` string?
- `paidAt` DateTime
- `recordedBy` UUID
- `recordedByName` string
- `notes` string?

## Purchases

### GET /api/purchase-orders

- Purpose: List purchase orders.
- Roles: Administrator, Manager, Inventory Staff
- Query: `status`, `supplierId`, `from`, `to`, `pageNumber`, `pageSize`
- Response 200: paginated `PurchaseOrderResponse`
- Status codes: 200, 401, 403

### GET /api/purchase-orders/{id}

- Purpose: Get purchase order details.
- Roles: Administrator, Manager, Inventory Staff
- Response 200: `PurchaseOrderResponse`
- Status codes: 200, 401, 403, 404

### POST /api/purchase-orders

- Purpose: Create a purchase order.
- Roles: Administrator, Manager, Inventory Staff
- Request:
  - `supplierId` UUID, required
  - `expectedDate` DateOnly, optional
  - `notes` string, optional
  - `items` array, required, at least one
    - `productId` UUID, required
    - `quantityOrdered` int, required, > 0
    - `unitCost` decimal, required, >= 0
- Response 201: `PurchaseOrderResponse`
- Status codes: 201, 400, 401, 403

### PUT /api/purchase-orders/{id}

- Purpose: Update a draft purchase order.
- Roles: Administrator, Manager, Inventory Staff
- Request: same fields as create
- Response 200: `PurchaseOrderResponse`
- Status codes: 200, 400, 401, 403, 404, 409

### POST /api/purchase-orders/{id}/receipts

- Purpose: Receive purchased items.
- Roles: Administrator, Manager, Inventory Staff
- Request:
  - `notes` string, optional
  - `items` array, required, at least one
    - `purchaseOrderItemId` UUID, required
    - `quantityReceived` int, required, > 0
    - `unitCost` decimal, required, >= 0
- Validation: cumulative received quantity cannot exceed ordered quantity unless explicitly approved.
- Response 201: `PurchaseReceiptResponse`
- Status codes: 201, 400, 401, 403, 404, 409

### DTO: PurchaseOrderResponse

- `purchaseOrderId` UUID
- `orderNumber` string
- `supplierId` UUID
- `supplierName` string
- `createdBy` UUID
- `createdByName` string
- `orderStatus` string
- `orderDate` DateOnly
- `expectedDate` DateOnly?
- `notes` string?
- `createdAt` DateTime
- `items` array of `PurchaseOrderItemResponse`
- `receipts` array of `PurchaseReceiptResponse`

### DTO: PurchaseOrderItemResponse

- `purchaseOrderItemId` UUID
- `productId` UUID
- `productName` string
- `quantityOrdered` int
- `quantityReceived` int, derived from receipt items
- `unitCost` decimal
- `lineTotal` decimal
- `createdAt` DateTime

### DTO: PurchaseReceiptResponse

- `purchaseReceiptId` UUID
- `receiptNumber` string
- `receivedBy` UUID
- `receivedByName` string
- `receivedAt` DateTime
- `notes` string?
- `items` array of `PurchaseReceiptItemResponse`

### DTO: PurchaseReceiptItemResponse

- `purchaseReceiptItemId` UUID
- `purchaseOrderItemId` UUID
- `quantityReceived` int
- `unitCost` decimal

## Inventory

### GET /api/inventory/stock-levels

- Purpose: List current stock levels.
- Roles: Administrator, Manager, Inventory Staff
- Query: `search`, `categoryId`, `lowStockOnly`
- Response 200: array of `StockLevelResponse`
- Status codes: 200, 401, 403

### POST /api/inventory/adjustments

- Purpose: Adjust stock with a reason.
- Roles: Administrator, Manager, Inventory Staff
- Request:
  - `productId` UUID, required
  - `mode` string, required, allowed: Adjust, Reconcile
  - `quantity` int, required
  - `reason` string, required
- Validation: resulting stock cannot be negative.
- Response 201: `StockMovementResponse`
- Status codes: 201, 400, 401, 403, 409

### DTO: StockLevelResponse

- `productId` UUID
- `productName` string
- `sku` string
- `categoryName` string
- `currentStock` int
- `reorderLevel` int
- `isLowStock` bool

## Stock Movements

### GET /api/stock-movements

- Purpose: List stock movement history.
- Roles: Administrator, Manager, Inventory Staff
- Query: `productId`, `movementType`, `from`, `to`, `pageNumber`, `pageSize`
- Response 200: paginated `StockMovementResponse`
- Status codes: 200, 401, 403

### DTO: StockMovementResponse

- `stockMovementId` UUID
- `productId` UUID
- `productName` string
- `movementType` string
- `quantityChange` int
- `referenceType` string?
- `referenceId` UUID?
- `recordedBy` UUID
- `recordedByName` string
- `reason` string?
- `createdAt` DateTime

## Stock Reconciliation

### GET /api/stock-reconciliations

- Purpose: List stock reconciliations.
- Roles: Administrator, Manager, Inventory Staff
- Query: `status`, `from`, `to`
- Response 200: array of `StockReconciliationResponse`
- Status codes: 200, 401, 403

### POST /api/stock-reconciliations

- Purpose: Create a stock reconciliation.
- Roles: Administrator, Manager, Inventory Staff
- Request:
  - `reconciliationDate` DateOnly, required
  - `notes` string, optional
  - `items` array, required, at least one
    - `productId` UUID, required
    - `systemQuantity` int, required
    - `physicalQuantity` int, required, >= 0
    - `notes` string, optional
- Response 201: `StockReconciliationResponse`
- Status codes: 201, 400, 401, 403

### POST /api/stock-reconciliations/{id}/complete

- Purpose: Complete a stock reconciliation.
- Roles: Administrator, Manager, Inventory Staff
- Validation: creates stock movement for each non-zero difference exactly once.
- Response 200: `StockReconciliationResponse`
- Status codes: 200, 400, 401, 403, 404, 409

### DTO: StockReconciliationResponse

- `reconciliationId` UUID
- `countedBy` UUID
- `countedByName` string
- `reconciliationDate` DateOnly
- `status` string
- `notes` string?
- `createdAt` DateTime
- `completedAt` DateTime?
- `items` array of `StockReconciliationItemResponse`

### DTO: StockReconciliationItemResponse

- `reconciliationItemId` UUID
- `productId` UUID
- `productName` string
- `systemQuantity` int
- `physicalQuantity` int
- `differenceQuantity` int
- `notes` string?

## Reports

### GET /api/reports/daily-sales

- Purpose: Daily sales report.
- Roles: Administrator, Manager
- Query: `date` DateOnly, required
- Response 200: `DailySalesReportResponse`
- Status codes: 200, 400, 401, 403

### GET /api/reports/stock

- Purpose: Current stock report.
- Roles: Administrator, Manager
- Response 200: array of `StockLevelResponse`
- Status codes: 200, 401, 403

### GET /api/reports/payment-summary

- Purpose: Payment summary report.
- Roles: Administrator, Manager
- Query: `from` DateOnly, `to` DateOnly
- Response 200: `PaymentSummaryReportResponse`
- Status codes: 200, 400, 401, 403

### DTO: DailySalesReportResponse

- `date` DateOnly
- `totalSales` int
- `totalRevenue` decimal
- `totalDiscount` decimal
- `paymentSummary` array of `{ paymentMethod, amount }`

### DTO: PaymentSummaryReportResponse

- `from` DateOnly
- `to` DateOnly
- `totalCollected` decimal
- `byMethod` array of `{ paymentMethod, amount }`

## Audit Logs

### GET /api/audit-logs

- Purpose: List audit logs.
- Roles: Administrator
- Query: `actorUserId`, `entityName`, `from`, `to`, `pageNumber`, `pageSize`
- Response 200: paginated `AuditLogResponse`
- Status codes: 200, 401, 403

### DTO: AuditLogResponse

- `auditLogId` UUID
- `actorUserId` UUID?
- `actorName` string?
- `action` string
- `entityName` string
- `entityId` UUID?
- `oldValues` object?
- `newValues` object?
- `createdAt` DateTime

## Customer Feedback

### GET /api/customer-feedback

- Purpose: List customer feedback.
- Roles: Administrator, Manager, Cashier
- Query: `customerId`
- Response 200: array of `CustomerFeedbackResponse`
- Status codes: 200, 401, 403

### POST /api/customer-feedback

- Purpose: Record customer feedback.
- Roles: Administrator, Manager, Cashier
- Request:
  - `customerId` UUID, required
  - `rating` int, optional, range 1-5
  - `feedbackText` string, required
- Response 201: `CustomerFeedbackResponse`
- Status codes: 201, 400, 401, 403

### DTO: CustomerFeedbackResponse

- `feedbackId` UUID
- `customerId` UUID
- `customerName` string
- `recordedBy` UUID
- `recordedByName` string
- `rating` int?
- `feedbackText` string
- `createdAt` DateTime

## Follow-ups

### GET /api/follow-ups

- Purpose: List follow-ups.
- Roles: Administrator, Manager
- Query: `customerId`, `assignedTo`, `status`
- Response 200: array of `FollowUpResponse`
- Status codes: 200, 401, 403

### POST /api/follow-ups

- Purpose: Create a follow-up.
- Roles: Administrator, Manager
- Request:
  - `customerId` UUID, required
  - `assignedTo` UUID, optional
  - `subject` string, required
  - `description` string, optional
  - `dueAt` DateTime, optional
  - `status` string, optional, default `Open`
- Response 201: `FollowUpResponse`
- Status codes: 201, 400, 401, 403

### PUT /api/follow-ups/{id}

- Purpose: Update a follow-up.
- Roles: Administrator, Manager
- Request: same fields as create
- Response 200: `FollowUpResponse`
- Status codes: 200, 400, 401, 403, 404

### PATCH /api/follow-ups/{id}/status

- Purpose: Update follow-up status.
- Roles: Administrator, Manager
- Request: `status` string, required
- Response 204
- Status codes: 204, 400, 401, 403, 404

### DTO: FollowUpResponse

- `followUpId` UUID
- `customerId` UUID
- `customerName` string
- `assignedTo` UUID?
- `assignedToName` string?
- `createdBy` UUID
- `createdByName` string
- `subject` string
- `description` string?
- `dueAt` DateTime?
- `status` string
- `completedAt` DateTime?
- `createdAt` DateTime

## Loyalty Discounts

### GET /api/loyalty-discounts

- Purpose: List loyalty discounts.
- Roles: Administrator, Manager
- Query: `customerId`, `isActive`
- Response 200: array of `LoyaltyDiscountResponse`
- Status codes: 200, 401, 403

### POST /api/loyalty-discounts

- Purpose: Create a loyalty discount.
- Roles: Administrator, Manager
- Request:
  - `customerId` UUID, optional
  - `discountName` string, required
  - `discountType` string, required, allowed: Percentage, FixedAmount
  - `discountValue` decimal, required, >= 0
  - `minimumPurchase` decimal, optional, >= 0, default 0
  - `isActive` bool, optional, default true
  - `validFrom` DateTime, optional
  - `validUntil` DateTime, optional
- Response 201: `LoyaltyDiscountResponse`
- Status codes: 201, 400, 401, 403

### PUT /api/loyalty-discounts/{id}

- Purpose: Update a loyalty discount.
- Roles: Administrator, Manager
- Request: same fields as create
- Response 200: `LoyaltyDiscountResponse`
- Status codes: 200, 400, 401, 403, 404

### DTO: LoyaltyDiscountResponse

- `discountId` UUID
- `customerId` UUID?
- `customerName` string?
- `discountName` string
- `discountType` string
- `discountValue` decimal
- `minimumPurchase` decimal
- `isActive` bool
- `validFrom` DateTime?
- `validUntil` DateTime?
