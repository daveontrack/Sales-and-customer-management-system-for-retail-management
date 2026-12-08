import React from 'react'
import type { AppApi } from '../types'

export function SearchBarRow({ app }: { app: AppApi }) {
  const {
    db, setDb, sales, setSales, user, setUser, page, setPage, search, setSearch, filter, setFilter,
    mobile, setMobile, range, setRange, from, setFrom, to, setTo, notice, setNotice, error, setError,
    logs, setLogs, cart, setCart, customer, setCustomer, discount, setDiscount, method, setMethod,
    receipt, setReceipt, edit, setEdit, confirm, setConfirm, profile, setProfile, history, setHistory,
    alerts, setAlerts, dialog, account, role, allowed, navigate, show, close, record, put, low,
    viewSales, revenue, selected, items, subtotal, total, checkout, save, openEdit, ask, match,
    salesTable, table, chart, payments, stockRows, input, options, panel, control, primary, badge,
    numeric, schemas, methods, roles, groups, money, day
  } = app

  return (
    <>
                {(['Inventory', 'Audit Logs', 'POS / Sales', 'Purchases'].includes(page) || schemas[page]) && <div className="mb-4 flex flex-wrap gap-2"><input aria-label="Search records" className={`${control} w-full sm:w-72`} placeholder={page === 'POS / Sales' ? 'Search products or SKU…' : 'Search records…'} value={search} onChange={e => setSearch(e.target.value)} />{['Products', 'POS / Sales', 'Inventory', 'Purchases', 'Employees', 'Audit Logs'].includes(page) && <select aria-label="Filter records" className={control} value={filter} onChange={e => setFilter(e.target.value)}><option value="All">All {['Products', 'POS / Sales'].includes(page) ? 'categories' : 'records'}</option>{(page === 'Inventory' ? ['Low stock', 'In stock'] : page === 'Purchases' ? ['Pending', 'Partially Received', 'Received'] : page === 'Employees' ? roles : page === 'Audit Logs' ? ['Stock', 'Purchase', 'General'] : db.Categories.map(c => c.Name)).map(v => <option key={v}>{v}</option>)}</select>}</div>}
    </>
  )
}
export default SearchBarRow
