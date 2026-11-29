import { useCallback, useEffect, useRef, useState } from 'react'
import type { FormEvent } from 'react'
import { flushSync } from 'react-dom'
import { expiredNotice, useChatConnection } from './useChatConnection'
import type { ChatSession, Mode, Person } from './useChatConnection'
import './chat.css'

const modeLabels: Record<Mode, string> = { all: 'Wszyscy', person: 'Osoba', group: 'Grupa' }
const statusLabels = {
  connecting: 'Łączenie…',
  connected: 'Połączono',
  reconnecting: 'Ponowne łączenie…',
  disconnected: 'Rozłączono',
}

function personLabel(person: Person) {
  return `${person.firstName} ${person.lastName} (#${person.id})`
}

function ChatLogin({ onLogin, notice }: { onLogin: (session: ChatSession) => void; notice: string }) {
  const [error, setError] = useState('')
  const [pending, setPending] = useState(false)

  async function login(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    if (pending) return
    setPending(true)
    setError('')
    const request = new AbortController()
    const cancel = () => request.abort()
    window.addEventListener('pagehide', cancel, { once: true })
    try {
      const form = new FormData(event.currentTarget)
      const response = await fetch('/api/AccountApi/Login', {
        method: 'POST', body: form, credentials: 'omit', cache: 'no-store', signal: request.signal,
      })
      if (!response.ok) {
        setError(response.status === 401 ? 'Niepoprawny e-mail lub hasło.'
          : response.status === 400 ? 'Sprawdź format e-maila i hasła.' : 'Nie udało się zalogować. Spróbuj ponownie.')
        return
      }
      const result = await response.json()
      if (request.signal.aborted) return
      const expires = Date.parse(result.expires_in)
      if (typeof result.access_token !== 'string' || !result.access_token || !Number.isFinite(expires) || expires <= Date.now()) {
        setError('Serwer nie zwrócił ważnej sesji.')
        return
      }
      onLogin({ token: result.access_token, expires })
    } catch {
      if (!request.signal.aborted) setError('Brak połączenia z serwerem. Spróbuj ponownie.')
    } finally {
      window.removeEventListener('pagehide', cancel)
      setPending(false)
    }
  }

  return (
    <section className="chat-login chat-card" aria-labelledby="chat-login-title">
      <h2 id="chat-login-title">Logowanie do czatu</h2>
      {notice && <p role="status">{notice}</p>}
      <form onSubmit={login}>
        <label>E-mail<input name="Login" type="email" autoComplete="username" maxLength={50} required /></label>
        <label>Hasło<input name="Password" type="password" autoComplete="current-password" maxLength={100} required /></label>
        {error && <p className="chat-error" role="alert">{error}</p>}
        <button className="chat-primary" disabled={pending}>{pending ? 'Logowanie…' : 'Zaloguj się'}</button>
      </form>
    </section>
  )
}

function Conversation({ session, onExpired, onLogout }: { session: ChatSession; onExpired: () => void; onLogout: () => void }) {
  const { status, messages, directory, directoryError, send, reconnect } = useChatConnection(session, onExpired)
  const [mode, setMode] = useState<Mode>('all')
  const [target, setTarget] = useState('')
  const [text, setText] = useState('')
  const content = text.replace(/^\p{White_Space}+|\p{White_Space}+$/gu, '')
  const [feedback, setFeedback] = useState<{ error: boolean; text: string } | null>(null)
  const [sending, setSending] = useState(false)
  const log = useRef<HTMLOListElement>(null)
  const atEnd = useRef(true)
  const options = mode === 'person' ? directory?.people.map(person => ({ id: person.id, label: personLabel(person) }))
    : directory?.groups.map(group => ({ id: group.id, label: group.name }))
  const selected = options?.find(option => String(option.id) === target)

  useEffect(() => {
    if (atEnd.current && log.current) log.current.scrollTop = log.current.scrollHeight
  }, [messages])

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    if (sending || status !== 'connected') return
    if (content.length < 1 || content.length > 1000) {
      setFeedback({ error: true, text: 'Wpisz od 1 do 1000 znaków.' })
      return
    }
    if (mode !== 'all' && !selected) {
      setFeedback({ error: true, text: 'Wybierz odbiorcę.' })
      return
    }
    setSending(true)
    const error = await send(mode, selected?.id ?? null, content)
    setSending(false)
    if (error) setFeedback({ error: true, text: error })
    else {
      setText('')
      setFeedback({ error: false, text: 'Wysłano. Wpis trafia do aktualnie połączonych odbiorców.' })
    }
  }

  return (
    <section className="chat-card chat-room" aria-labelledby="chat-room-title">
      <header className="chat-room-header">
        <div>
          <h2 id="chat-room-title">Rozmowa</h2>
          <p className={`chat-status chat-status-${status}`} role="status">{statusLabels[status]}</p>
        </div>
        <div className="chat-account">
          {directory && <span>{personLabel(directory.me)}</span>}
          <button type="button" onClick={onLogout}>Wyloguj się</button>
        </div>
      </header>
      {directoryError && <p className="chat-error chat-connection-note" role="alert">{directoryError}</p>}
      {(status === 'disconnected' || directoryError) && (
        <div className="chat-connection-note"><button type="button" onClick={reconnect}>Połącz ponownie</button></div>
      )}
      <div className="chat-log" role="log" aria-label="Wiadomości">
        {messages.length === 0 && <p className="chat-empty">Tu pojawią się wiadomości z tej sesji.</p>}
        <ol ref={log} onScroll={event => {
          const list = event.currentTarget
          atEnd.current = list.scrollHeight - list.clientHeight - list.scrollTop < 32
        }}>
          {messages.map(message => (
            <li key={message.id} className="chat-message">
              <div><strong>{personLabel(message.author)}</strong><span>{modeLabels[message.mode]}</span></div>
              <p>{message.text}</p>
            </li>
          ))}
        </ol>
      </div>
      <form className="chat-composer" onSubmit={submit}>
        <div className="chat-targets">
          <label>Wyślij do
            <select value={mode} disabled={sending} onChange={event => {
              setMode(event.target.value as Mode)
              setTarget('')
              setFeedback(null)
            }}>
              {Object.entries(modeLabels).map(([id, label]) => <option value={id} key={id}>{label}</option>)}
            </select>
          </label>
          {mode !== 'all' && (
            <label>{mode === 'person' ? 'Odbiorca' : 'Grupa'}
              <select value={selected ? target : ''} disabled={sending || !options?.length} onChange={event => setTarget(event.target.value)}>
                <option value="">{!directory ? 'Odbiorcy są niedostępni' : options?.length ? 'Wybierz' : mode === 'group' ? 'Brak grup' : 'Brak odbiorców'}</option>
                {options?.map(option => <option value={option.id} key={option.id}>{option.label}</option>)}
              </select>
            </label>
          )}
        </div>
        <label>Wiadomość
          <textarea rows={3} value={text} readOnly={sending} onChange={event => setText(event.target.value)}
            aria-describedby="chat-length" />
        </label>
        <div className="chat-composer-footer">
          <span id="chat-length">{content.length} / 1000 znaków</span>
          <button className="chat-primary" disabled={status !== 'connected' || sending}>{sending ? 'Wysyłanie…' : 'Wyślij'}</button>
        </div>
        {feedback && <p className={feedback.error ? 'chat-error' : 'chat-confirmation'} role={feedback.error ? 'alert' : 'status'}>{feedback.text}</p>}
      </form>
    </section>
  )
}

export default function ChatApp() {
  const [session, setSession] = useState<ChatSession | null>(null)
  const [notice, setNotice] = useState('')
  const expire = useCallback(() => {
    setSession(null)
    setNotice(expiredNotice)
  }, [])
  const logout = useCallback(() => {
    setSession(null)
    setNotice('')
  }, [])

  useEffect(() => {
    // Widok logowania musi być gotowy przed zamrożeniem dokumentu w pamięci historii.
    const leave = () => flushSync(logout)
    window.addEventListener('pagehide', leave)
    return () => window.removeEventListener('pagehide', leave)
  }, [logout])

  return (
    <main className="chat-page">
      <nav className="chat-nav" aria-label="WebStore"><a href="/">WebStore<span>.</span></a></nav>
      <h1>Czat WebStore</h1>
      {session
        ? <Conversation session={session} onExpired={expire} onLogout={logout} />
        : <ChatLogin onLogin={setSession} notice={notice} />}
    </main>
  )
}
