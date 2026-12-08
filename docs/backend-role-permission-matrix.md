# Backend Role Permission Matrix

## Roles

1. Administrator
2. Manager
3. Cashier
4. Inventory Staff

## Proposed Permission Matrix

| Feature | Administrator | Manager | Cashier | Inventory Staff |
|---|---|---|---|---|
| Employee management | Full | No | No | No |
| Products | Full | Manage | View | Manage |
| Categories | Full | Manage | View | Manage |
| Sales | Full | Manage | Manage | No |
| Payments | Full | Manage | Manage | No |
| Customers | Full | Manage | Manage | No |
| Suppliers | Full | Manage | No | Manage |
| Purchases | Full | Manage | No | Manage |
| Inventory | Full | Manage | No | Manage |
| Reports | Full | View | No | No |
| Audit logs | Full | No | No | No |
| Follow-ups | Full | Manage | No | No |

## Endpoint Authorization Requirements

- `/api/auth/*`: public login; authenticated password change.
- `/api/roles/*`: Administrator only.
- `/api/employees/*`: Administrator only.
- `/api/categories/*`: read access for authorized staff; write access for Administrator, Manager, and Inventory Staff.
- `/api/products/*`: read access for authorized staff; write access for Administrator, Manager, and Inventory Staff.
- `/api/customers/*`: read and write access for Administrator, Manager, and Cashier.
- `/api/suppliers/*`: read and write access for Administrator, Manager, and Inventory Staff.
- `/api/sales/*`: read and write access for Administrator, Manager, and Cashier.
- `/api/payments/*`: read and write access for Administrator, Manager, and Cashier.
- `/api/purchase-orders/*`: read and write access for Administrator, Manager, and Inventory Staff.
- `/api/inventory/*` and `/api/stock-movements/*`: read and write access for Administrator, Manager, and Inventory Staff.
- `/api/reports/*`: read access for Administrator and Manager.
- `/api/audit-logs/*`: Administrator only.
- `/api/customer-feedback/*`: read and write access according to customer-facing roles; Manager and Administrator manage follow-ups.
- `/api/follow-ups/*`: read and write access for Administrator and Manager.
- `/api/loyalty-discounts/*`: read and write access for Administrator and Manager.

## Differences From Frontend Permissions

The frontend permission configuration in `frontend/src/constants.ts` is mostly aligned with the proposed matrix. The following differences were identified:

- The proposed matrix grants Cashier `View` access to Products and Categories. The frontend does not include Products or Categories in the Cashier access list.
- The frontend does not list Employees, Audit Logs, or Reports for Manager, but the proposed matrix grants Manager report viewing only. This is aligned.
- The frontend stores role-based page access, not endpoint-level authorization. Endpoint authorization must still be enforced by the ASP.NET Core API.
- The frontend uses `Administrator` as the implicit full-access role because it is not listed in the `access` map. The backend must explicitly assign full access to Administrator.
- Follow-up and purchase status labels differ between frontend and approved database values. The backend must use the approved database values: `Open`, `InProgress`, `Completed`, `Cancelled` for follow-ups and `Draft`, `Ordered`, `PartiallyReceived`, `Received`, `Cancelled` for purchase orders.

## Permission Enforcement

- Role checks must be enforced server-side using ASP.NET Core authorization policies.
- Hiding frontend controls is not sufficient.
- JWT claims must include the user role.
- Inactive users must not be authorized even if their credentials are valid.
