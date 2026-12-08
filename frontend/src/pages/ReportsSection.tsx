import React from 'react'
import type { AppApi } from '../types'

export function ReportsSection({ app }: { app: AppApi }) {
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
                {(page === 'Dashboard' || page === 'Reports') && <>{page === 'Reports' && <div className="mb-4 flex flex-wrap gap-3">{[['From', from, setFrom], ['To', to, setTo]].map(([label, value, set]) => <label key={String(label)} className="grid gap-1 text-sm">{String(label)}<input type="date" className={control} value={String(value)} onChange={e => (set as (v: string) => void)(e.target.value)} /></label>)}</div>}<div className="mb-5 grid gap-4 xl:grid-cols-[2.1fr_1fr]">{chart()}{payments()}</div><div className={`${panel} mb-5 overflow-hidden`}><div className="flex flex-wrap items-center justify-between gap-2 px-5 py-3"><div><h2 className="font-bold">{page === 'Reports' ? 'Sales report' : 'Recent transactions'}</h2><p className="mt-1 text-sm text-[#526358]">{page === 'Reports' ? `${viewSales.length} sales · ${money(revenue)}` : 'Latest completed sales at this branch'}</p></div>{page === 'Dashboard' && allowed('Reports') && <button className={control} onClick={() => navigate('Reports')}>View reports →</button>}</div>{salesTable(page === 'Dashboard' ? viewSales.slice(0, 5) : viewSales)}</div><div className={`${panel} mb-5 overflow-hidden`}><h2 className="p-5 font-bold">{page === 'Reports' ? 'Current stock levels' : 'Stock alerts'}</h2>{stockRows(page === 'Reports' ? db.Products.filter(p => p.Status === 'Active') : low)}</div>{page === 'Dashboard' && <div className={`${panel} overflow-hidden`}><h2 className="p-5 font-bold">Recent activity</h2>{table(['Activity', 'Details', 'Date'], logs.slice(0, 5).map(r => [r.Action, r.Details, r.Date]))}</div>}</>}
    </>
  )
}
export default ReportsSection
