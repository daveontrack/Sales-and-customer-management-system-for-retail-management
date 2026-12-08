import { day } from '../utils'
import { methods, schemas } from '../constants'
import type { Row, Sale } from '../types'

export const seedSales: Sale[] = Array.from({ length: 34 }, (_, i) => ({
  id: `SC-${1048 - i}`,
  customer: ['Walk-in customer', 'Hana Bekele', 'Samuel Tesfaye', 'Mekdes Alemu'][i % 4],
  method: methods[(i * 3) % 4],
  total: [2450, 1750, 4200, 860, 3400, 5100, 1250][i % 7],
  date: day(-Math.floor(i / 5)),
}))

export const initialDb: Record<string, Row[]> = {
  Products: [
    ['Ethiopian Coffee Beans', 'CF-001', 'Beverages', 'pack', 420, 650, 34],
    ['Sunflower Oil 1L', 'OL-002', 'Pantry', 'litre', 220, 295, 4],
    ['Teff Flour 5kg', 'FL-003', 'Pantry', 'kg', 640, 850, 16],
    ['Bottled Water 1L', 'BV-004', 'Beverages', 'piece', 20, 35, 72],
    ['Laundry Detergent', 'HH-005', 'Household', 'piece', 110, 155, 3],
    ['White Sugar 1kg', 'PN-006', 'Pantry', 'kg', 95, 125, 5],
  ].map((r, i) =>
    Object.fromEntries([
      ['id', String(i + 1)],
      ['Status', 'Active'],
      ...schemas.Products.map((k, j) => [k, String(r[j])]),
    ]),
  ),
  Categories: ['Beverages', 'Pantry', 'Household'].map((Name, i) => ({
    id: `c${i}`,
    Name,
    Description: ['Coffee, water and drinks', 'Everyday grocery staples', 'Cleaning and household essentials'][i],
  })),
  Customers: ['Hana Bekele', 'Samuel Tesfaye', 'Mekdes Alemu'].map((Name, i) => ({
    id: `u${i}`,
    Name,
    Phone: `+251 911 402 18${i}`,
    'Loyalty %': String(i * 2),
    Feedback: '',
    'Follow-up': '',
    'Follow-up Status': '',
  })),
  Suppliers: [{ id: 's1', Name: 'Addis Wholesale Trading', Phone: '+251 911 610 200', Email: 'sales@addis.example', Address: 'Merkato, Addis Ababa' }],
  Purchases: [{ id: 'p1', Supplier: 'Addis Wholesale Trading', Product: '2', Quantity: '24', Received: '0', Status: 'Pending' }],
  Employees: (['Administrator', 'Manager', 'Cashier', 'Inventory Staff'] as string[]).map((Role, i) => ({
    id: `e${i}`,
    Name: ['Abel Tesfaye', 'Mekdes Alemu', 'Hana Bekele', 'Samuel Tesfaye'][i],
    Username: ['admin', 'manager', 'cashier', 'inventory'][i],
    Password: 'Demo123!',
    Role,
    Status: 'Active',
  })),
}

export const initialLogs: Row[] = [
  { id: '1', Action: 'Stock adjusted', Details: 'Sunflower Oil 1L · Opening balance verified', Date: day(), Type: 'Stock' },
  { id: '2', Action: 'Purchase order created', Details: 'Addis Wholesale Trading · 24 units', Date: day(), Type: 'Purchase' },
]
