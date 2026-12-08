/**
 * Centralized HTTP client for the future ASP.NET Core 8 API.
 *
 * The frontend still uses demo data. These helpers only prepare the
 * transport layer and do not call any endpoint yet.
 */

export type ApiRequestOptions = Omit<RequestInit, 'body'> & {
  body?: unknown
  query?: Record<string, string | number | boolean | undefined>
}

export class ApiError extends Error {
  status: number
  statusText: string
  data: unknown

  constructor(status: number, statusText: string, data: unknown) {
    let message = `API request failed with status ${status}: ${statusText}`
    if (data && typeof data === 'object') {
      const d = data as any
      if (typeof d.message === 'string' && d.message) message = d.message
      else if (typeof d.title === 'string' && d.title) message = d.title
      else if (d.errors && typeof d.errors === 'object') {
        const parts: string[] = []
        for (const [key, value] of Object.entries(d.errors)) {
          if (Array.isArray(value)) value.forEach(v => parts.push(`${key}: ${v}`))
          else parts.push(`${key}: ${value}`)
        }
        if (parts.length) message = parts.join('; ')
      }
    }
    super(message)
    this.name = 'ApiError'
    this.status = status
    this.statusText = statusText
    this.data = data
  }
}

const _rawBase = (import.meta.env.VITE_API_BASE_URL ?? '').replace(/\/$/, '')
const API_BASE_URL = _rawBase && !_rawBase.toLowerCase().endsWith('/api') ? `${_rawBase}/api` : _rawBase

type TokenProvider = () => string | null

let tokenProvider: TokenProvider = () => {
  try {
    return window.localStorage.getItem('scms_access_token')
  } catch {
    return null
  }
}

export function setTokenProvider(provider: TokenProvider): void {
  tokenProvider = provider
}

export function getApiBaseUrl(): string {
  return API_BASE_URL
}

function buildUrl(path: string, query?: ApiRequestOptions['query']): string {
  const normalizedPath = path.startsWith('/') ? path : `/${path}`
  const url = new URL(`${API_BASE_URL}${normalizedPath}`, window.location.origin)

  if (query) {
    for (const [key, value] of Object.entries(query)) {
      if (value !== undefined) {
        url.searchParams.set(key, String(value))
      }
    }
  }

  return API_BASE_URL ? url.toString() : `${normalizedPath}${url.search}`
}

async function parseResponse(response: Response): Promise<unknown> {
  if (response.status === 204) {
    return null
  }

  const contentType = response.headers.get('content-type') ?? ''
  if (contentType.includes('application/json')) {
    return response.json()
  }

  const text = await response.text()
  return text.length ? text : null
}

export async function request<TResponse = unknown>(
  path: string,
  options: ApiRequestOptions = {},
): Promise<TResponse> {
  const { body, query, headers, ...rest } = options
  const token = tokenProvider()

  const timeoutMs = Number(import.meta.env.VITE_API_TIMEOUT_MS ?? 30000)
  const controller = new AbortController()
  const timer = setTimeout(() => controller.abort(), Number.isFinite(timeoutMs) && timeoutMs > 0 ? timeoutMs : 30000)

  let response: Response
  try {
    response = await fetch(buildUrl(path, query), {
      ...rest,
      signal: controller.signal,
      headers: {
        Accept: 'application/json',
        ...(body !== undefined ? { 'Content-Type': 'application/json' } : {}),
        ...(token ? { Authorization: `Bearer ${token}` } : {}),
        ...headers,
      },
      body: body !== undefined ? JSON.stringify(body) : undefined,
    })
  } catch (e: any) {
    clearTimeout(timer)
    if (e?.name === 'AbortError') throw new ApiError(408, 'Request Timeout', { message: 'Request timed out.' })
    throw e
  }
  clearTimeout(timer)

  const data = await parseResponse(response)

  if (!response.ok) {
    throw new ApiError(response.status, response.statusText, data)
  }

  return data as TResponse
}

export const api = {
  get: <TResponse = unknown>(path: string, options?: ApiRequestOptions) =>
    request<TResponse>(path, { ...options, method: 'GET' }),
  post: <TResponse = unknown>(path: string, body?: unknown, options?: ApiRequestOptions) =>
    request<TResponse>(path, { ...options, method: 'POST', body }),
  put: <TResponse = unknown>(path: string, body?: unknown, options?: ApiRequestOptions) =>
    request<TResponse>(path, { ...options, method: 'PUT', body }),
  patch: <TResponse = unknown>(path: string, body?: unknown, options?: ApiRequestOptions) =>
    request<TResponse>(path, { ...options, method: 'PATCH', body }),
  delete: <TResponse = unknown>(path: string, options?: ApiRequestOptions) =>
    request<TResponse>(path, { ...options, method: 'DELETE' }),
}
