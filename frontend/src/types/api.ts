export interface ApiSuccessResponse<TData = unknown> {
  data: TData
  message?: string
}

export interface ApiErrorResponse {
  message: string
  errors?: Record<string, string[]>
  statusCode?: number
}

export interface PaginatedResponse<TData> {
  items: TData[]
  pageNumber: number
  pageSize: number
  totalCount: number
  totalPages: number
}

export interface AuthTokens {
  accessToken: string
  refreshToken?: string
  expiresAt?: string
}

export interface ApiRequestState<TData> {
  data: TData | null
  isLoading: boolean
  error: string | null
}
