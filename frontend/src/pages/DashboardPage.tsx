import React from 'react'
import type { AppApi } from '../types'
import Icon from '../components/Icon'
import { ReportsSection } from './ReportsSection'

export function DashboardPage({ app }: { app: AppApi }) {
  const {
    db, low, money, panel, revenue, viewSales,
  } = app

  return (
    <>
      <section className="relative mb-5 overflow-hidden rounded-xl bg-[#173d2a] px-5 py-5 text-white sm:px-6">
        <svg aria-hidden="true" className="pointer-events-none absolute right-0 top-0 hidden h-full w-[46%] text-[#77a282] sm:block" viewBox="0 0 460 132" preserveAspectRatio="xMaxYMid slice" fill="none">{Array.from({ length: 10 }, (_, i) => <path key={i} d={`M${75 + i * 15} 150 Q${180 + i * 9} 18 ${280 + i * 15} 77 T${530 + i * 8} ${-32 + i * 13}`} stroke="currentColor" strokeOpacity=".37" />)}<circle cx="357" cy="27" r="4" fill="#b3cfa4" /><circle cx="271" cy="85" r="3" fill="#b3cfa4" /></svg>
        <div className="relative"><div className="flex items-center gap-2 text-xs font-semibold tracking-[.14em] text-[#d0e5d1]"><i className="size-2 rounded-full bg-[#a8d499]" /> BRANCH OPERATIONS</div><h2 className="mt-2 text-xl font-semibold">Your store at a glance</h2><p className="mt-1 text-sm text-[#dfebe0]">{new Date().toLocaleDateString('en-ET', { weekday: 'long', month: 'long', day: 'numeric', year: 'numeric' })} · Addis Ababa, Ethiopia</p></div>
      </section>
      <div className="mb-5 grid grid-cols-1 gap-3 min-[460px]:grid-cols-2 xl:grid-cols-4">{[
        ['Total revenue', money(revenue), 'wallet', 'Revenue for selected period'],
        ['Transactions', String(viewSales.length), 'POS / Sales', 'Completed sales'],
        ['Active products', String(db.Products.filter((p: any) => p.Status === 'Active').length), 'Products', `${db.Categories.length} product categories`],
        ['Low stock items', String(low.length), 'alert', 'At or below 5 units'],
      ].map(([label, value, icon, caption]) => (
        <article key={label} className={`${panel} p-4`}>
          <div className="flex items-center justify-between gap-1">
            <span className="text-sm font-medium text-[#526358]">{label}</span>
            <span className={`grid size-9 place-items-center rounded-lg ${icon === 'alert' ? 'bg-[#fff3de] text-[#865218]' : 'bg-[#eaf4ea] text-[#2e713c]'}`}>
              <Icon name={icon} size={18} />
            </span>
          </div>
          <div className="mt-2 text-xl font-bold tracking-tight sm:text-2xl">{value}</div>
          <p className="mt-2 text-sm text-[#526358]">{caption}</p>
        </article>
      ))}</div>
      <ReportsSection app={app} />
    </>
  )
}
export default DashboardPage
