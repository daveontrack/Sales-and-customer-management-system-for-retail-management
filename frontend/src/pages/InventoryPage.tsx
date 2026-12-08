import React from 'react'
import type { AppApi } from '../types'

export function InventoryPage({ app }: { app: AppApi }) {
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
                {page === 'Inventory' && <><div className={`${panel} mb-5 overflow-hidden`}>{stockRows(db.Products.filter(r => r.Status === 'Active' && match(r) && (filter === 'All' || (Number(r.Stock) <= 5 ? 'Low stock' : 'In stock') === filter)))}</div><div className={`${panel} overflow-hidden`}><h2 className="p-5 font-bold">Movement history</h2>{table(['Movement', 'Details', 'Actor', 'Date', 'Time'], logs.filter(r => r.Type === 'Stock').map(r => [r.Action, r.Details, r.Actor || '—', r.Date, r.Time || '—']))}</div></>}
    </>
  )
}
export default InventoryPage
