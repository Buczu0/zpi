import { isLosslessNumber, parse, stringify } from 'lossless-json'

export type RequestOptions = {
  method?: 'GET' | 'POST' | 'PUT' | 'DELETE'
  data?: unknown
  signal?: AbortSignal
}

export type ApiRequest = <T>(path: string, options?: RequestOptions) => Promise<T>

export class ApiError extends Error {
  constructor(readonly status: number, message: string) { super(message) }
}

type Problem = { title?: string; detail?: string; errors?: Record<string, string[]> }
const preciseFields = new Set(['trackingNumber', 'price', 'unitPrice', 'totalAmount'])

export async function send<T>(path: string, options: RequestOptions = {}, token?: string): Promise<T> {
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
    const fallback = response.status === 403 ? 'To konto nie ma dostępu do tej funkcji.'
      : response.status === 404 ? 'Nie znaleziono wskazanego rekordu.'
        : 'Nie udało się wykonać żądania. Spróbuj ponownie.'
    throw new ApiError(response.status, problem.detail ?? (details || problem.title || fallback))
  }
  const payload = await response.text()
  if (!payload) return undefined as T
  return parse(payload, (key, value) => {
    if (!isLosslessNumber(value)) return value
    return preciseFields.has(key) ? value.value : Number(value.value)
  }) as T
}

export function errorText(error: unknown) {
  return error instanceof TypeError ? 'Brak połączenia z serwerem. Spróbuj ponownie.'
    : error instanceof Error ? error.message : 'Nie udało się wykonać operacji.'
}
