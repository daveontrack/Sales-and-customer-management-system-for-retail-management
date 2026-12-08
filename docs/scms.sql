CREATE TABLE "Roles" (
  "role_id" uuid PRIMARY KEY NOT NULL DEFAULT (gen_random_uuid()),
  "role_name" varchar(30) UNIQUE NOT NULL,
  "description" varchar(255)
);

CREATE TABLE "Users" (
  "user_id" uuid PRIMARY KEY NOT NULL DEFAULT (gen_random_uuid()),
  "role_id" uuid NOT NULL,
  "username" varchar(80) UNIQUE NOT NULL,
  "password_hash" text NOT NULL,
  "full_name" varchar(150) NOT NULL,
  "phone" varchar(30) UNIQUE,
  "email" varchar(150) UNIQUE,
  "is_active" boolean NOT NULL DEFAULT true,
  "created_at" timestamptz NOT NULL DEFAULT (CURRENT_TIMESTAMP),
  "updated_at" timestamptz NOT NULL DEFAULT (CURRENT_TIMESTAMP)
);

CREATE TABLE "AuditLogs" (
  "audit_log_id" uuid PRIMARY KEY NOT NULL DEFAULT (gen_random_uuid()),
  "actor_user_id" uuid,
  "action" varchar(60) NOT NULL,
  "entity_name" varchar(80) NOT NULL,
  "entity_id" uuid,
  "old_values" jsonb,
  "new_values" jsonb,
  "created_at" timestamptz NOT NULL DEFAULT (CURRENT_TIMESTAMP)
);

CREATE TABLE "Categories" (
  "category_id" uuid PRIMARY KEY NOT NULL DEFAULT (gen_random_uuid()),
  "category_name" varchar(100) UNIQUE NOT NULL,
  "description" text,
  "is_active" boolean NOT NULL DEFAULT true,
  "created_at" timestamptz NOT NULL DEFAULT (CURRENT_TIMESTAMP)
);

CREATE TABLE "Products" (
  "product_id" uuid PRIMARY KEY NOT NULL DEFAULT (gen_random_uuid()),
  "category_id" uuid NOT NULL,
  "sku" varchar(60) UNIQUE NOT NULL,
  "product_name" varchar(160) NOT NULL,
  "description" text,
  "selling_price" numeric(12,2) NOT NULL,
  "reorder_level" integer NOT NULL DEFAULT 0,
  "is_active" boolean NOT NULL DEFAULT true,
  "created_at" timestamptz NOT NULL DEFAULT (CURRENT_TIMESTAMP),
  "updated_at" timestamptz NOT NULL DEFAULT (CURRENT_TIMESTAMP)
);

CREATE TABLE "Customers" (
  "customer_id" uuid PRIMARY KEY NOT NULL DEFAULT (gen_random_uuid()),
  "full_name" varchar(150) NOT NULL,
  "phone" varchar(30) UNIQUE,
  "email" varchar(150),
  "address" text,
  "notes" text,
  "is_active" boolean NOT NULL DEFAULT true,
  "created_at" timestamptz NOT NULL DEFAULT (CURRENT_TIMESTAMP)
);

CREATE TABLE "Suppliers" (
  "supplier_id" uuid PRIMARY KEY NOT NULL DEFAULT (gen_random_uuid()),
  "supplier_name" varchar(160) NOT NULL,
  "contact_person" varchar(150),
  "phone" varchar(30),
  "email" varchar(150),
  "address" text,
  "is_active" boolean NOT NULL DEFAULT true,
  "created_at" timestamptz NOT NULL DEFAULT (CURRENT_TIMESTAMP)
);

CREATE TABLE "Sales" (
  "sale_id" uuid PRIMARY KEY NOT NULL DEFAULT (gen_random_uuid()),
  "customer_id" uuid,
  "cashier_id" uuid NOT NULL,
  "loyalty_discount_id" uuid,
  "sale_number" varchar(40) UNIQUE NOT NULL,
  "sale_status" varchar(20) NOT NULL DEFAULT 'Draft',
  "subtotal" numeric(12,2) NOT NULL DEFAULT 0,
  "discount_amount" numeric(12,2) NOT NULL DEFAULT 0,
  "total_amount" numeric(12,2) NOT NULL DEFAULT 0,
  "created_at" timestamptz NOT NULL DEFAULT (CURRENT_TIMESTAMP),
  "completed_at" timestamptz,
  "cancelled_at" timestamptz,
  "cancellation_reason" text
);

CREATE TABLE "SaleItems" (
  "sale_item_id" uuid PRIMARY KEY NOT NULL DEFAULT (gen_random_uuid()),
  "sale_id" uuid NOT NULL,
  "product_id" uuid NOT NULL,
  "quantity" integer NOT NULL,
  "unit_price" numeric(12,2) NOT NULL,
  "line_total" numeric(12,2) NOT NULL,
  "created_at" timestamptz NOT NULL DEFAULT (CURRENT_TIMESTAMP)
);

CREATE TABLE "Payments" (
  "payment_id" uuid PRIMARY KEY NOT NULL DEFAULT (gen_random_uuid()),
  "sale_id" uuid NOT NULL,
  "payment_method" varchar(30) NOT NULL,
  "amount" numeric(12,2) NOT NULL,
  "payment_status" varchar(20) NOT NULL DEFAULT 'Recorded',
  "reference_number" varchar(100),
  "paid_at" timestamptz NOT NULL DEFAULT (CURRENT_TIMESTAMP),
  "recorded_by" uuid NOT NULL,
  "notes" text
);

CREATE TABLE "PurchaseOrders" (
  "purchase_order_id" uuid PRIMARY KEY NOT NULL DEFAULT (gen_random_uuid()),
  "supplier_id" uuid NOT NULL,
  "created_by" uuid NOT NULL,
  "order_number" varchar(40) UNIQUE NOT NULL,
  "order_status" varchar(20) NOT NULL DEFAULT 'Draft',
  "order_date" date NOT NULL DEFAULT (CURRENT_DATE),
  "expected_date" date,
  "notes" text,
  "created_at" timestamptz NOT NULL DEFAULT (CURRENT_TIMESTAMP)
);

CREATE TABLE "PurchaseOrderItems" (
  "purchase_order_item_id" uuid PRIMARY KEY NOT NULL DEFAULT (gen_random_uuid()),
  "purchase_order_id" uuid NOT NULL,
  "product_id" uuid NOT NULL,
  "quantity_ordered" integer NOT NULL,
  "unit_cost" numeric(12,2) NOT NULL,
  "line_total" numeric(12,2) NOT NULL,
  "created_at" timestamptz NOT NULL DEFAULT (CURRENT_TIMESTAMP)
);

CREATE TABLE "PurchaseReceipts" (
  "purchase_receipt_id" uuid PRIMARY KEY NOT NULL DEFAULT (gen_random_uuid()),
  "purchase_order_id" uuid NOT NULL,
  "received_by" uuid NOT NULL,
  "receipt_number" varchar(40) UNIQUE NOT NULL,
  "received_at" timestamptz NOT NULL DEFAULT (CURRENT_TIMESTAMP),
  "notes" text
);

CREATE TABLE "PurchaseReceiptItems" (
  "purchase_receipt_item_id" uuid PRIMARY KEY NOT NULL DEFAULT (gen_random_uuid()),
  "purchase_receipt_id" uuid NOT NULL,
  "purchase_order_item_id" uuid NOT NULL,
  "quantity_received" integer NOT NULL,
  "unit_cost" numeric(12,2) NOT NULL
);

CREATE TABLE "StockMovements" (
  "stock_movement_id" uuid PRIMARY KEY NOT NULL DEFAULT (gen_random_uuid()),
  "product_id" uuid NOT NULL,
  "movement_type" varchar(30) NOT NULL,
  "quantity_change" integer NOT NULL,
  "reference_type" varchar(40),
  "reference_id" uuid,
  "recorded_by" uuid NOT NULL,
  "reason" text,
  "created_at" timestamptz NOT NULL DEFAULT (CURRENT_TIMESTAMP)
);

CREATE TABLE "StockReconciliations" (
  "reconciliation_id" uuid PRIMARY KEY NOT NULL DEFAULT (gen_random_uuid()),
  "counted_by" uuid NOT NULL,
  "reconciliation_date" date NOT NULL DEFAULT (CURRENT_DATE),
  "status" varchar(20) NOT NULL DEFAULT 'Draft',
  "notes" text,
  "created_at" timestamptz NOT NULL DEFAULT (CURRENT_TIMESTAMP),
  "completed_at" timestamptz
);

CREATE TABLE "StockReconciliationItems" (
  "reconciliation_item_id" uuid PRIMARY KEY NOT NULL DEFAULT (gen_random_uuid()),
  "reconciliation_id" uuid NOT NULL,
  "product_id" uuid NOT NULL,
  "system_quantity" integer NOT NULL,
  "physical_quantity" integer NOT NULL,
  "difference_quantity" integer NOT NULL,
  "notes" text
);

CREATE TABLE "CustomerFeedback" (
  "feedback_id" uuid PRIMARY KEY NOT NULL DEFAULT (gen_random_uuid()),
  "customer_id" uuid NOT NULL,
  "recorded_by" uuid NOT NULL,
  "rating" integer,
  "feedback_text" text NOT NULL,
  "created_at" timestamptz NOT NULL DEFAULT (CURRENT_TIMESTAMP)
);

CREATE TABLE "FollowUps" (
  "follow_up_id" uuid PRIMARY KEY NOT NULL DEFAULT (gen_random_uuid()),
  "customer_id" uuid NOT NULL,
  "assigned_to" uuid,
  "created_by" uuid NOT NULL,
  "subject" varchar(160) NOT NULL,
  "description" text,
  "due_at" timestamptz,
  "status" varchar(20) NOT NULL DEFAULT 'Open',
  "completed_at" timestamptz,
  "created_at" timestamptz NOT NULL DEFAULT (CURRENT_TIMESTAMP)
);

CREATE TABLE "LoyaltyDiscounts" (
  "discount_id" uuid PRIMARY KEY NOT NULL DEFAULT (gen_random_uuid()),
  "customer_id" uuid,
  "discount_name" varchar(120) NOT NULL,
  "discount_type" varchar(20) NOT NULL,
  "discount_value" numeric(12,2) NOT NULL,
  "minimum_purchase" numeric(12,2) NOT NULL DEFAULT 0,
  "is_active" boolean NOT NULL DEFAULT true,
  "valid_from" timestamptz,
  "valid_until" timestamptz
);

COMMENT ON TABLE "Roles" IS 'Predefined employee roles: Administrator, Manager, Cashier, Inventory Staff.';

COMMENT ON TABLE "Users" IS 'Employee login identities and profile information. Passwords must be securely hashed.';

COMMENT ON TABLE "AuditLogs" IS 'entity_name + entity_id is a polymorphic reference, not a conventional foreign key. actor_user_id can be null for system events.';

COMMENT ON TABLE "Products" IS 'Current stock is derived from StockMovements. selling_price and reorder_level must be non-negative.';

COMMENT ON TABLE "Sales" IS 'Allowed sale_status values: Draft, Completed, Cancelled. customer_id and loyalty_discount_id are optional.';

COMMENT ON TABLE "SaleItems" IS 'Associative table between Sales and Products. quantity must be greater than zero. unit_price preserves the sale-time price.';

COMMENT ON TABLE "Payments" IS 'Allowed payment methods: Cash, Bank Transfer, Telebirr, Chapa. Payments can be split across multiple records. Payment amount must be greater than zero.';

COMMENT ON TABLE "PurchaseOrders" IS 'Allowed order_status values: Draft, Ordered, PartiallyReceived, Received, Cancelled.';

COMMENT ON TABLE "PurchaseOrderItems" IS 'Associative table between PurchaseOrders and Products. quantity_ordered must be greater than zero.';

COMMENT ON TABLE "PurchaseReceipts" IS 'Each receipt represents a delivery against a purchase order. Multiple partial receipts are supported.';

COMMENT ON TABLE "PurchaseReceiptItems" IS 'Records actual quantities received for individual purchase order lines. quantity_received must be greater than zero.';

COMMENT ON TABLE "StockMovements" IS 'Immutable stock ledger. quantity_change is signed and cannot be zero. reference_type + reference_id is polymorphic, not a conventional foreign key.';

COMMENT ON TABLE "StockReconciliations" IS 'Allowed status values: Draft, Completed, Cancelled.';

COMMENT ON TABLE "StockReconciliationItems" IS 'Associative table between StockReconciliations and Products. difference_quantity = physical_quantity - system_quantity.';

COMMENT ON TABLE "CustomerFeedback" IS 'Optional rating must be between 1 and 5.';

COMMENT ON TABLE "FollowUps" IS 'Allowed status values: Open, InProgress, Completed, Cancelled. assigned_to is optional.';

COMMENT ON TABLE "LoyaltyDiscounts" IS 'Allowed discount_type values: Percentage, FixedAmount. customer_id is optional. valid_until must be later than valid_from when both are supplied.';

ALTER TABLE "Users" ADD FOREIGN KEY ("role_id") REFERENCES "Roles" ("role_id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "AuditLogs" ADD FOREIGN KEY ("actor_user_id") REFERENCES "Users" ("user_id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "Products" ADD FOREIGN KEY ("category_id") REFERENCES "Categories" ("category_id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "Sales" ADD FOREIGN KEY ("customer_id") REFERENCES "Customers" ("customer_id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "Sales" ADD FOREIGN KEY ("cashier_id") REFERENCES "Users" ("user_id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "Sales" ADD FOREIGN KEY ("loyalty_discount_id") REFERENCES "LoyaltyDiscounts" ("discount_id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "SaleItems" ADD FOREIGN KEY ("sale_id") REFERENCES "Sales" ("sale_id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "SaleItems" ADD FOREIGN KEY ("product_id") REFERENCES "Products" ("product_id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "Payments" ADD FOREIGN KEY ("sale_id") REFERENCES "Sales" ("sale_id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "Payments" ADD FOREIGN KEY ("recorded_by") REFERENCES "Users" ("user_id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "PurchaseOrders" ADD FOREIGN KEY ("supplier_id") REFERENCES "Suppliers" ("supplier_id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "PurchaseOrders" ADD FOREIGN KEY ("created_by") REFERENCES "Users" ("user_id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "PurchaseOrderItems" ADD FOREIGN KEY ("purchase_order_id") REFERENCES "PurchaseOrders" ("purchase_order_id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "PurchaseOrderItems" ADD FOREIGN KEY ("product_id") REFERENCES "Products" ("product_id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "PurchaseReceipts" ADD FOREIGN KEY ("purchase_order_id") REFERENCES "PurchaseOrders" ("purchase_order_id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "PurchaseReceipts" ADD FOREIGN KEY ("received_by") REFERENCES "Users" ("user_id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "PurchaseReceiptItems" ADD FOREIGN KEY ("purchase_receipt_id") REFERENCES "PurchaseReceipts" ("purchase_receipt_id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "PurchaseReceiptItems" ADD FOREIGN KEY ("purchase_order_item_id") REFERENCES "PurchaseOrderItems" ("purchase_order_item_id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "StockMovements" ADD FOREIGN KEY ("product_id") REFERENCES "Products" ("product_id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "StockMovements" ADD FOREIGN KEY ("recorded_by") REFERENCES "Users" ("user_id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "StockReconciliations" ADD FOREIGN KEY ("counted_by") REFERENCES "Users" ("user_id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "StockReconciliationItems" ADD FOREIGN KEY ("reconciliation_id") REFERENCES "StockReconciliations" ("reconciliation_id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "StockReconciliationItems" ADD FOREIGN KEY ("product_id") REFERENCES "Products" ("product_id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "CustomerFeedback" ADD FOREIGN KEY ("customer_id") REFERENCES "Customers" ("customer_id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "CustomerFeedback" ADD FOREIGN KEY ("recorded_by") REFERENCES "Users" ("user_id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "FollowUps" ADD FOREIGN KEY ("customer_id") REFERENCES "Customers" ("customer_id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "FollowUps" ADD FOREIGN KEY ("assigned_to") REFERENCES "Users" ("user_id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "FollowUps" ADD FOREIGN KEY ("created_by") REFERENCES "Users" ("user_id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "LoyaltyDiscounts" ADD FOREIGN KEY ("customer_id") REFERENCES "Customers" ("customer_id") DEFERRABLE INITIALLY IMMEDIATE;


