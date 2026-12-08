import { useCallback, useState } from 'react'
import type { ApiRequestState } from '../types/api'

export function useApi<TData>() {
  const [state, setState] = useState<ApiRequestState<TData>>({
    data: null,
    isLoading: false,
    error: null,
  })

  const execute = useCallback(async (action: () => Promise<TData>) => {
    setState(current => ({ ...current, isLoading: true, error: null }))
    try {
      const data = await action()
      setState({ data, isLoading: false, error: null })
      return data
    } catch (error) {
      const message = error instanceof Error ? error.message : 'Unknown API error'
      setState(current => ({ ...current, isLoading: false, error: message }))
      throw error
    }
  }, [])

  const reset = useCallback(() => {
    setState({ data: null, isLoading: false, error: null })
  }, [])

  return { ...state, execute, reset }
}
