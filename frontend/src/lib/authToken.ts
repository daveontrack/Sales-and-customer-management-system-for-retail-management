const ACCESS_TOKEN_KEY = 'scms_access_token'

export function getAccessToken(): string | null {
  try {
    return window.localStorage.getItem(ACCESS_TOKEN_KEY)
  } catch {
    return null
  }
}

export function setAccessToken(token: string | null): void {
  try {
    if (token === null) {
      window.localStorage.removeItem(ACCESS_TOKEN_KEY)
    } else {
      window.localStorage.setItem(ACCESS_TOKEN_KEY, token)
    }
  } catch {
    // Storage may be unavailable; token handling remains injectable.
  }
}

export function clearAccessToken(): void {
  setAccessToken(null)
}
