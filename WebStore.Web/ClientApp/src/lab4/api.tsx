import { useCallback } from 'react'
import { useSession } from '../app/session'
import { errorText } from '../app/api'
import type { ApiRequest } from '../app/api'
import { useData } from '../app/useData'

export { errorText, useSession }
export type { ApiRequest }

export function useLoad<T>(load: (api: ApiRequest, signal: AbortSignal) => Promise<T>) {
  const { request } = useSession()
  return useData(useCallback((signal: AbortSignal) => load(request, signal), [load, request]))
}
