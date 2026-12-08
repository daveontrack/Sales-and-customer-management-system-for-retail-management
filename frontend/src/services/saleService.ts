import { api } from '../lib/api'

export const saleService = {
  list: (params?: { status?: string; customerId?: string; from?: string; to?: string; pageNumber?: number; pageSize?: number }) =>
    api.get('/sales', { query: params as any }),
  get: (id: string) => api.get(`/sales/${id}`),
  create: (data: any) => api.post('/sales', data),
  update: (id: string, data: any) => api.put(`/sales/${id}`, data),
  addItem: (id: string, data: any) => api.post(`/sales/${id}/items`, data),
  updateItem: (id: string, itemId: string, data: any) => api.put(`/sales/${id}/items/${itemId}`, data),
  removeItem: (id: string, itemId: string) => api.delete(`/sales/${id}/items/${itemId}`),
  payments: (id: string, data: any) => api.post(`/sales/${id}/payments`, data),
  complete: (id: string) => api.post(`/sales/${id}/complete`),
  cancel: (id: string, reason: string) => api.post(`/sales/${id}/cancel`, { cancellationReason: reason }),
}
