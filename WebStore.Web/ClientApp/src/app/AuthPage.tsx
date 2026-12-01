import { useEffect, useRef, useState } from 'react'
import type { FormEvent, ReactNode } from 'react'
import { Link, Navigate, useLocation, useNavigate } from 'react-router'
import { useSession } from './session'
import { errorText, send } from './api'

export function RequireAccess({ children, role }: { children: ReactNode; role?: 'admin' | 'customer' }) {
  const { session } = useSession()
  const location = useLocation()
  if (!session) return <Navigate to="/logowanie" state={{ from: location.pathname + location.search + location.hash }} replace />
  const permitted = role === 'admin' ? session.profile.isAdmin : role === 'customer' ? session.profile.isCustomer : true
  if (!permitted) return <main className="content"><div className="shop-empty">
    <h1>Brak dostępu</h1>
    <p>{role === 'admin' ? 'Panel jest dostępny dla administratorów.' : 'Do zamówień potrzebne jest konto klienta.'}</p>
    <Link className="button" to="/katalog">Przejdź do katalogu</Link>
  </div></main>
  return children
}

export function AuthPage({ register = false }: { register?: boolean }) {
  const { session, login, notice } = useSession()
  const location = useLocation()
  const navigate = useNavigate()
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)
  const pending = useRef<AbortController | null>(null)
  useEffect(() => {
    const abort = () => pending.current?.abort()
    window.addEventListener('pagehide', abort)
    return () => {
      window.removeEventListener('pagehide', abort)
      abort()
    }
  }, [])
  const from = location.state?.from
  const target = typeof from === 'string' && from.startsWith('/') && !from.startsWith('//') && !from.includes('\\')
    ? from : session?.profile.isAdmin ? '/lab4' : '/'
  if (session) return <Navigate to={target} replace />

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    if (pending.current) return
    const form = new FormData(event.currentTarget)
    const email = String(form.get('email') ?? '')
    const password = String(form.get('password') ?? '')
    const attempt = new AbortController()
    pending.current = attempt
    setBusy(true)
    setError('')
    try {
      if (register) {
        await send('/api/AccountApi/Register', {
          method: 'POST',
          signal: attempt.signal,
          data: { email, password, firstName: form.get('firstName'), lastName: form.get('lastName') },
        })
        if (!attempt.signal.aborted)
          void navigate('/logowanie', { replace: true, state: { from, email, registered: true } })
      } else await login(email, password, attempt.signal)
    } catch (failure) {
      if (!attempt.signal.aborted) setError(errorText(failure))
    } finally {
      pending.current = null
      setBusy(false)
    }
  }
  const hint = !register && location.state?.registered ? 'Konto jest gotowe. Zaloguj się, aby kontynuować.' : notice
  return <main className="content auth-layout">
    <section className="auth-card">
      <h1>{register ? 'Załóż konto klienta' : 'Zaloguj się'}</h1>
      {hint && !error && <p role="status" className="notice-info">{hint}</p>}
      <form onSubmit={submit} className="shop-form">
        {register && <div className="fields-pair">
          <label>Imię<input name="firstName" required maxLength={80} autoComplete="given-name" /></label>
          <label>Nazwisko<input name="lastName" required maxLength={80} autoComplete="family-name" /></label>
        </div>}
        <label>E-mail<input name="email" type="email" required minLength={6} maxLength={50}
          autoComplete="username" defaultValue={location.state?.email ?? ''} /></label>
        <label>Hasło<input name="password" type="password" required minLength={6} maxLength={100}
          autoComplete={register ? 'new-password' : 'current-password'} /></label>
        {register && <p className="muted small">Co najmniej 6 znaków, mała i wielka litera, cyfra oraz znak specjalny.</p>}
        {error && <p role="alert" className="notice-error">{error}</p>}
        <button className="button" disabled={busy}>{busy ? 'Proszę czekać…' : register ? 'Załóż konto' : 'Zaloguj się'}</button>
      </form>
      <Link to={register ? '/logowanie' : '/rejestracja'} state={{ from }}>
        {register ? 'Masz już konto? Zaloguj się' : 'Załóż konto klienta'}
      </Link>
    </section>
  </main>
}
