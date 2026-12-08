import { api } from '../lib/api'

export interface LoginResponse {
  accessToken: string
  user: { userId: string; username: string; fullName: string; role: string }
}

export const authService = {
  login: (username: string, password: string) =>
    api.post<LoginResponse>('/auth/login', { username, password }),
  me: () => api.get<LoginResponse['user'] & { employeeId?: string; roleId?: string; roleName?: string; phone?: string; email?: string; isActive?: boolean }>('/auth/me'),
  changePassword: (currentPassword: string, newPassword: string) =>
    api.post('/auth/change-password', { currentPassword, newPassword }),
}
