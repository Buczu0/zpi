import { HttpError, HubConnection, HubConnectionBuilder, HubConnectionState, LogLevel } from '@microsoft/signalr'
import { useEffect, useRef, useState } from 'react'

export type ChatSession = { token: string; expires: number }
export type Person = { id: number; firstName: string; lastName: string }
type Directory = { me: Person; people: Person[]; groups: { id: number; name: string }[] }
export type Mode = 'all' | 'person' | 'group'
type Message = { id: string; author: Person; text: string; mode: Mode }
type Status = 'connecting' | 'connected' | 'reconnecting' | 'disconnected'

export const expiredNotice = 'Sesja czatu wygasła. Zaloguj się ponownie.'

export function useChatConnection(session: ChatSession, onExpired: () => void) {
  const [status, setStatus] = useState<Status>('connecting')
  const [messages, setMessages] = useState<Message[]>([])
  const [directory, setDirectory] = useState<Directory | null>(null)
  const [directoryError, setDirectoryError] = useState('')
  const [revision, setRevision] = useState(0)
  const activeConnection = useRef<HubConnection | null>(null)

  useEffect(() => {
    let disposed = false
    let directoryRequest: AbortController | undefined
    let expiryTimer: number
    const connection = new HubConnectionBuilder()
      .withUrl('/chatHub', { accessTokenFactory: () => session.token, withCredentials: false })
      .configureLogging(LogLevel.None)
      .withAutomaticReconnect()
      .build()

    function checkExpiry() {
      if (disposed) return
      window.clearTimeout(expiryTimer)
      const remaining = session.expires - Date.now()
      if (remaining <= 0) onExpired()
      else expiryTimer = window.setTimeout(checkExpiry, Math.min(remaining, 2_147_483_647))
    }

    async function loadDirectory() {
      directoryRequest?.abort()
      const request = new AbortController()
      directoryRequest = request
      setDirectoryError('')
      try {
        const response = await fetch('/api/chat/recipients', {
          headers: { Authorization: 'Bearer ' + session.token, Accept: 'application/json' },
          credentials: 'omit',
          cache: 'no-store',
          signal: request.signal,
        })
        if (disposed || request.signal.aborted) return
        if (response.status === 401) { onExpired(); return }
        if (!response.ok) throw new Error()
        const data: Directory = await response.json()
        if (!disposed && !request.signal.aborted) setDirectory(data)
      } catch {
        if (!disposed && !request.signal.aborted) {
          setDirectory(null)
          setDirectoryError('Nie udało się pobrać odbiorców. Spróbuj połączyć się ponownie.')
        }
      }
    }

    function connected() {
      if (disposed) return
      setStatus('connected')
      void loadDirectory()
    }

    function receive(message: Message) {
      if (!disposed && Date.now() < session.expires) setMessages(current => [...current, message])
    }

    function dispose() {
      if (disposed) return
      disposed = true
      activeConnection.current = null
      directoryRequest?.abort()
      window.clearTimeout(expiryTimer)
      window.removeEventListener('pagehide', dispose)
      document.removeEventListener('visibilitychange', checkExpiry)
      connection.off('ReceiveMessage', receive)
      void connection.stop().catch(() => undefined)
    }

    activeConnection.current = connection
    setStatus('connecting')
    setDirectory(null)
    setDirectoryError('')
    connection.on('ReceiveMessage', receive)
    connection.onreconnecting(() => {
      if (disposed) return
      directoryRequest?.abort()
      setDirectory(null)
      setStatus('reconnecting')
      checkExpiry()
    })
    connection.onreconnected(connected)
    connection.onclose(() => {
      if (disposed) return
      directoryRequest?.abort()
      setStatus('disconnected')
      checkExpiry()
    })
    checkExpiry()
    window.addEventListener('pagehide', dispose)
    document.addEventListener('visibilitychange', checkExpiry)
    void connection.start().then(connected, error => {
      if (disposed) return
      if (error instanceof HttpError && error.statusCode === 401) onExpired()
      else setStatus('disconnected')
    })

    return dispose
  }, [session, onExpired, revision])

  async function send(mode: Mode, target: number | null, text: string): Promise<string | null> {
    const connection = activeConnection.current
    if (session.expires <= Date.now()) { onExpired(); return expiredNotice }
    if (connection?.state !== HubConnectionState.Connected) return 'Poczekaj na połączenie z czatem.'
    try {
      return await connection.invoke<string | null>('SendMessage', mode, target, text)
    } catch {
      return 'Nie udało się wysłać wiadomości. Sprawdź połączenie i spróbuj ponownie.'
    }
  }

  return { status, messages, directory, directoryError, send, reconnect: () => setRevision(value => value + 1) }
}
