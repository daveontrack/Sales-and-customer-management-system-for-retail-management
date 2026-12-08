export type Row = Record<string, string>
export type SaleLineItem = { productId: string; quantity: number; unitPrice: number; lineTotal: number }
export type SalePayment = { method: string; amount: number; reference?: string }
export type Sale = { id: string; saleNumber?: string; customer: string; method: string; total: number; date: string; items?: string[]; status?: 'Draft' | 'Completed' | 'Cancelled' | 'Partially Received'; reference?: string; lineItems?: SaleLineItem[]; cart?: Record<string, number>; discount?: number; customerId?: string; amountPaid?: number; payments?: SalePayment[] }

import type { RefObject } from 'react'

export interface AppApi {
  db: Record<string, Row[]>
  setDb: (v: any) => void
  sales: Sale[]
  setSales: (v: any) => void
  user: string
  setUser: (v: string) => void
  page: string
  setPage: (v: string) => void
  search: string
  setSearch: (v: string) => void
  filter: string
  setFilter: (v: string) => void
  mobile: boolean
  setMobile: (v: boolean) => void
  range: number
  setRange: (v: number) => void
  from: string
  setFrom: (v: string) => void
  to: string
  setTo: (v: string) => void
  notice: string
  setNotice: (v: string) => void
  error: string
  setError: (v: string) => void
  logs: Row[]
  setLogs: (v: any) => void
  cart: Record<string, number>
  setCart: (v: any) => void
  customer: string
  setCustomer: (v: string) => void
  discount: number
  setDiscount: (v: number) => void
  method: string
  setMethod: (v: string) => void
  paymentEntries: { method: string; amount: string; reference: string }[]
  setPaymentEntries: (v: { method: string; amount: string; reference: string }[]) => void
  reference: string
  setReference: (v: string) => void
  editingDraftId: string
  setEditingDraftId: (v: string) => void
  paymentAmount: string
  setPaymentAmount: (v: string) => void
  saveDraft: () => void
  reopenDraft: (sale: Sale) => void
  receipt: Sale | null
  setReceipt: (v: Sale | null) => void
  edit: { table: string; row: Row } | null
  setEdit: (v: any) => void
  confirm: { text: string; run: () => void } | null
  setConfirm: (v: any) => void
  profile: Row | null
  setProfile: (v: Row | null) => void
  history: Row | null
  setHistory: (v: Row | null) => void
  alerts: boolean
  setAlerts: (v: boolean) => void
  dialog: RefObject<HTMLDialogElement | null>
  account: Row | undefined
  role: string
  allowed: (p: string) => boolean
  navigate: (p: string) => void
  show: () => void
  close: () => void
  record: (Action: string, Details: string, Type?: string, Entity?: string) => void
  put: (table: string, row: Row) => void
  low: Row[]
  viewSales: Sale[]
  revenue: number
  selected: Row | undefined
  items: Row[]
  subtotal: number
  total: number
  checkout: () => void
  save: () => void
  openEdit: (table: string, row?: Row) => void
  ask: (text: string, run: () => void) => void
  match: (r: Row) => boolean
  salesTable: (rows: Sale[]) => any
  table: (headers: string[], rows: any[][]) => any
  chart: () => any
  payments: () => any
  stockRows: (rows: Row[]) => any
  input: (key: string, value: string, change: (v: string) => void, options?: [string, string][]) => any
  options: (k: string) => [string, string][] | undefined
  panel: string
  control: string
  primary: string
  badge: string
  numeric: string[]
  schemas: Record<string, string[]>
  methods: string[]
  roles: string[]
  groups: Record<string, string[]>
  money: (n: number) => string
  day: (offset?: number) => string
  descriptions: Record<string, string>
}
