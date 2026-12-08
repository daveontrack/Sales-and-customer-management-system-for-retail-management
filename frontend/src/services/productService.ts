import { api } from '../lib/api'

export const productService = {
  list: (params?: { search?: string; categoryId?: string; isActive?: boolean; lowStock?: boolean; pageNumber?: number; pageSize?: number }) =>
    api.get('/products', { query: params as any }),
  get: (id: string) => api.get(`/products/${id}`),
  create: (data: any) => api.post('/products', data),
  update: (id: string, data: any) => api.put(`/products/${id}`, data),
  setStatus: (id: string, isActive: boolean) => api.patch(`/products/${id}/status`, { isActive }),
}
