import { api } from '../lib/api'

export const supplierService = {
  list: (params?: { search?: string; isActive?: boolean }) =>
    api.get('/suppliers', { query: params as any }),
  get: (id: string) => api.get(`/suppliers/${id}`),
  create: (data: any) => api.post('/suppliers', data),
  update: (id: string, data: any) => api.put(`/suppliers/${id}`, data),
}
