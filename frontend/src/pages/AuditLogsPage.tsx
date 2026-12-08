import React from 'react'
import type { AppApi } from '../types'

export function AuditLogsPage({ app }: { app: AppApi }) {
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
                {page === 'Audit Logs' && <div className={`${panel} overflow-hidden`}>{table(['Actor', 'Entity', 'Action', 'Details', 'Date', 'Time'], logs.filter(r => match(r) && (filter === 'All' || r.Type === filter)).map(r => [r.Actor || '—', r.Entity || '—', r.Action, r.Details, r.Date, r.Time || '—']))}</div>}
    </>
  )
}
export default AuditLogsPage
