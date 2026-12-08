import React, { useState } from 'react'
import { purchaseService } from '../services/purchaseService'
import type { AppApi } from '../types'

type PurchaseItem = { productId: string; quantity: string; unitPrice: string }

export function PurchasesPage({ app }: { app: AppApi }) {
  const {
    db, setDb, search, setSearch, filter, setFilter, page, setPage, notice, setNotice, error, setError,
    low, logs, setLogs, record, put, match, panel, control, primary, badge, money, day, openEdit, ask, loadAll,
  } = app as any

  const [showModal, setShowModal] = useState(false)
  const [editingOrder, setEditingOrder] = useState<string | null>(null)
  const [editingPoId, setEditingPoId] = useState<string | null>(null)
  const [supplier, setSupplier] = useState(db.Suppliers[0]?.Name || '')
  const [items, setItems] = useState<PurchaseItem[]>([{ productId: db.Products[0]?.id || '', quantity: '1', unitPrice: '' }])
  const [modalError, setModalError] = useState('')
  const [saving, setSaving] = useState(false)

  const orders = (() => {
    const groups = new Map<string, any[]>()
    for (const row of db.Purchases) {
      const key = row.Order || row.id
      if (!groups.has(key)) groups.set(key, [])
      groups.get(key)!.push(row)
    }
    return Array.from(groups.entries()).map(([id, rows]) => {
      const total = rows.reduce((n, r) => n + Number(r.Subtotal || (Number(r.Quantity) * Number(r['Unit Price'] || 0))), 0)
      const received = rows.every(r => r.Status === 'Received' || Number(r.Received || 0) >= Number(r.Quantity))
      const partial = rows.some(r => Number(r.Received || 0) > 0) && !received
      return {
        id,
        purchaseOrderId: rows[0]?.PurchaseOrderId,
        supplier: rows[0].Supplier,
        rows,
        total,
        status: received ? 'Received' : partial ? 'Partially Received' : (rows[0].Status || 'Draft'),
      }
    })
  })()

  const filteredOrders = orders.filter(order => {
    const textMatch = order.supplier.toLowerCase().includes(search.toLowerCase()) ||
      order.id.toLowerCase().includes(search.toLowerCase()) ||
      order.rows.some((r: any) => match(r))
    const statusMatch = filter === 'All' || order.status === filter
    return textMatch && statusMatch
  })

  function openNew() {
    setEditingOrder(null)
    setEditingPoId(null)
    setSupplier(db.Suppliers[0]?.Name || '')
    setItems([{ productId: db.Products[0]?.id || '', quantity: '1', unitPrice: '' }])
    setModalError('')
    setShowModal(true)
  }

  function openEditOrder(orderId: string) {
    const order = orders.find(o => o.id === orderId)
    if (!order) return
    setEditingOrder(order.id)
    setEditingPoId(order.purchaseOrderId || null)
    setSupplier(order.supplier)
    setItems(order.rows.map((r: any) => ({
      productId: r.Product,
      quantity: r.Quantity,
      unitPrice: r['Unit Price'] || '',
    })))
    setModalError('')
    setShowModal(true)
  }

  function updateItem(index: number, patch: Partial<PurchaseItem>) {
    setItems(items.map((item, i) => i === index ? { ...item, ...patch } : item))
  }

  function addItem() {
    setItems([...items, { productId: db.Products[0]?.id || '', quantity: '1', unitPrice: '' }])
  }

  function removeItem(index: number) {
    if (items.length === 1) return
    setItems(items.filter((_, i) => i !== index))
  }

  function onProductChange(index: number, productId: string) {
    const product = db.Products.find((p: any) => p.id === productId)
    updateItem(index, { productId, unitPrice: items[index].unitPrice || String(product?.Cost || 0) })
  }

  async function saveOrder() {
    if (!supplier.trim()) { setModalError('Select a supplier.'); return }
    if (!items.length) { setModalError('Add at least one product.'); return }
    const seen = new Set<string>()
    for (const item of items) {
      if (!item.productId) { setModalError('Select a product for every item.'); return }
      if (seen.has(item.productId)) { setModalError('Each product can only be added once per order.'); return }
      seen.add(item.productId)
      const q = Number(item.quantity)
      const price = Number(item.unitPrice)
      if (!Number.isSafeInteger(q) || q <= 0) { setModalError('Quantities must be whole numbers greater than zero.'); return }
      if (!Number.isFinite(price) || price < 0) { setModalError('Unit prices must be zero or greater.'); return }
    }
    const supplierObj = db.Suppliers.find((s: any) => s.Name === supplier)
    const supplierId = supplierObj?.id
    if (!supplierId) { setModalError('Supplier not found.'); return }
    const payload = {
      supplierId,
      items: items.map(item => ({ productId: item.productId, quantityOrdered: Number(item.quantity), unitCost: Number(item.unitPrice) })),
    }
    setSaving(true)
    try {
      if (editingPoId) {
        await purchaseService.update(editingPoId, payload)
      } else {
        await purchaseService.create(payload)
      }
      await loadAll()
      record(editingOrder ? 'Purchase order updated' : 'Purchase order created', `${supplier} · ${items.length} item(s)`, 'Purchase', 'Purchase')
      setModalError('')
      setShowModal(false)
    } catch (e: any) {
      setModalError(e?.data?.message || e?.message || 'Save failed.')
    } finally {
      setSaving(false)
    }
  }

  async function receiveItem(row: any) {
    const remaining = Number(row.Quantity) - Number(row.Received || 0)
    const entered = window.prompt(`Received quantity for ${db.Products.find((p: any) => p.id === row.Product)?.Name || 'product'} (remaining ${remaining}):`, String(remaining))
    if (entered === null) return
    const q = Number(entered)
    if (!Number.isSafeInteger(q) || q <= 0 || q > remaining) {
      setError('Enter a whole received quantity from 1 to the remaining quantity.')
      return
    }
    const poId = row.PurchaseOrderId || (db.Purchases.find((r: any) => r.Order === (row.Order || row.id))?.PurchaseOrderId)
    if (!poId) { setError('Purchase order not found.'); return }
    const itemId = row.PurchaseOrderItemId || row.id
    ask(`Receive ${q} units?`, async () => {
      const p = db.Products.find((prod: any) => prod.id === row.Product)
      if (!p || p.Status !== 'Active') { setError('Activate the product before receiving stock.'); return }
      try {
        await purchaseService.receive(poId, { items: [{ purchaseOrderItemId: itemId, quantityReceived: q, unitCost: Number(row['Unit Price'] || 0) }] })
        await loadAll()
        record('Purchase received', `${p.Name} · +${q} units`, 'Stock', 'Purchase')
        close()
      } catch (e: any) {
        setError(e?.data?.message || e?.message || 'Receive failed.')
      }
    })
  }

  async function cancelOrder(order: any) {
    const poId = order.purchaseOrderId
    if (!poId) return
    if (!window.confirm(`Cancel purchase order ${order.id}?`)) return
    try {
      await purchaseService.cancel(poId)
      await loadAll()
      record('Purchase order cancelled', `${order.id}`, 'Purchase', 'Purchase')
    } catch (e: any) {
      setError(e?.data?.message || e?.message || 'Cancel failed.')
    }
  }

  const modalTotal = items.reduce((n, item) => n + (Number(item.quantity) || 0) * (Number(item.unitPrice) || 0), 0)

  return (
    <div>
      <div className="mb-4 flex justify-end">
        <button className={primary} onClick={openNew}>+ New purchase order</button>
      </div>
      {filteredOrders.length === 0 && <p className="text-sm text-[#526359]">No matching purchase orders.</p>}
      {filteredOrders.map(order => (
        <section key={order.id} className={`${panel} mb-4 overflow-hidden`}>
          <div className="flex flex-wrap items-center justify-between gap-2 px-5 py-3">
            <div>
              <h2 className="font-bold">{order.id}</h2>
              <p className="mt-1 text-sm text-[#526359]">{order.supplier} · {order.rows.length} item(s) · {money(order.total)}</p>
            </div>
            <div className="flex gap-2">
              <span className={badge}>{order.status}</span>
              {(order.status === 'Draft' || order.status === 'Ordered' || order.status === 'Pending' || order.status === 'Partially Received') && <button className={control} onClick={() => openEditOrder(order.id)}>Edit</button>}
              {order.status !== 'Received' && order.status !== 'Cancelled' && <button className={control} onClick={() => cancelOrder(order)}>Cancel</button>}
            </div>
          </div>
          <div className="overflow-x-auto">
            <table className="w-full whitespace-nowrap text-left text-sm">
              <thead className="bg-[#f5f8f5] text-[#516359]">
                <tr>
                  {['Product', 'Quantity', 'Unit price', 'Subtotal', 'Received', 'Status', 'Actions'].map(h => <th key={h} className="px-5 py-3 font-medium">{h}</th>)}
                </tr>
              </thead>
              <tbody>
                {order.rows.map((row: any) => (
                  <tr key={row.id} className="border-t border-[#edf0ed]">
                    <td className="px-5 py-3">{db.Products.find((p: any) => p.id === row.Product)?.Name || '—'}</td>
                    <td className="px-5 py-3">{row.Quantity}</td>
                    <td className="px-5 py-3">{money(Number(row['Unit Price'] || 0))}</td>
                    <td className="px-5 py-3">{money(Number(row.Subtotal || 0))}</td>
                    <td className="px-5 py-3">{row.Received || 0}</td>
                    <td className="px-5 py-3"><span className={badge}>{row.Status}</span></td>
                    <td className="px-5 py-3">
                      {(row.Status === 'Pending' || row.Status === 'Partially Received' || row.Status === 'Draft' || row.Status === 'Ordered') && (
                        <button className={primary} onClick={() => receiveItem(row)}>Receive</button>
                      )}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </section>
      ))}
      {showModal && (
        <div className="fixed inset-0 z-40 grid place-items-center bg-black/35 p-4">
          <div className={`${panel} w-full max-w-3xl p-5`}>
            <div className="mb-4 flex items-center justify-between gap-2">
              <h2 className="text-xl font-bold">{editingOrder ? 'Edit purchase order' : 'New purchase order'}</h2>
              <button className={control} onClick={() => setShowModal(false)}>×</button>
            </div>
            <div className="grid gap-3">
              <label className="grid gap-1 text-sm">
                Supplier
                <select className={control} value={supplier} onChange={e => setSupplier(e.target.value)}>
                  {db.Suppliers.map((s: any) => <option key={s.id} value={s.Name}>{s.Name}</option>)}
                </select>
              </label>
              {items.map((item, index) => (
                <div key={index} className="grid gap-2 sm:grid-cols-[1.4fr_.7fr_.8fr_auto]">
                  <select className={control} value={item.productId} onChange={e => onProductChange(index, e.target.value)}>
                    {db.Products.filter((p: any) => p.Status === 'Active').map((p: any) => <option key={p.id} value={p.id}>{p.Name}</option>)}
                  </select>
                  <input type="number" min="1" step="1" className={control} value={item.quantity} onChange={e => updateItem(index, { quantity: e.target.value })} placeholder="Qty" />
                  <input type="number" min="0" step="0.01" className={control} value={item.unitPrice} onChange={e => updateItem(index, { unitPrice: e.target.value })} placeholder="Unit price" />
                  <button className={control} disabled={items.length === 1} onClick={() => removeItem(index)}>Remove</button>
                </div>
              ))}
              <button className={control} onClick={addItem}>Add product</button>
              <div className="flex justify-between text-sm"><span>Order total</span><b>{money(modalTotal)}</b></div>
              {modalError && <p role="alert" className="text-sm text-red-800">{modalError}</p>}
              <div className="flex justify-end gap-2">
                <button className={control} onClick={() => setShowModal(false)}>Cancel</button>
                <button className={primary} disabled={saving} onClick={saveOrder}>{saving ? 'Saving…' : 'Save purchase order'}</button>
              </div>
            </div>
          </div>
        </div>
      )}
    </div>
  )
}

export default PurchasesPage