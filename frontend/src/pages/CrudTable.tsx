import React from 'react'
import type { AppApi } from '../types'

export function CrudTable({ app }: { app: AppApi }) {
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
                {schemas[page] && <div className={`${panel} overflow-hidden`}>{table([...schemas[page].filter(k => k !== 'Password'), ...(['Products', 'Employees', 'Purchases'].includes(page) ? ['Status'] : []), 'Actions'], db[page].filter(r => match(r) && (filter === 'All' || [r.Status, r.Category, r.Role].includes(filter))).map(r => [...schemas[page].filter(k => k !== 'Password').map(k => k === 'Product' ? db.Products.find(p => p.id === r[k])?.Name || '—' : ['Cost', 'Price'].includes(k) ? money(Number(r[k])) : r[k] || '—'), ...(['Products', 'Employees', 'Purchases'].includes(page) ? [<span className={badge}>{r.Status}</span>] : []), <div className="flex gap-2">{!(role === 'Cashier' && ['Products', 'Categories'].includes(page)) && r.Status !== 'Received' && <button className={control} onClick={() => openEdit(page, r)}>Edit</button>}{['Products', 'Employees'].includes(page) && !(role === 'Cashier' && page === 'Products') && r.id !== user && <button className={control} onClick={() => ask(`${r.Status === 'Active' ? 'Deactivate' : 'Activate'} ${r.Name}?`, () => { put(page, { ...r, Status: r.Status === 'Active' ? 'Inactive' : 'Active' }); record('Status updated', r.Name); close() })}>{r.Status === 'Active' ? 'Deactivate' : 'Activate'}</button>}{page === 'Customers' && <button className={control} onClick={() => { setHistory(r); show() }}>History</button>}{page === 'Purchases' && (r.Status === 'Pending' || r.Status === 'Partially Received') && <button className={primary} onClick={() => { const remaining = Number(r.Quantity) - Number(r.Received || 0); const entered = window.prompt(`Received quantity (remaining ${remaining}):`, String(remaining)); if (entered === null) return; const q = Number(entered); if (!Number.isSafeInteger(q) || q <= 0 || q > remaining) { setError('Enter a whole received quantity from 1 to the remaining quantity.'); return } ask(`Receive ${q} units for ${db.Products.find(p => p.id === r.Product)?.Name || 'this product'}?`, () => { const p = db.Products.find(p => p.id === r.Product); if (!p || p.Status !== 'Active') { setError('Activate the product before receiving stock.'); return } const received = Number(r.Received || 0) + q; const status = received >= Number(r.Quantity) ? 'Received' : 'Partially Received'; put('Products', { ...p, Stock: String(Number(p.Stock) + q) }); put('Purchases', { ...r, Received: String(received), Status: status }); record('Purchase received', `${p.Name} · +${q} units (${received}/${r.Quantity})`, 'Stock'); close() }) }}>Receive</button>}</div>]))}</div>}
    </>
  )
}
export default CrudTable
