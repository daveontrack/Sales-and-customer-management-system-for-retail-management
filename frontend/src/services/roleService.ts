import { api } from '../lib/api'
export const roleService = {
  list: () => api.get('/roles'),
  get: (id: string) => api.get(`/roles/${id}`),
}