import { useCallback } from 'react'
import { Link, useLocation, useParams } from 'react-router'
import { useLoad } from '../lab4/api'
import type { ApiRequest } from '../lab4/api'
import type { Invoice, Order } from '../lab4/models'
import { LoadError } from './Catalog'
import { customerOrdersPath, localDate, pln, statusLabels } from './data'

export function CustomerOrders() {
  const { result, retry } = useLoad(useCallback((api: ApiRequest, signal: AbortSignal) =>
    api<Order[]>(customerOrdersPath, { signal }), []))
  return <main className="content">
    <div className="page-heading"><h1>Moje zamówienia</h1><p>Historia zakupów i stan dostawy.</p></div>
    {result.state === 'loading' && <p role="status">Wczytywanie zamówień…</p>}
    {result.state === 'error' && <LoadError message={result.message} retry={retry} />}
    {result.state === 'ready' && (result.data.length === 0
      ? <div className="shop-empty"><h2>Brak zamówień</h2><Link to="/katalog" className="button">Przeglądaj katalog</Link></div>
      : <ul className="order-list">{result.data.map(order => <li key={order.id}>
        <Link to={'/konto/zamowienia/' + order.id}><strong>Zamówienie #{order.id}</strong><span>{localDate(order.orderDate)}</span></Link>
        {order.status && <span className="status-badge" data-status={order.status}>{statusLabels[order.status]}</span>}
        <strong>{pln(order.totalAmount)}</strong>
      </li>)}</ul>)}
  </main>
}

export function CustomerOrder() {
  const id = useParams().id
  const location = useLocation()
  const { result, retry } = useLoad(useCallback((api: ApiRequest, signal: AbortSignal) =>
    api<Order>(customerOrdersPath + '/' + id, { signal }), [id]))
  return <main className="content">
    <Link className="back-link" to="/konto/zamowienia">← Moje zamówienia</Link>
    <div className="page-heading"><h1>Zamówienie #{id}</h1></div>
    {result.state === 'loading' && <p role="status">Wczytywanie zamówienia…</p>}
    {result.state === 'error' && <LoadError message={result.message} retry={retry} />}
    {result.state === 'ready' && <>
      {location.state?.placed && <p role="status" className="notice-info">Zamówienie zostało złożone.</p>}
      <OrderSummary order={result.data} />
    </>}
  </main>
}

function OrderSummary({ order }: { order: Order }) {
  return <div className="shop-columns">
    <section className="form-card">
      <h2>Produkty</h2>
      <ul className="simple-list">{order.items.map(item => <li key={item.productId}>
        <span>{item.quantity} × {item.productName ?? 'Produkt #' + item.productId}</span><strong>{pln(item.unitPrice)} / szt.</strong>
      </li>)}</ul>
      {order.invoiceId && <Link to={'/konto/faktury/' + order.invoiceId}>Otwórz fakturę</Link>}
    </section>
    <aside className="summary-card">
      <h2>Szczegóły</h2>
      {order.status && <div><span>Status</span><span className="status-badge" data-status={order.status}>{statusLabels[order.status]}</span></div>}
      <div><span>Złożono</span><strong>{localDate(order.orderDate)}</strong></div>
      <div><span>Planowana dostawa</span><strong>{localDate(order.deliveryDate)}</strong></div>
      {order.trackingNumber !== '0' && <div><span>Numer śledzenia</span><strong>{order.trackingNumber}</strong></div>}
      {order.delivery && <>
        <div><span>Dostawa</span><strong>Kurier · {pln(0n)}</strong></div>
        <div><span>Płatność</span><strong>Przy odbiorze</strong></div>
        <p>{order.delivery.street} {order.delivery.buildingNumber}{order.delivery.apartmentNumber && '/' + order.delivery.apartmentNumber},
          {' '}{order.delivery.postalCode} {order.delivery.city}</p>
      </>}
      <div className="summary-total"><span>Razem</span><strong>{pln(order.totalAmount)}</strong></div>
    </aside>
  </div>
}

export function CustomerInvoice() {
  const id = useParams().id
  const { result, retry } = useLoad(useCallback((api: ApiRequest, signal: AbortSignal) =>
    api<Invoice>(customerOrdersPath + '/invoices/' + id, { signal }), [id]))
  return <main className="content">
    <Link className="back-link" to="/konto/zamowienia">← Moje zamówienia</Link>
    {result.state === 'loading' && <p role="status">Wczytywanie faktury…</p>}
    {result.state === 'error' && <LoadError message={result.message} retry={retry} />}
    {result.state === 'ready' && <section className="summary-card">
      <h1>Faktura {result.data.number}</h1>
      <div><span>Wystawiono</span><strong>{localDate(result.data.issueDate)}</strong></div>
      {result.data.isArchived && <p className="notice-info">Faktura zarchiwizowana</p>}
      <div><span>Kwota</span><strong>{pln(result.data.totalAmount)}</strong></div>
      <ul className="simple-list">{result.data.orderIds.map(order => <li key={order}>
        <Link to={'/konto/zamowienia/' + order}>Zamówienie #{order}</Link></li>)}</ul>
    </section>}
  </main>
}
