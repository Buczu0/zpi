import { createContext, useCallback, useContext, useEffect, useMemo, useRef, useState } from 'react'
import type { ReactNode } from 'react'
import { flushSync } from 'react-dom'
import { ApiError, send } from './api'
import type { ApiRequest, RequestOptions } from './api'
import { useCart } from './cart'

type Profile = { firstName: string; lastName: string; isAdmin: boolean; isCustomer: boolean }
export type Session = { token: string; expires: number; profile: Profile }
type State = { session: Session | null; notice: string }
type SessionContextValue = State & {
  login: (email: string, password: string, signal: AbortSignal) => Promise<void>
  logout: () => void
  expire: (session: Session) => void
  request: ApiRequest
}
const SessionContext = createContext<SessionContextValue | null>(null)
const expired = 'Sesja wygasła. Zaloguj się ponownie.'

export function SessionProvider({ children }: { children: ReactNode }) {
  const [state, setState] = useState<State>({ session: null, notice: '' })
  const { session } = state
  const { clear } = useCart()
  const loginRequest = useRef<AbortController | null>(null)

  const login = useCallback(async (email: string, password: string, signal: AbortSignal) => {
    loginRequest.current?.abort()
    const own = new AbortController()
    loginRequest.current = own
    const combined = AbortSignal.any([signal, own.signal])
    try {
      const data = new FormData()
      data.set('Login', email)
      data.set('Password', password)
      const result = await send<{ access_token: string; expires_in: string }>('/api/AccountApi/Login', { method: 'POST', data, signal: combined })
      const expires = Date.parse(result.expires_in)
      if (!result.access_token || !Number.isFinite(expires) || expires <= Date.now()) throw new Error(expired)
      const profile = await send<Profile>('/api/session', { signal: combined }, result.access_token)
      combined.throwIfAborted()
      setState({ session: { token: result.access_token, expires, profile }, notice: '' })
    } finally {
      if (loginRequest.current === own) loginRequest.current = null
    }
  }, [])

  const logout = useCallback(() => {
    loginRequest.current?.abort()
    setState({ session: null, notice: '' })
    clear()
  }, [clear])
  const expire = useCallback((old: Session) => {
    setState(current => current.session === old ? { session: null, notice: expired } : current)
  }, [])

  useEffect(() => {
    function leave() {
      loginRequest.current?.abort()
      flushSync(() => setState({ session: null, notice: '' }))
    }
    window.addEventListener('pagehide', leave)
    return () => window.removeEventListener('pagehide', leave)
  }, [])

  useEffect(() => {
    if (!session) return
    let timer: number
    function schedule(active: Session) {
      window.clearTimeout(timer)
      const remaining = active.expires - Date.now()
      if (remaining <= 0) { expire(active); return }
      timer = window.setTimeout(() => schedule(active), Math.min(remaining, 2_147_483_647))
    }
    const check = () => schedule(session)
    check()
    document.addEventListener('visibilitychange', check)
    return () => {
      window.clearTimeout(timer)
      document.removeEventListener('visibilitychange', check)
    }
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

  const context = useMemo(() => ({ ...state, login, logout, expire, request }), [state, login, logout, expire, request])
  return <SessionContext.Provider value={context}>{children}</SessionContext.Provider>
}

export function useSession() {
  const session = useContext(SessionContext)
  if (!session) throw new Error('Brak kontekstu sesji WebStore.')
  return session
}
