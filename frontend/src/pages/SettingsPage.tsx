import React from 'react'
import type { AppApi } from '../types'

export function SettingsPage({ app }: { app: AppApi }) {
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
                {page === 'Settings' && <section className={`${panel} max-w-xl p-5`}><h2 className="font-bold">{account!.Name}</h2><p className="my-2 text-sm text-[#526358]">{role} · @{account!.Username}</p><button className={primary} onClick={() => { setProfile({ Name: account!.Name, 'Current password': '', Password: '', 'Confirm password': '' }); show() }}>Edit profile or password</button></section>}
    </>
  )
}
export default SettingsPage
