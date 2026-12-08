import { api } from '../lib/api'

export const employeeService = {
  list: (params?: { search?: string; isActive?: boolean; pageNumber?: number; pageSize?: number }) =>
    api.get('/employees', { query: params as any }),
  get: (id: string) => api.get(`/employees/${id}`),
  create: (data: any) => api.post('/employees', data),
  update: (id: string, data: any) => api.put(`/employees/${id}`, data),
  setStatus: (id: string, isActive: boolean) => api.patch(`/employees/${id}/status`, { isActive }),
}
