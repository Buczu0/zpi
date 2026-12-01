import { useEffect, useState } from 'react'
import { errorText } from './api'

export type LoadState<T> = { state: 'loading' } | { state: 'error'; message: string } | { state: 'ready'; data: T }

export function useData<T>(load: (signal: AbortSignal) => Promise<T>) {
  const [revision, setRevision] = useState(0)
  const [result, setResult] = useState<LoadState<T>>({ state: 'loading' })
  useEffect(() => {
    const controller = new AbortController()
    setResult({ state: 'loading' })
    load(controller.signal).then(
      data => { if (!controller.signal.aborted) setResult({ state: 'ready', data }) },
      error => { if (!controller.signal.aborted) setResult({ state: 'error', message: errorText(error) }) },
    )
    return () => controller.abort()
  }, [load, revision])
  return { result, retry: () => setRevision(value => value + 1) }
}
