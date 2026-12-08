import { api } from '../lib/api'

export const customerService = {
  list: (params?: { search?: string; isActive?: boolean; pageNumber?: number; pageSize?: number }) =>
    api.get('/customers', { query: params as any }),
  get: (id: string) => api.get(`/customers/${id}`),
  sales: (id: string) => api.get(`/customers/${id}/sales`),
  create: (data: any) => api.post('/customers', data),
  update: (id: string, data: any) => api.put(`/customers/${id}`, data),
}
