import { api } from '../lib/api'

export const inventoryService = {
  stockLevels: (params?: { search?: string; categoryId?: string; lowStockOnly?: boolean }) =>
    api.get('/inventory/stock-levels', { query: params as any }),
  adjust: (data: any) => api.post('/inventory/adjustments', data),
}
