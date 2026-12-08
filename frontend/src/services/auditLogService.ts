import { api } from '../lib/api'
export const auditLogService = {
  list: (params?: any) => api.get('/audit-logs', { query: params }),
}