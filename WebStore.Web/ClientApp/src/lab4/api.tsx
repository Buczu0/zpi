import { createContext, useCallback, useContext, useEffect, useMemo, useState } from 'react'
import type { ReactNode } from 'react'
import { isLosslessNumber, parse, stringify } from 'lossless-json'
import { lookupsPath } from './models'

type RequestOptions = {
  method?: 'GET' | 'POST' | 'PUT' | 'DELETE'
  data?: unknown
  signal?: AbortSignal
}

export type ApiRequest = <T>(path: string, options?: RequestOptions) => Promise<T>

class ApiError extends Error {
  constructor(readonly status: number, message: string) { super(message) }
}

type Problem = { title?: string; detail?: string; errors?: Record<string, string[]> }
const preciseFields = new Set(['trackingNumber', 'price', 'unitPrice', 'totalAmount'])

async function send<T>(path: string, options: RequestOptions, token?: string): Promise<T> {
  const headers = new Headers({ Accept: 'application/json' })
  if (token) headers.set('Authorization', 'Bearer ' + token)
  const { data, method = 'GET', signal } = options
  const form = data instanceof FormData
  if (data !== undefined && !form) headers.set('Content-Type', 'application/json')
  const body = form ? data : data === undefined ? undefined : stringify(data)
  const response = await fetch(path, { method, headers, body, signal, credentials: 'omit', cache: 'no-store' })
  if (!response.ok) {
    const problem = (await response.json().catch(() => ({}))) as Problem
    const details = Object.entries(problem.errors ?? {}).map(([field, messages]) =>
      (field ? field + ' — ' : '') + messages.join(' ')).join(' ')
    const fallback = response.status === 403 ? 'Dostęp do panelu wymaga roli Admin.'
      : response.status === 404 ? 'Nie znaleziono wskazanego rekordu.'
        : 'Nie udało się wykonać żądania. Spróbuj ponownie.'
    throw new ApiError(response.status, problem.detail ?? (details || problem.title || fallback))
  }
  if (response.status === 204) return undefined as T
  return parse(await response.text(), (key, value) => {
    if (!isLosslessNumber(value)) return value
    return preciseFields.has(key) ? value.value : Number(value.value)
  }) as T
}

export function errorText(error: unknown) {
  return error instanceof TypeError ? 'Brak połączenia z serwerem. Spróbuj ponownie.'
    : error instanceof Error ? error.message : 'Nie udało się wykonać operacji.'
}

type Session = { token: string; expires: number }
type SessionState = { session: Session | null; notice: string }
type SessionContext = SessionState & {
  login: (email: string, password: string) => Promise<void>
  logout: () => void
  request: ApiRequest
}
const Context = createContext<SessionContext | null>(null)
const expired = 'Sesja wygasła. Zaloguj się ponownie.'

export function SessionProvider({ children }: { children: ReactNode }) {
  const [state, setState] = useState<SessionState>({ session: null, notice: '' })
  const { session } = state

  const login = useCallback(async (email: string, password: string) => {
    const data = new FormData()
    data.set('Login', email)
    data.set('Password', password)
    const result = await send<{ access_token: string; expires_in: string }>('/api/AccountApi/Login', { method: 'POST', data })
    const expires = Date.parse(result.expires_in)
    if (!result.access_token || !Number.isFinite(expires) || expires <= Date.now()) throw new Error(expired)
    await send(lookupsPath, {}, result.access_token)
    setState({ session: { token: result.access_token, expires }, notice: '' })
  }, [])

  const logout = useCallback(() => setState({ session: null, notice: '' }), [])
  const expire = useCallback((old: Session) => {
    setState(current => current.session === old ? { session: null, notice: expired } : current)
  }, [])

  useEffect(() => {
    if (!session) return
    let timer: number
    function schedule(active: Session) {
      const remaining = active.expires - Date.now()
      if (remaining <= 0) { expire(active); return }
      timer = window.setTimeout(() => schedule(active), Math.min(remaining, 2_147_483_647))
    }
    schedule(session)
    return () => window.clearTimeout(timer)
  }, [session, expire])

  const request: ApiRequest = useCallback(async <T,>(path: string, options: RequestOptions = {}) => {
    if (!session) throw new Error(expired)
    if (session.expires <= Date.now()) { expire(session); throw new Error(expired) }
    try { return await send<T>(path, options, session.token) }
    catch (error) {
      if (error instanceof ApiError && error.status === 401) expire(session)
      throw error
    }
  }, [session, expire])

  const context = useMemo(() => ({ ...state, login, logout, request }), [state, login, logout, request])
  return <Context.Provider value={context}>{children}</Context.Provider>
}

export function useSession() {
  const session = useContext(Context)
  if (!session) throw new Error('Brak kontekstu sesji Lab4.')
  return session
}

type LoadState<T> = { state: 'loading' } | { state: 'error'; message: string } | { state: 'ready'; data: T }
export function useLoad<T>(load: (api: ApiRequest, signal: AbortSignal) => Promise<T>) {
  const { request } = useSession()
  const [revision, setRevision] = useState(0)
  const [result, setResult] = useState<LoadState<T>>({ state: 'loading' })

  useEffect(() => {
    const controller = new AbortController()
    setResult({ state: 'loading' })
    load(request, controller.signal).then(
      data => { if (!controller.signal.aborted) setResult({ state: 'ready', data }) },
      error => { if (!controller.signal.aborted) setResult({ state: 'error', message: errorText(error) }) },
    )
    return () => controller.abort()
  }, [request, load, revision])

  return { result, retry: () => setRevision(value => value + 1) }
}
