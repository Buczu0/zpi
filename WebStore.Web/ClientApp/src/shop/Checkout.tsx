import { useCallback, useEffect, useRef, useState } from 'react'
import type { FormEvent } from 'react'
import { Link, useNavigate } from 'react-router'
import { LosslessNumber } from 'lossless-json'
import { readCheckoutKey, startCheckout, useCart } from '../app/cart'
import { useSession } from '../app/session'
import { ApiError, errorText, send } from '../app/api'
import { useData } from '../app/useData'
import type { Order } from '../lab4/models'
import { LoadError, ProductImage } from './Catalog'
import { catalogPath, cents, customerOrdersPath, estimatedDelivery, pln } from './data'
import type { CatalogProduct } from './data'

type Line = { id: number; quantity: number; product: CatalogProduct | null | undefined }
function useBasket() {
  const { quantities } = useCart()
  const key = Object.keys(quantities).join(',')
  const load = useCallback(async (signal: AbortSignal) => {
    if (!key) return new Map<number, CatalogProduct | null>()
    return new Map(await Promise.all(key.split(',').map(async value => {
      const id = Number(value)
      try { return [id, await send<CatalogProduct>(catalogPath + '/' + id, { signal })] as const }
      catch (error) {
        if (error instanceof ApiError && error.status === 404) return [id, null] as const
        throw error
      }
    })))
  }, [key])
  const { result, retry } = useData(load)
  const lines: Line[] = Object.entries(quantities).map(([id, quantity]) => ({
    id: Number(id), quantity, product: result.state === 'ready' ? result.data.get(Number(id)) : undefined,
  }))
  const total = lines.reduce((sum, line) => sum + (line.product ? cents(line.product.price) * BigInt(line.quantity) : 0n), 0n)
  const valid = lines.length > 0 && lines.every(line => line.product && line.quantity <= line.product.quantity)
  return { result, retry, lines, total, valid }
}

function EmptyCart() {
  return <div className="shop-empty">
    <h2>Koszyk jest pusty</h2><Link to="/katalog" className="button">Przejdź do katalogu</Link>
  </div>
}

export function CartPage() {
  const { lines, total, valid, result, retry } = useBasket()
  const { setQuantity } = useCart()
  return <main className="content">
    <div className="page-heading"><h1>Koszyk</h1><p>Sprawdź ilości przed przejściem do zamówienia.</p></div>
    {!valid && readCheckoutKey() && <p><Link className="button secondary" to="/kasa">Sprawdź poprzednie zamówienie</Link></p>}
    {lines.length === 0 ? <EmptyCart />
      : result.state === 'loading' ? <p role="status">Sprawdzanie koszyka…</p>
      : result.state === 'error' ? <LoadError message={result.message} retry={retry} />
      : <div className="shop-columns">
        <div className="basket-list">{lines.map(({ id, quantity, product }) => <article className="basket-line" key={id}>
          {product && <div className="basket-media"><ProductImage product={product} /></div>}
          <div className="basket-name">
            <h2>{product ? <Link to={'/katalog/' + id}>{product.name}</Link> : 'Produkt #' + id}</h2>
            {product && <span className="muted">{pln(product.price)} / szt.</span>}
            {!product || product.quantity === 0 ? <p className="notice-error">Produkt jest już niedostępny.</p>
              : quantity > product.quantity ? <p className="notice-error">Dostępnych sztuk: {product.quantity}. Zmień ilość.</p> : null}
          </div>
          {product && product.quantity > 0 && <label className="basket-quantity">Ilość
            <input type="number" min={1} max={product.quantity} step={1} value={quantity}
              aria-label={'Ilość: ' + product.name} onChange={event => {
                const value = event.target.valueAsNumber
                if (Number.isInteger(value) && value > 0 && value <= 2_147_483_647) setQuantity(id, value)
              }} />
          </label>}
          <div className="basket-actions">
            {product && <strong>{pln(cents(product.price) * BigInt(quantity))}</strong>}
            <button type="button" className="text-button" onClick={() => setQuantity(id, 0)}
              aria-label={'Usuń z koszyka: ' + (product?.name ?? id)}>Usuń</button>
          </div>
        </article>)}</div>
        <aside className="summary-card">
          <h2>Podsumowanie</h2>
          <div><span>Produkty</span><strong>{pln(total)}</strong></div>
          <div><span>Dostawa</span><span>{pln(0n)}</span></div>
          <div className="summary-total"><span>Razem</span><strong>{pln(total)}</strong></div>
          {valid ? <Link className="button" to="/kasa">Przejdź do zamówienia</Link>
            : <p className="muted">Popraw niedostępne pozycje, aby kontynuować.</p>}
          <Link to="/katalog">Wróć do katalogu</Link>
        </aside>
      </div>}
  </main>
}

export function CheckoutPage() {
  const { lines, valid, total, result, retry } = useBasket()
  const { clear } = useCart()
  const { request } = useSession()
  const navigate = useNavigate()
  const [previousKey] = useState(readCheckoutKey)
  const saving = useRef<AbortController | null>(null)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')

  const findOrder = useCallback(async (key: string, signal: AbortSignal) => {
    try { return await request<Order>(customerOrdersPath + '/checkout/' + key, { signal }) }
    catch (failure) {
      if (failure instanceof ApiError && failure.status === 404) return null
      throw failure
    }
  }, [request])
  const checkPrevious = useCallback((signal: AbortSignal) =>
    previousKey ? findOrder(previousKey, signal) : Promise.resolve(null), [findOrder, previousKey])
  const recovery = useData(checkPrevious)
  const complete = useCallback((order: Order) => {
    clear()
    void navigate('/konto/zamowienia/' + order.id, { replace: true, state: { placed: true } })
  }, [clear, navigate])

  useEffect(() => {
    if (recovery.result.state === 'ready' && recovery.result.data) complete(recovery.result.data)
  }, [recovery.result, complete])
  useEffect(() => () => saving.current?.abort(), [])

  async function place(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    if (saving.current || !valid) return
    const form = new FormData(event.currentTarget)
    const field = (name: string) => String(form.get(name) ?? '').trim()
    const address = {
      street: field('street'), buildingNumber: field('buildingNumber'), apartmentNumber: field('apartmentNumber') || null,
      postalCode: field('postalCode'), city: field('city'),
    }
    const items = lines.map(line => ({
      productId: line.id, quantity: line.quantity, expectedUnitPrice: new LosslessNumber(line.product!.price),
    }))
    const checkoutKey = startCheckout()
    const operation = new AbortController()
    saving.current = operation
    setBusy(true)
    setError('')
    try {
      const order = await request<Order>(customerOrdersPath, {
        method: 'POST', data: { checkoutKey, address, items }, signal: operation.signal,
      })
      if (!operation.signal.aborted) complete(order)
    } catch (failure) {
      if (operation.signal.aborted) return
      if (failure instanceof ApiError && failure.status === 409) {
        const order = await findOrder(checkoutKey, operation.signal).catch(() => null)
        if (operation.signal.aborted) return
        if (order) { complete(order); return }
        retry()
      }
      setError(errorText(failure))
    } finally {
      saving.current = null
      if (!operation.signal.aborted) setBusy(false)
    }
  }

  if (previousKey && (recovery.result.state !== 'ready' || recovery.result.data)) return <main className="content">
    <Link className="back-link" to="/koszyk">← Koszyk</Link>
    <div className="page-heading"><h1>Sprawdzanie zamówienia</h1></div>
    {recovery.result.state === 'error'
      ? <LoadError message={recovery.result.message} retry={recovery.retry} />
      : <p role="status">Sprawdzamy wynik poprzedniego zatwierdzenia.</p>}
  </main>

  return <main className="content">
    <Link className="back-link" to="/koszyk">← Koszyk</Link>
    <div className="page-heading"><h1>Złóż zamówienie</h1><p>Podaj adres dostawy i sprawdź podsumowanie.</p></div>
    {error && <p role="alert" className="notice-error">{error}</p>}
    {lines.length === 0 ? <EmptyCart /> : <div className="shop-columns">
      <form className="shop-form form-card" onSubmit={place}>
        <h2>Adres dostawy</h2>
        <label>Ulica<input name="street" maxLength={120} required autoComplete="address-line1" /></label>
        <div className="fields-pair">
          <label>Numer budynku<input name="buildingNumber" maxLength={20} required /></label>
          <label>Numer lokalu<input name="apartmentNumber" maxLength={20} /></label>
        </div>
        <div className="fields-pair">
          <label>Kod pocztowy<input name="postalCode" required pattern="[0-9]{2}-[0-9]{3}" placeholder="00-000" autoComplete="postal-code" /></label>
          <label>Miejscowość<input name="city" maxLength={100} required autoComplete="address-level2" /></label>
        </div>
        <div className="notice-info">Kraj dostawy: Polska</div>
        <button className="button" disabled={busy || !valid}>{busy ? 'Zapisywanie…' : 'Zamawiam z obowiązkiem zapłaty'}</button>
      </form>
      <aside className="summary-card">
        <h2>Twoje zamówienie</h2>
        {result.state === 'loading' && <p role="status">Sprawdzanie cen i zapasu…</p>}
        {result.state === 'error' && <LoadError message={result.message} retry={retry} />}
        {result.state === 'ready' && <>
          {lines.map(line => <div key={line.id}><span>{line.quantity} × {line.product?.name ?? 'Produkt niedostępny'}</span>
            <strong>{line.product ? pln(cents(line.product.price) * BigInt(line.quantity)) : '—'}</strong></div>)}
          {!valid && <Link to="/koszyk">Popraw pozycje w koszyku</Link>}
        </>}
        <div><span>Kurier</span><strong>{pln(0n)}</strong></div>
        <div><span>Orientacyjnie</span><strong>{estimatedDelivery()}</strong></div>
        <div><span>Płatność</span><strong>Przy odbiorze</strong></div>
        <div className="summary-total"><span>Razem</span><strong>{pln(total)}</strong></div>
      </aside>
    </div>}
  </main>
}
