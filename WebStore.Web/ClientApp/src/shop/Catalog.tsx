import { useCallback, useState } from 'react'
import type { FormEvent } from 'react'
import { Link, useParams, useSearchParams } from 'react-router'
import { send, ApiError } from '../app/api'
import { useData } from '../app/useData'
import { useCart } from '../app/cart'
import { catalogPath, pln } from './data'
import type { CatalogPage, CatalogProduct } from './data'
import lake from '../lab3/photos/morskie-oko.jpg'
import valley from '../lab3/photos/przedni-staw.jpg'

export function LoadError({ message, retry }: { message: string; retry: () => void }) {
  return <div className="shop-empty">
    <p role="alert" className="notice-error">{message}</p>
    <button type="button" className="button secondary" onClick={retry}>Ponów odczyt</button>
  </div>
}

export function ProductImage({ product }: { product: CatalogProduct }) {
  const [failed, setFailed] = useState(false)
  return failed ? <div className="product-placeholder">Brak zdjęcia</div>
    : <img src={catalogPath + '/' + product.id + '/image'} alt={product.name} loading="lazy" onError={() => setFailed(true)} />
}

function AddProduct({ product, label = 'Dodaj do koszyka' }: { product: CatalogProduct; label?: string }) {
  const { add, quantities } = useCart()
  const [added, setAdded] = useState(false)
  const full = (quantities[product.id] ?? 0) >= product.quantity
  return <>
    <button className="button" type="button" disabled={full} onClick={() => {
      add(product.id, 1, product.quantity)
      setAdded(true)
    }}>{product.quantity === 0 ? 'Niedostępny' : full ? 'Cały dostępny zapas w koszyku' : label}</button>
    {added && <small role="status" className="muted">Dodano do koszyka.</small>}
  </>
}

function ProductCard({ product }: { product: CatalogProduct }) {
  return <article className="product-card">
    <Link to={'/katalog/' + product.id} className="product-media" aria-label={'Zobacz ' + product.name}>
      <ProductImage product={product} />
    </Link>
    <div className="product-card-body">
      <p className="product-category">{product.category}</p>
      <h3><Link to={'/katalog/' + product.id}>{product.name}</Link></h3>
      <div className="product-price"><strong>{pln(product.price)}</strong>
        <span className={product.quantity ? 'availability' : 'muted'}>{product.quantity ? 'Dostępny' : 'Niedostępny'}</span></div>
      <AddProduct product={product} />
    </div>
  </article>
}

export function HomePage() {
  const { result } = useData(useCallback((signal: AbortSignal) => send<CatalogPage>(catalogPath, { signal }), []))
  return <main className="content home-page">
    <section className="shop-hero" aria-labelledby="shop-headline">
      <div className="hero-copy">
        <h1 id="shop-headline">Znajdź coś dla siebie.</h1>
        <p>Przejrzyj katalog, sprawdź dostępność i zamów z dostawą do domu.</p>
        <Link to="/katalog" className="button">Przeglądaj katalog <span aria-hidden="true">↗</span></Link>
      </div>
      <figure className="hero-photo">
        <img src={lake} alt="Morskie Oko u stóp Tatr" />
        <img src={valley} alt="" className="hero-photo-inset" />
      </figure>
    </section>
    <div className="shop-benefits">
      <span>Bezpłatna dostawa w Polsce</span>
      <span>Płatność przy odbiorze</span>
      <Link to="/chat">Czat WebStore →</Link>
    </div>
    {result.state === 'ready' && result.data.products.length > 0 && <section aria-labelledby="featured-products">
      <div className="section-title"><h2 id="featured-products">Produkty</h2><Link to="/katalog">Zobacz cały katalog →</Link></div>
      <div className="product-grid">{result.data.products.slice(0, 3).map(product => <ProductCard key={product.id} product={product} />)}</div>
    </section>}
  </main>
}

export function Catalog() {
  const [params, setParams] = useSearchParams()
  const query = params.toString()
  const search = params.get('search') ?? ''
  const category = params.get('category') ?? ''
  const page = Math.max(1, Number(params.get('page')) || 1)
  const { result, retry } = useData(useCallback((signal: AbortSignal) =>
    send<CatalogPage>(catalogPath + '?' + query, { signal }), [query]))

  function searchCatalog(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const values = new FormData(event.currentTarget)
    const next = new URLSearchParams()
    const term = String(values.get('search') ?? '').trim()
    const filter = String(values.get('category') ?? '')
    if (term) next.set('search', term)
    if (filter) next.set('category', filter)
    setParams(next)
  }
  function goTo(nextPage: number) {
    const next = new URLSearchParams(params)
    next.set('page', String(nextPage))
    setParams(next)
  }

  return <main className="content">
    <div className="page-heading"><h1>Katalog</h1><p>Wyszukaj produkt lub wybierz kategorię.</p></div>
    {result.state === 'error' ? <LoadError message={result.message} retry={retry} />
      : result.state === 'loading' ? <p role="status">Wczytywanie katalogu…</p>
      : <>
        <form className="catalog-filters" key={search + ':' + category} onSubmit={searchCatalog}>
          <label>Szukaj po nazwie<input type="search" name="search" maxLength={100} defaultValue={search} /></label>
          <label>Kategoria<select name="category" defaultValue={category}>
            <option value="">Wszystkie kategorie</option>
            {result.data.categories.map(item => <option key={item.id} value={item.id}>{item.name}</option>)}
          </select></label>
          <button className="button">Szukaj</button>
          {query && <Link to="/katalog">Wyczyść filtry</Link>}
        </form>
        <p className="muted small" role="status">Liczba wyników: {result.data.total}</p>
        {result.data.products.length === 0
          ? <div className="shop-empty"><h2>Brak produktów</h2><Link to="/katalog">Wyczyść filtry</Link></div>
          : <div className="product-grid">{result.data.products.map(product => <ProductCard key={product.id} product={product} />)}</div>}
        {(page > 1 || result.data.total > result.data.pageSize) && <div className="pagination">
          <button className="button secondary" disabled={page <= 1} onClick={() => goTo(page - 1)}>Poprzednia</button>
          <span>Strona {page}</span>
          <button className="button secondary" disabled={page * result.data.pageSize >= result.data.total}
            onClick={() => goTo(page + 1)}>Następna</button>
        </div>}
      </>}
  </main>
}

export function ProductDetails() {
  const { id } = useParams()
  const { result, retry } = useData(useCallback(async (signal: AbortSignal) => {
    try { return await send<CatalogProduct>(catalogPath + '/' + id, { signal }) }
    catch (error) { if (error instanceof ApiError && error.status === 404) return null; throw error }
  }, [id]))
  return <main className="content">
    <Link className="back-link" to="/katalog">← Katalog</Link>
    {result.state === 'loading' ? <p role="status">Wczytywanie produktu…</p>
      : result.state === 'error' ? <LoadError message={result.message} retry={retry} />
      : !result.data ? <div className="shop-empty"><h1>Nie znaleziono produktu</h1></div>
      : <section className="product-details" key={result.data.id}>
        <div className="product-media"><ProductImage product={result.data} /></div>
        <div className="product-description">
          <p className="product-category">{result.data.category}</p>
          <h1>{result.data.name}</h1>
          <p>{result.data.description}</p>
          <strong className="detail-price">{pln(result.data.price)}</strong>
          <p className="muted">{result.data.quantity ? 'Dostępne sztuki: ' + result.data.quantity : 'Produkt niedostępny'}</p>
          <AddProduct product={result.data} />
        </div>
      </section>}
  </main>
}
