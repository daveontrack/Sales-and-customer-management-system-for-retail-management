import { api } from '../lib/api'

export const purchaseService = {
  list: (params?: { status?: string; supplierId?: string; pageNumber?: number; pageSize?: number }) =>
    api.get('/purchase-orders', { query: params as any }),
  get: (id: string) => api.get(`/purchase-orders/${id}`),
  create: (data: any) => api.post('/purchase-orders', data),
  update: (id: string, data: any) => api.put(`/purchase-orders/${id}`, data),
  receive: (id: string, data: any) => api.post(`/purchase-orders/${id}/receipts`, data),
  cancel: (id: string) => api.post(`/purchase-orders/${id}/cancel`),
}
