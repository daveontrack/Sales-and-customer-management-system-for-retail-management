import { api } from '../lib/api'

export const categoryService = {
  list: (params?: { search?: string; isActive?: boolean }) =>
    api.get('/categories', { query: params as any }),
  get: (id: string) => api.get(`/categories/${id}`),
  create: (data: any) => api.post('/categories', data),
  update: (id: string, data: any) => api.put(`/categories/${id}`, data),
}
