import { useEffect, useRef, useState } from 'react'
import { useLocation, useNavigate } from 'react-router-dom'
import { initialLogs } from './data/seedData'
import { access, badge, control, groups, methods, numeric, pageToPath, panel, pathToPage, primary, roles, schemas } from './constants'
import { day, money } from './utils'
import type { AppApi, Row, Sale } from './types'
import Icon from './components/Icon'
import { authService } from './services/authService'
import { employeeService } from './services/employeeService'
import { roleService } from './services/roleService'
import { categoryService } from './services/categoryService'
import { productService } from './services/productService'
import { customerService } from './services/customerService'
import { supplierService } from './services/supplierService'
import { saleService } from './services/saleService'
import { purchaseService } from './services/purchaseService'
import { inventoryService } from './services/inventoryService'
import { reportService } from './services/reportService'
import { auditLogService } from './services/auditLogService'
import * as M from './lib/mappers'
import Brand from './components/Brand'
import Sidebar from './components/layout/Sidebar'
import Header from './components/layout/Header'
import { LoginPage } from './pages/LoginPage'
import { DashboardPage } from './pages/DashboardPage'
import { ReportsSection } from './pages/ReportsSection'
import { SearchBarRow } from './pages/SearchBarRow'
import { CrudTable } from './pages/CrudTable'
import { AuditLogsPage } from './pages/AuditLogsPage'
import { InventoryPage } from './pages/InventoryPage'
import { PosPage } from './pages/PosPage'
import { SettingsPage } from './pages/SettingsPage'


function App() {
    const emptyDb = { Products: [], Categories: [], Customers: [], Suppliers: [], Purchases: [], Employees: [] }
    const [db, setDb] = useState<Record<string, Row[]>>(emptyDb), [sales, setSales] = useState<Sale[]>([]), [user, setUser] = useState(''), [loadingData, setLoadingData] = useState(false), [page, setPage] = useState(() => pathToPage[window.location.pathname] || 'Dashboard'), [search, setSearch] = useState(''), [filter, setFilter] = useState('All'), [mobile, setMobile] = useState(false)
    const [range, setRange] = useState(7), [from, setFrom] = useState(day(-6)), [to, setTo] = useState(day()), [notice, setNotice] = useState(''), [error, setError] = useState('')
    const [logs, setLogs] = useState<Row[]>(initialLogs)
    const [cart, setCart] = useState<Record<string, number>>({}), [customer, setCustomer] = useState(''), [discount, setDiscount] = useState(0), [method, setMethod] = useState('Cash'), [reference, setReference] = useState(''), [receipt, setReceipt] = useState<Sale | null>(null), [editingDraftId, setEditingDraftId] = useState(''), [paymentAmount, setPaymentAmount] = useState(''), [paymentEntries, setPaymentEntries] = useState<{ method: string; amount: string; reference: string }[]>([])
    const [edit, setEdit] = useState<{ table: string, row: Row } | null>(null), [confirm, setConfirm] = useState<{ text: string, run: () => void } | null>(null), [profile, setProfile] = useState<Row | null>(null), [history, setHistory] = useState<Row | null>(null), [alerts, setAlerts] = useState(false)
    const dialog = useRef<HTMLDialogElement>(null)
    const location = useLocation()
    const routerNavigate = useNavigate()
    const account = db.Employees.find(r => r.id === user && r.Status === 'Active'), role = account?.Role || ''
    const allowed = (p: string) => role === 'Administrator' || (access[role] || []).includes(p)
    const navigate = (p: string) => { if (!allowed(p)) return; setPage(p); setSearch(''); setFilter('All'); setMobile(false); setError(''); const url = pageToPath[p]; if (url && location.pathname !== url) routerNavigate(url) }
    const show = () => { setError(''); dialog.current?.showModal() }
    const close = () => { dialog.current?.close(); setEdit(null); setConfirm(null); setReceipt(null); setProfile(null); setHistory(null); setAlerts(false); setError('') }
    useEffect(() => {
        const path = location.pathname
        if (!account) {
            if (path !== '/login') routerNavigate('/login', { replace: true })
            return
        }
        if (path === '/' || path === '/login') {
            routerNavigate('/dashboard', { replace: true })
            return
        }
        const pg = pathToPage[path]
        if (!pg) { routerNavigate('/dashboard', { replace: true }); return }
        if (!allowed(pg)) { routerNavigate('/dashboard', { replace: true }); return }
        if (pg !== page) setPage(pg)
    }, [location.pathname, account, role, page, routerNavigate])
    const loadAll = async () => {
        setLoadingData(true)
        try {
            const [empsRes, catsRes, prodsRes, custsRes, supsRes, salesRes, purchRes, auditRes] = await Promise.all([
                employeeService.list({ pageSize: 200 }).catch(async () => {
                    try { const me = await authService.me(); return { items: [me] } } catch { return { items: [] } }
                }),
                categoryService.list().catch(() => ({ items: [] })),
                productService.list({ pageSize: 200 }).catch(() => ({ items: [] })),
                customerService.list({ pageSize: 200 }).catch(() => ({ items: [] })),
                supplierService.list().catch(() => ({ items: [] })),
                saleService.list({ pageSize: 200 }).catch(() => ({ items: [] })),
                purchaseService.list({ pageSize: 200 }).catch(() => ({ items: [] })),
                auditLogService.list({ pageSize: 100 }).catch(() => ({ items: [] })),
            ])
            const itemsOf = (r: any) => (r && Array.isArray(r.items)) ? r.items : (Array.isArray(r) ? r : [])
            setDb({
                Products: itemsOf(prodsRes).map(M.toProductRow),
                Categories: itemsOf(catsRes).map(M.toCategoryRow),
                Customers: itemsOf(custsRes).map(M.toCustomerRow),
                Suppliers: itemsOf(supsRes).map(M.toSupplierRow),
                Purchases: itemsOf(purchRes).flatMap((p: any) => (p.items || []).map((it: any) => ({ id: it.purchaseOrderItemId ?? it.id, Order: p.orderNumber ?? p.id, PurchaseOrderId: p.purchaseOrderId, ProductId: it.productId, PurchaseOrderItemId: it.purchaseOrderItemId, Supplier: p.supplierName ?? '', Product: it.productId ?? '', Quantity: String(it.quantityOrdered ?? ''), 'Unit Price': String(it.unitCost ?? 0), Subtotal: String(it.lineTotal ?? 0), Received: String(it.quantityReceived ?? 0), Status: p.orderStatus ?? 'Draft', Date: (p.orderDate ?? p.createdAt ?? '').toString().slice(0,10) }))),
                Employees: itemsOf(empsRes).map(M.toEmployeeRow),
            })
            setSales(itemsOf(salesRes).map(M.toSale))
            setLogs(itemsOf(auditRes).map((a: any) => ({
                id: a.auditLogId,
                Action: a.action,
                Entity: a.entityName,
                Details: a.newValues || a.oldValues || (a.entityId ? String(a.entityId) : ''),
                Date: (a.createdAt || '').toString().slice(0, 10),
                Time: new Date(a.createdAt).toLocaleTimeString('en-ET', { hour: '2-digit', minute: '2-digit' }),
                Type: /product|stock/i.test(a.entityName || a.action || '') ? 'Stock' : /purchase/i.test(a.entityName || a.action || '') ? 'Purchase' : 'General',
                Actor: a.actorName || '—',
            })))
        } catch (e: any) {
            setError(e?.data?.message || e?.message || 'Failed to load data from server.')
        } finally {
            setLoadingData(false)
        }
    }
    useEffect(() => { if (user) loadAll() }, [user])
    const record = (Action: string, Details: string, Type = 'General', Entity = '') => { setLogs(x => [{ id: crypto.randomUUID(), Action, Details, Date: day(), Time: new Date().toLocaleTimeString('en-ET', { hour: '2-digit', minute: '2-digit' }), Type, Entity, Actor: account?.Name || user }, ...x]); setNotice(Action) }
    const put = (table: string, row: Row) => setDb(d => ({ ...d, [table]: d[table].some(r => r.id === row.id) ? d[table].map(r => r.id === row.id ? row : r) : [...d[table], row] }))
    const low = db.Products.filter(p => p.Status === 'Active' && Number(p.Stock) <= 5)
    const viewSales = sales.filter(s => (s.status || 'Completed') === 'Completed' && (page === 'Reports' ? s.date >= from && s.date <= to : s.date >= day(1 - range)))
    const revenue = viewSales.reduce((n, s) => n + s.total, 0)
    const selected = db.Customers.find(c => c.id === customer)
    const items = db.Products.filter(p => cart[p.id] > 0)
    const subtotal = items.reduce((n, p) => n + Number(p.Price) * cart[p.id], 0)
    const total = subtotal * (1 - Math.min(100, discount + Number(selected?.['Loyalty %'] || 0)) / 100)
    async function checkout() {
        if (!items.length || items.some(p => p.Status !== 'Active' || cart[p.id] > Number(p.Stock))) { setNotice('Check item availability before checkout.'); return }
        const paymentList = paymentEntries.map(p => ({ method: p.method, amount: Number(p.amount), reference: p.reference?.trim() || undefined })).filter(p => Number.isFinite(p.amount) && p.amount > 0)
        const paid = paymentList.reduce((n, p) => n + p.amount, 0)
        if (!paymentList.length) { setError('Add at least one payment before completing the sale.'); return }
        if (paid < total) { setError('Total payment must cover the sale total before completing.'); return }
        const lineItems = items.map(p => ({ productId: p.id, quantity: cart[p.id], unitPrice: Number(p.Price), lineTotal: cart[p.id] * Number(p.Price) }))
        try {
            const created: any = await saleService.create({ customerId: customer || undefined, items: lineItems })
            const saleId = created.saleId ?? created.id
            if (paymentList.length) {
                await saleService.payments(saleId, { payments: paymentList.map(p => ({ paymentMethod: p.method, amount: p.amount, referenceNumber: p.reference })) })
            }
            const completed: any = await saleService.complete(saleId)
            const sale = M.toSale(completed)
            setSales(s => [sale, ...s])
            setCart({}); setCustomer(''); setDiscount(0); setReference(''); setPaymentAmount(''); setPaymentEntries([]); setEditingDraftId('')
            await loadAll()
            record('Sale completed', `${sale.saleNumber || sale.id} · ${money(total)}`, 'Stock')
            setConfirm(null); setReceipt(sale)
        } catch (e: any) {
            setError(e?.data?.message || e?.message || 'Checkout failed.')
        }
    }
    async function saveDraft() {
        if (!items.length) { setNotice('Add products before saving a draft.'); return }
        const lineItems = items.map(p => ({ productId: p.id, quantity: cart[p.id], unitPrice: Number(p.Price), lineTotal: cart[p.id] * Number(p.Price) }))
        try {
            if (editingDraftId) {
                // editing existing draft: recreate items not supported; just update customer
                await saleService.update(editingDraftId, { customerId: customer || undefined })
            } else {
                const created: any = await saleService.create({ customerId: customer || undefined, items: lineItems })
                setEditingDraftId(created.saleId ?? created.id)
            }
            await loadAll()
            record('Sale draft saved', `${money(total)}`, 'General')
        } catch (e: any) { setError(e?.data?.message || e?.message || 'Save draft failed.') }
    }
    function reopenDraft(sale: Sale) {
        if (sale.status !== 'Draft') return
        const nextCart = sale.cart || Object.fromEntries((sale.lineItems || []).map(li => [li.productId, li.quantity]))
        setCart(nextCart)
        setCustomer(sale.customerId || db.Customers.find(c => c.Name === sale.customer)?.id || '')
        setDiscount(sale.discount || 0)
        setMethod(sale.method || 'Cash')
        setReference(sale.reference || '')
        setPaymentAmount(sale.amountPaid ? String(sale.amountPaid) : '')
        setPaymentEntries((sale.payments || []).map(p => ({ method: p.method, amount: String(p.amount), reference: p.reference || '' })))
        setEditingDraftId(sale.id)
        setNotice(`Draft ${sale.id} reopened.`)
    }
    async function save() {
        if (!edit) return
        const { table, row } = edit
        if (table === 'Inventory') {
            const p = db.Products.find(p => p.id === row.Product), q = Number(row.Quantity), next = row.Mode === 'Reconcile' ? q : Number(p?.Stock) + q
            if (!p || p.Status !== 'Active' || !row.Quantity?.trim() || !Number.isSafeInteger(q) || next < 0) { setError('Enter a whole quantity that leaves stock at zero or above.'); return }
            if (!row.Reason?.trim()) { setError('A reason is required for stock adjustments.'); return }
            try {
                await inventoryService.adjust({ productId: row.Product, mode: row.Mode, quantity: q, reason: row.Reason.trim() })
                await loadAll()
                record(row.Mode === 'Reconcile' ? 'Stock reconciled' : 'Stock adjusted', `${p.Name}: ${p.Stock} → ${next} · ${row.Reason.trim()}`, 'Stock'); close()
            } catch (e: any) { setError(e?.data?.message || e?.message || 'Stock adjustment failed.') }
            return
        }
        const fields = schemas[table].filter(k => !['Feedback', 'Follow-up', 'Follow-up Status', 'Description'].includes(k))
        if (fields.some(k => !row[k]?.trim()) || fields.some(k => numeric.includes(k) && (!Number.isFinite(Number(row[k])) || Number(row[k]) < 0)) || ['Stock', 'Quantity'].some(k => fields.includes(k) && !Number.isSafeInteger(Number(row[k]))) || Number(row.Quantity) === 0 || Number(row['Loyalty %']) > 100) { setError('Complete required fields with valid values. Use whole stock quantities and loyalty discounts of 0–100%.'); return }
        const existing = db[table]?.some(r => r.id === row.id)
        try {
            if (table === 'Categories') {
                if (existing) await categoryService.update(row.id, M.categoryToReq(row)); else await categoryService.create(M.categoryToReq(row))
            } else if (table === 'Suppliers') {
                if (existing) await supplierService.update(row.id, M.supplierToReq(row)); else await supplierService.create(M.supplierToReq(row))
            } else if (table === 'Customers') {
                if (existing) await customerService.update(row.id, M.customerToReq(row)); else await customerService.create(M.customerToReq(row))
            } else if (table === 'Products') {
                const cat = db.Categories.find(c => c.Name === row.Category)
                const req = M.productToReq(row)
                if (cat) (req as any).categoryId = cat.id
                else if (!(req as any).categoryId) delete (req as any).categoryId
                if (existing) await productService.update(row.id, req); else await productService.create(req)
            } else if (table === 'Employees') {
                const roleObj = (await roleService.list() as any[]).find((r: any) => r.roleName === row.Role)
                const req = M.employeeToReq(row, roleObj?.roleId)
                if (existing) await employeeService.update(row.id, req); else await employeeService.create({ ...req, password: row.Password || 'Demo123!' })
            } else {
                put(table, row)
            }
            await loadAll()
            record(`${table === 'Purchases' ? 'Purchase order' : table === 'Categories' ? 'Category' : table.slice(0, -1)} saved`, row.Name || row.Supplier || '', 'General', table)
            close()
        } catch (e: any) {
            setError(e?.data?.message || e?.message || 'Save failed.')
        }
    }
    const openEdit = (table: string, row?: Row) => { setEdit({ table, row: row || { id: crypto.randomUUID(), Status: table === 'Purchases' ? 'Pending' : 'Active', ...(table === 'Purchases' ? { Received: '0' } : {}), ...(table === 'Products' ? { Unit: 'piece' } : {}), ...(table === 'Inventory' ? { Mode: 'Adjust' } : {}) } }); show() }
    const ask = (text: string, run: () => void) => { setConfirm({ text, run }); show() }
    const match = (r: Row) => Object.entries(r).some(([k, v]) => k !== 'Password' && v.toLowerCase().includes(search.toLowerCase()))
    const salesTable = (rows: Sale[]) => table(['Transaction', 'Customer', 'Payment', 'Amount', 'Status', 'Actions'], rows.map(s => [<b>{s.saleNumber || s.id}</b>, s.customer, s.method, <b>{money(s.total)}</b>, <span className={s.status === 'Cancelled' ? 'rounded-full bg-red-100 px-2 py-1 text-xs font-semibold text-red-900' : badge}>{s.status || 'Completed'}</span>, <div className="flex gap-2"><button className={control} onClick={() => { setReceipt(s); show() }}>Details</button>{role !== 'Cashier' && (s.status || 'Completed') === 'Completed' && <button className={control} onClick={() => { const reason = window.prompt('Reason for cancellation:'); if (reason === null) return; if (!reason.trim()) { setError('Cancellation reason is required.'); return } ask(`Cancel ${s.saleNumber || s.id}?`, () => { saleService.cancel(s.id, reason.trim()).then(async () => { await loadAll(); record('Sale cancelled', `${s.saleNumber || s.id} · ${reason.trim()}`, 'Stock'); close() }).catch((e: any) => setError(e?.data?.message || e?.message || 'Cancel failed.')) }) }}>Cancel</button>}</div>]))
    function table(headers: string[], rows: React.ReactNode[][]) { return <div className="overflow-x-auto"><table className="w-full whitespace-nowrap text-left text-sm"><thead className="bg-[#f5f8f5] text-[#516359]"><tr>{headers.map(h => <th key={h} className="px-5 py-3 font-medium">{h}</th>)}</tr></thead><tbody>{rows.map((r, i) => <tr key={i} className="border-t border-[#edf0ed]">{r.map((c, j) => <td key={j} className="px-5 py-3">{c}</td>)}</tr>)}{!rows.length && <tr><td colSpan={headers.length} className="p-5 text-[#516359]">No matching records.</td></tr>}</tbody></table></div> }
    function chart() {
        const days = page === 'Reports' ? Array.from({ length: Math.min(31, Math.max(0, Math.round((Date.parse(to) - Date.parse(from)) / 86400000) + 1)) }, (_, i) => { const d = new Date(Date.parse(to) - i * 86400000); return d.toISOString().slice(0, 10) }).reverse() : Array.from({ length: range }, (_, i) => day(i - range + 1))
        const values = days.map(d => viewSales.filter(s => s.date === d).reduce((n, s) => n + s.total, 0)), max = Math.max(4000, Math.ceil(Math.max(...values) / 4000) * 4000)
        const pts = values.map((v, i) => [55 + i * 600 / Math.max(1, days.length - 1), 152 - v / max * 125])
        const line = pts.map(p => p.join(',')).join(' ')
        return <div className={`${panel} min-w-0 p-5`}><div className="flex flex-wrap items-start justify-between gap-2"><div><h2 className="font-bold">Sales performance</h2><p className="mt-1 text-sm text-[#526358]">Revenue trends over time</p></div><span className="flex items-center gap-2 text-sm text-[#526358]"><i className="size-2 rounded-full bg-[#2e7d32]" /> Revenue</span></div><svg className="mt-4 w-full" viewBox="0 0 680 186" role="img" aria-label={`Daily sales revenue, ${money(revenue)} total`}><defs><linearGradient id="area" x2="0" y2="1"><stop stopColor="#d8ead8" /><stop offset="1" stopColor="#f6faf6" /></linearGradient></defs>{[0, 1, 2, 3, 4].map(i => <g key={i}><text x="0" y={31 + i * 31.25} fontSize="13" fill="#526358">{i === 4 ? '0' : `${max * (4 - i) / 4000}k`}</text><path d={`M45 ${27 + i * 31.25}H660`} stroke="#e6ede6" strokeDasharray="4 4" /></g>)}{pts.length > 0 && <><polygon points={`55,152 ${line} ${pts.at(-1)?.[0]},152`} fill="url(#area)" /><polyline points={line} fill="none" stroke="#2e7d32" strokeWidth="3" strokeLinejoin="round" />{pts.map(([x, y], i) => <circle key={i} cx={x} cy={y} r={days.length > 14 ? 2 : 4} fill="white" stroke="#2e7d32" strokeWidth="2"><title>{days[i]} · {money(values[i])}</title></circle>)}</>}{days.map((d, i) => i % Math.ceil(days.length / 7) === 0 && <text key={d} x={pts[i][0]} y="177" textAnchor="middle" fontSize="13" fill="#526358">{d.slice(5).replace('-', '/')}</text>)}</svg></div>
    }
    function payments() {
        const colors = ['#2e7d32', '#73a86b', '#b0cfa6', '#dfeadb']; let sum = 0
        const portions = methods.map((m, i) => { const value = viewSales.reduce((n, s) => n + (s.payments?.filter(p => p.method === m).reduce((a, p) => a + p.amount, 0) || (s.method === m ? s.total : 0)), 0), start = sum; sum += revenue ? value / revenue * 100 : 0; return { m, value, start, end: sum, color: colors[i] } })
        return <div className={`${panel} p-5`}><h2 className="font-bold">Payment breakdown</h2><p className="mt-1 text-sm text-[#526358]">Revenue by payment method</p><div className="mx-auto my-4 grid size-31 place-items-center rounded-full" style={{ background: revenue ? `conic-gradient(${portions.map(p => `${p.color} ${p.start}% ${p.end}%`).join(',')})` : '#e5eee5' }}><div className="grid size-24 content-center rounded-full bg-white text-center"><span className="text-lg font-bold">{viewSales.length}</span><span className="text-xs text-[#526358]">Transactions</span></div></div><div className="grid gap-2">{portions.map(p => <div key={p.m} className="flex justify-between gap-2 text-sm"><span className="flex items-center gap-2"><i className="size-2.5 rounded-full" style={{ background: p.color }} />{p.m}</span><b>{revenue ? Math.round(p.value / revenue * 100) : 0}%</b></div>)}</div></div>
    }
    const stockRows = (rows: Row[]) => table(['Product', 'SKU', 'Category', 'Unit', 'On hand', 'Status'], rows.map(p => [p.Name, p.SKU, p.Category, p.Unit || 'piece', p.Stock, <span className={Number(p.Stock) <= 5 ? 'rounded-full bg-amber-100 px-2 py-1 text-xs font-semibold text-amber-900' : badge}>{Number(p.Stock) <= 5 ? 'Low stock' : 'In stock'}</span>]))
    const input = (key: string, value: string, change: (v: string) => void, options?: [string, string][]) => <label key={key} className="grid gap-1.5 text-sm font-medium">{key}{options ? <select className={control} value={value} onChange={e => change(e.target.value)}><option value="">Select {key.toLowerCase()}</option>{options.map(([v, l]) => <option key={v} value={v}>{l}</option>)}</select> : <input className={control} type={numeric.includes(key) ? 'number' : key.toLowerCase().includes('password') ? 'password' : key === 'Email' ? 'email' : key === 'Follow-up' ? 'date' : 'text'} value={value} onChange={e => change(e.target.value)} />}</label>
    const options = (k: string): [string, string][] | undefined => k === 'Role' ? roles.map(r => [r, r]) : k === 'Mode' ? [['Adjust', 'Adjust by quantity (+/−)'], ['Reconcile', 'Set counted quantity']] : k === 'Product' ? db.Products.filter(p => p.Status === 'Active').map(p => [p.id, p.Name]) : k === 'Category' ? db.Categories.map(c => [c.Name, c.Name]) : k === 'Supplier' ? db.Suppliers.map(s => [s.Name, s.Name]) : k === 'Follow-up Status' ? [['Pending', 'Pending'], ['In Progress', 'In Progress'], ['Completed', 'Completed'], ['Cancelled', 'Cancelled']] : k === 'Unit' ? [['piece', 'piece'], ['kg', 'kg'], ['litre', 'litre'], ['box', 'box'], ['pack', 'pack']] : undefined
    if (!account && !user) return <LoginPage db={db} onLogin={(id) => { setUser(id); setPage('Dashboard'); setError('') }} />
    if (!account && loadingData) return <div className="grid min-h-screen place-items-center text-[#526359]">Loading workspace…</div>
    if (!account) return <div className="grid min-h-screen place-items-center"><div className="grid gap-3 text-center"><p className="text-[#526359]">{error || 'Unable to load workspace.'}</p><button className={primary} onClick={() => { localStorage.removeItem('scms_access_token'); setUser(''); setDb(emptyDb); setSales([]); setError('') }}>Sign out</button></div></div>
    const descriptions: Record<string, string> = { 'POS / Sales': 'Build a cart and complete a simulated sale.', Products: 'Manage your store catalog, pricing and availability.', Inventory: 'Monitor stock levels, reconcile counts and track movements.', Reports: 'Review sales, payment performance and current stock.', Purchases: 'Create purchase orders and receive supplier stock.', Customers: 'Manage customer relationships and loyalty discounts.', Settings: 'Manage your demo profile and password.' }
    const app: any = { db, setDb, sales, setSales, user, setUser, page, setPage, search, setSearch, filter, setFilter, mobile, setMobile, range, setRange, from, setFrom, to, setTo, notice, setNotice, error, setError, logs, setLogs, cart, setCart, customer, setCustomer, discount, setDiscount, method, setMethod, paymentEntries, setPaymentEntries, reference, setReference, editingDraftId, setEditingDraftId, paymentAmount, setPaymentAmount, receipt, setReceipt, edit, setEdit, confirm, setConfirm, profile, setProfile, history, setHistory, alerts, setAlerts, dialog, account, role, allowed, navigate, show, close, record, put, low, viewSales, revenue, selected, items, subtotal, total, checkout, saveDraft, reopenDraft, save, openEdit, ask, match, salesTable, table, chart, payments, stockRows, input, options, panel, control, primary, badge, numeric, schemas, methods, roles, groups, money, day, descriptions, loadAll }
    return <div className="min-h-screen bg-[#f7f9f6] text-[#172d22]">
<Sidebar mobile={mobile} setMobile={setMobile} page={page} role={role} account={account!} allowed={allowed} navigate={navigate} onLogout={() => { localStorage.removeItem('scms_access_token'); setUser(''); setDb(emptyDb); setSales([]); setSearch(''); setFilter('All'); setCart({}); setCustomer(''); setDiscount(0); setReference(''); setPaymentAmount(''); setPaymentEntries([]); setEditingDraftId(''); setError(''); setMobile(false) }} />
        <div className="lg:pl-61">
            <Header page={page} mobile={mobile} setMobile={setMobile} lowCount={low.length} onAlerts={() => { setAlerts(true) }} onShow={show} />
            <main className="mx-auto max-w-[1600px] p-4 sm:p-7 print:hidden">
                <div className="mb-5 flex flex-wrap items-end justify-between gap-3"><div><div className="mb-2 text-xs font-bold tracking-[.16em] text-[#386448]">{page === 'Dashboard' ? 'STORE OVERVIEW' : 'SCMS WORKSPACE'}</div><h1 className="text-[28px] font-bold leading-tight tracking-tight sm:text-[32px]">{page === 'Dashboard' ? `Welcome back, ${account.Name.split(' ')[0]}` : page}</h1><p className="mt-2 text-sm text-[#526358]">{page === 'Dashboard' ? 'Here’s what’s happening at your store today.' : descriptions[page] || `Manage ${page.toLowerCase()} for your store.`}</p></div>
                    {page === 'Dashboard' && <label className={`${control} flex items-center gap-2`}><Icon name="calendar" size={16} /><select aria-label="Dashboard date range" value={range} onChange={e => setRange(Number(e.target.value))}><option value={7}>Last 7 days</option><option value={14}>Last 14 days</option><option value={1}>Today</option></select></label>}
                    {schemas[page] && !(role === 'Cashier' && ['Products', 'Categories'].includes(page)) && <button className={primary} onClick={() => openEdit(page)}>+ {page === 'Purchases' ? 'New purchase order' : `Add ${page === 'Categories' ? 'category' : page.slice(0, -1).toLowerCase()}`}</button>}
                    {page === 'Inventory' && <button className={primary} onClick={() => openEdit('Inventory')}>Adjust stock</button>}
                </div>
                {notice && <div role="status" className="mb-4 flex items-center justify-between rounded-lg border border-[#cfe3cf] bg-[#eaf4ea] px-4 text-sm font-medium"><span>{notice}</span><button aria-label="Dismiss notification" className="size-11 text-lg" onClick={() => setNotice('')}>×</button></div>}
                {page === 'Dashboard' && <DashboardPage app={app} />}
                {(page === 'Dashboard' || page === 'Reports') && <ReportsSection app={app} />}
                {(['Inventory', 'Audit Logs', 'POS / Sales'].includes(page) || schemas[page]) && <SearchBarRow app={app} />}
                {schemas[page] && <CrudTable app={app} />}
                {page === 'Audit Logs' && <AuditLogsPage app={app} />}
                {page === 'Inventory' && <InventoryPage app={app} />}
                {page === 'POS / Sales' && <PosPage app={app} />}
                {page === 'Settings' && <SettingsPage app={app} />}
            </main>
        </div>
        <dialog ref={dialog} onCancel={e => { e.preventDefault(); close() }} className="m-auto max-h-[90dvh] w-[min(94vw,620px)] overflow-auto rounded-xl bg-white p-5 text-[#172d22] shadow-xl backdrop:bg-[#142b20]/55 print:static print:max-h-none print:w-full print:shadow-none" aria-labelledby="dialog-heading">
            <div className="mb-4 flex items-center justify-between gap-2"><h2 id="dialog-heading" className="text-xl font-bold">{edit ? edit.table === 'Inventory' ? 'Stock adjustment' : `Manage ${edit.table.toLowerCase()}` : confirm ? 'Confirm action' : receipt ? 'Sales receipt' : profile ? 'Profile settings' : history ? `${history.Name} · Purchase history` : 'Stock notifications'}</h2><button aria-label="Close dialog" className={`${control} print:hidden`} onClick={close}>×</button></div>
            {edit?.table === 'Inventory' && edit.row.Mode === 'Reconcile' && (() => { const p = db.Products.find(x => x.id === edit.row.Product); const recorded = Number(p?.Stock || 0); const physical = Number(edit.row.Quantity || 0); const discrepancy = physical - recorded; return <div className="mb-3 grid gap-1 rounded-lg border border-[#e2e9e2] bg-[#f5f8f5] p-3 text-sm"><p>Recorded stock: <b>{recorded}</b></p><p>Physical count: <b>{physical}</b></p><p className={discrepancy > 0 ? 'font-semibold text-green-700' : discrepancy < 0 ? 'font-semibold text-red-700' : ''}>Discrepancy: <b>{discrepancy > 0 ? '+' : ''}{discrepancy}</b></p></div> })()}
            {edit && <form className="grid gap-3" onSubmit={e => { e.preventDefault(); save() }}>{(edit.table === 'Inventory' ? ['Mode', 'Product', 'Quantity', 'Reason'] : schemas[edit.table]).map(k => input(k, edit.row[k] || '', v => setEdit({ ...edit, row: { ...edit.row, [k]: v } }), options(k)))}<button className={primary}>Save changes</button></form>}
            {confirm && <><p className="mb-4 text-sm">{confirm.text}</p><div className="flex justify-end gap-2"><button className={control} onClick={close}>Cancel</button><button className={primary} onClick={confirm.run}>Confirm</button></div></>}
            {receipt && <div className="grid gap-3 text-sm"><b>SCMS · Addis Ababa Branch</b><p>{receipt.saleNumber || receipt.id} · {receipt.date} · {receipt.status || 'Completed'}</p><p>{receipt.customer} · {receipt.method}</p>{receipt.discount ? <p>Discount: {receipt.discount}%</p> : null}{receipt.items?.map((i, idx) => <p key={idx}>{i}</p>)}{receipt.payments?.length ? receipt.payments.map((p, idx) => <p key={`p-${idx}`}>{p.method}: {money(p.amount)}{p.reference ? ` · ${p.reference}` : ''}</p>) : <p>Payment: {receipt.method}{receipt.amountPaid ? ` · ${money(receipt.amountPaid)}` : ''}{receipt.reference ? ` · ${receipt.reference}` : ''}</p>}<strong>Total: {money(receipt.total)}</strong>{receipt.reference && <p>Reference: {receipt.reference}</p>}<button className={`${primary} print:hidden`} onClick={() => window.print()}>Print receipt</button></div>}
            {profile && <form className="grid gap-3" onSubmit={async (e) => { e.preventDefault(); if (!profile.Name.trim()) { setError('Enter a name.'); return } if (profile.Password && (profile.Password.length < 8 || profile.Password !== profile['Confirm password'])) { setError('Use at least 8 characters and make sure the new passwords match.'); return } try { if (profile.Password) await authService.changePassword(profile['Current password'] || '', profile.Password) ; await employeeService.update(account.id, { fullName: profile.Name.trim() }); await loadAll(); record('Profile updated', profile.Name, 'General', 'Employee'); close() } catch (err: any) { setError(err?.data?.message || err?.message || 'Profile update failed.') } }}>{['Name', 'Current password', 'Password', 'Confirm password'].map(k => input(k, profile[k] || '', v => setProfile({ ...profile, [k]: v })))}<p className="text-sm">Leave the new password blank to keep your current password.</p><button className={primary}>Save profile</button></form>}
            {history && salesTable(sales.filter(s => s.customer === history.Name))}
            {alerts && stockRows(low)}
            {error && <p role="alert" className="mt-3 text-sm text-red-800">{error}</p>}
        </dialog>
    </div>
}
export default App
