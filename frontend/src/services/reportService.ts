import { api } from '../lib/api'

export const reportService = {
  dailySales: (date: string) => api.get('/reports/daily-sales', { query: { date } }),
  stock: () => api.get('/reports/stock'),
  paymentSummary: (from: string, to: string) => api.get('/reports/payment-summary', { query: { from, to } }),
}
