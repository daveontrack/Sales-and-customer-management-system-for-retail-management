import type { Row, Sale } from '../types'

export const toEmployeeRow = (e: any): Row => ({
  id: e.employeeId ?? e.userId,
  Name: e.fullName ?? e.name ?? '',
  Username: e.username ?? '',
  Password: '',
  Role: e.roleName ?? e.role ?? '',
  Status: e.isActive === false ? 'Inactive' : 'Active',
  Phone: e.phone ?? '',
  Email: e.email ?? '',
})

export const toCategoryRow = (c: any): Row => ({
  id: c.categoryId ?? c.id,
  Name: c.categoryName ?? c.name ?? '',
  Description: c.description ?? '',
})

export const toProductRow = (p: any): Row => ({
  id: p.productId ?? p.id,
  Name: p.productName ?? p.name ?? '',
  SKU: p.sku ?? '',
  Category: p.categoryName ?? p.category ?? '',
  Unit: p.unit ?? 'piece',
  Cost: String(p.costPrice ?? p.cost ?? ''),
  Price: String(p.sellingPrice ?? p.price ?? ''),
  Stock: String(p.currentStock ?? p.stock ?? 0),
  Status: p.isActive === false ? 'Inactive' : 'Active',
  _categoryId: p.categoryId ?? '',
})

export const toCustomerRow = (c: any): Row => ({
  id: c.customerId ?? c.id,
  Name: c.fullName ?? c.name ?? '',
  Phone: c.phone ?? '',
  'Loyalty %': String(c.loyaltyPercent ?? c.loyaltyPercentage ?? 0),
  Feedback: '',
  'Follow-up': '',
  'Follow-up Status': '',
  Status: c.isActive === false ? 'Inactive' : 'Active',
})

export const toSupplierRow = (s: any): Row => ({
  id: s.supplierId ?? s.id,
  Name: s.supplierName ?? s.name ?? '',
  Phone: s.phone ?? '',
  Email: s.email ?? '',
  Address: s.address ?? '',
  Status: s.isActive === false ? 'Inactive' : 'Active',
})

export const toSale = (s: any): Sale => ({
  id: s.saleId ?? s.id,
  saleNumber: s.saleNumber,
  _saleId: s.saleId ?? s.id,
  customer: s.customerName ?? s.customer ?? 'Walk-in customer',
  customerId: s.customerId,
  method: (s.payments?.map((p: any) => p.paymentMethod).join(', ')) || s.method || '',
  total: Number(s.totalAmount ?? s.total ?? 0),
  date: (s.createdAt ?? s.date ?? '').toString().slice(0, 10),
  items: s.items?.map((i: any) => `${i.quantity} × ${i.productName} — ${i.lineTotal}`),
  status: s.saleStatus ?? s.status ?? 'Completed',
  amountPaid: s.payments?.reduce((n: number, p: any) => n + Number(p.amount ?? 0), 0),
  discount: 0,
  cart: {},
  lineItems: s.items?.map((i: any) => ({
    productId: i.productId,
    quantity: i.quantity,
    unitPrice: Number(i.unitPrice),
    lineTotal: Number(i.lineTotal),
  })),
  payments: s.payments?.map((p: any) => ({
    method: p.paymentMethod,
    amount: Number(p.amount),
    reference: p.referenceNumber,
  })),
}) as Sale

// Reverse mappers (frontend Row -> backend request body)
export const employeeToReq = (row: Row, roleId: string) => ({
  username: row.Username,
  fullName: row.Name,
  roleId,
  phone: row.Phone || null,
  email: row.Email || null,
  isActive: row.Status === 'Active',
  password: row.Password || undefined,
})

export const categoryToReq = (row: Row) => ({
  categoryName: row.Name,
  description: row.Description || null,
  isActive: true,
})

export const productToReq = (row: Row) => ({
  sku: row.SKU,
  productName: row.Name,
  categoryId: row._categoryId && row._categoryId !== '' ? row._categoryId : undefined,
  costPrice: Number(row.Cost || 0),
  sellingPrice: Number(row.Price || 0),
  reorderLevel: 0,
  isActive: row.Status === 'Active',
  openingStock: row.Stock ? Number(row.Stock) : undefined,
})

export const customerToReq = (row: Row) => ({
  fullName: row.Name,
  phone: row.Phone || null,
  loyaltyPercent: Number(row['Loyalty %'] || 0),
  isActive: true,
})

export const supplierToReq = (row: Row) => ({
  supplierName: row.Name,
  phone: row.Phone || null,
  email: row.Email || null,
  address: row.Address || null,
  isActive: true,
})