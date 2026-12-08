import type { Row } from './types'

export const methods = ['Cash', 'Bank Transfer', 'Telebirr', 'Chapa']

export const roles = ['Administrator', 'Manager', 'Cashier', 'Inventory Staff']

export const access: Record<string, string[]> = {
  Manager: ['Dashboard', 'POS / Sales', 'Products', 'Categories', 'Inventory', 'Purchases', 'Customers', 'Suppliers', 'Reports', 'Settings'],
  Cashier: ['Dashboard', 'POS / Sales', 'Products', 'Categories', 'Customers', 'Settings'],
  'Inventory Staff': ['Dashboard', 'Products', 'Categories', 'Inventory', 'Purchases', 'Suppliers', 'Settings'],
}

export const groups: Record<string, string[]> = {
  WORKSPACE: ['Dashboard', 'POS / Sales', 'Products', 'Categories', 'Inventory', 'Purchases'],
  RELATIONSHIPS: ['Customers', 'Suppliers'],
  ADMINISTRATION: ['Reports', 'Employees', 'Audit Logs', 'Settings'],
}

export const schemas: Record<string, string[]> = {
  Products: ['Name', 'SKU', 'Category', 'Unit', 'Cost', 'Price', 'Stock'],
  Categories: ['Name', 'Description'],
  Customers: ['Name', 'Phone', 'Loyalty %', 'Feedback', 'Follow-up', 'Follow-up Status'],
  Suppliers: ['Name', 'Phone', 'Email', 'Address'],
  Employees: ['Name', 'Username', 'Password', 'Role'],
}

export const numeric = ['Cost', 'Price', 'Stock', 'Quantity', 'Received', 'Loyalty %']

export const pageToPath: Record<string, string> = {
  Dashboard: '/dashboard',
  'POS / Sales': '/sales',
  Products: '/products',
  Categories: '/categories',
  Inventory: '/inventory',
  Purchases: '/purchases',
  Customers: '/customers',
  Suppliers: '/suppliers',
  Reports: '/reports',
  Employees: '/employees',
  'Audit Logs': '/audit-logs',
  Settings: '/settings',
}

export const pathToPage: Record<string, string> = Object.fromEntries(
  Object.entries(pageToPath).map(([page, path]) => [path, page]),
)

export const panel = 'rounded-xl border border-[#e2e9e2] bg-white shadow-[0_2px_4px_#173d2a06]'
export const control = 'min-h-11 rounded-lg border border-[#d8e3da] bg-white px-3 text-sm text-[#243b30]'
export const primary = 'min-h-11 rounded-lg bg-[#2e7d32] px-4 text-sm font-semibold text-white hover:bg-[#24642a] disabled:cursor-not-allowed disabled:bg-[#526b55]'
export const badge = 'rounded-full bg-[#e9f4ea] px-2.5 py-1 text-xs font-semibold text-[#24602e]'
