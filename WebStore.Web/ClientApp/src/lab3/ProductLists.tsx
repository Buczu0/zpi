import { Component, useState } from 'react'
import type { FormEvent } from 'react'

type Product = { id: number; name: string; type: string; price: number }
type Draft = Record<keyof Product, string>
type AddProduct = (draft: Draft) => string | null
type FormState = { draft: Draft; error: string | null }
type ListState = { title: string; products: Product[] }

const initialProducts: readonly Product[] = [
  { id: 1, name: 'DELL', type: 'Komputery', price: 4000 },
  { id: 2, name: 'Logitech 2000', type: 'Myszy', price: 30 },
]

const emptyForm = (): FormState => ({ draft: { id: '', name: '', type: '', price: '' }, error: null })

function readProduct(draft: Draft, products: Product[]): { product: Product } | { error: string } {
  const idText = draft.id.trim()
  const id = Number(idText)
  if (!/^\+?\d+$/.test(idText) || !Number.isSafeInteger(id) || id <= 0) {
    return { error: 'Podaj dodatni, całkowity identyfikator.' }
  }
  if (products.some(product => product.id === id)) {
    return { error: 'Produkt o tym identyfikatorze już istnieje.' }
  }
  const name = draft.name.trim()
  const type = draft.type.trim()
  if (!name || !type) return { error: 'Uzupełnij nazwę i typ produktu.' }

  const priceText = draft.price.trim().replace(',', '.')
  const priceParts = /^(?<sign>[+-]?)(?<mantissa>\d+(?:\.\d*)?|\.\d+)(?:e[+-]?\d+)?$/i.exec(priceText)?.groups
  // Liczba ujemna z niezerową mantysą może zostać zaokrąglona do -0.
  const isNegative = priceParts?.sign === '-' && /[1-9]/.test(priceParts.mantissa)
  const price = Number(priceText)
  if (!priceParts || !Number.isFinite(price) || isNegative) {
    return { error: 'Podaj cenę jako skończoną liczbę większą lub równą 0.' }
  }
  return { product: { id, name, type, price } }
}

const fields = [
  { name: 'id', label: 'Identyfikator', inputMode: 'numeric' },
  { name: 'name', label: 'Nazwa produktu', inputMode: 'text' },
  { name: 'type', label: 'Typ produktu', inputMode: 'text' },
  { name: 'price', label: 'Cena', inputMode: 'decimal' },
] as const

function ProductFields({ draft, error, change, submit }: FormState & {
  change: (name: keyof Draft, value: string) => void
  submit: (event: FormEvent<HTMLFormElement>) => void
}) {
  return (
    <form className="lab-product-form" aria-label="Dodaj produkt" onSubmit={submit} noValidate>
      <h3>Dodaj produkt</h3>
      <div className="lab-fields">
        {fields.map(field => (
          <label key={field.name}>
            <span>{field.label}</span>
            <input name={field.name} inputMode={field.inputMode} value={draft[field.name]}
              onChange={event => change(field.name, event.currentTarget.value)} required />
          </label>
        ))}
      </div>
      {error && <p className="lab-error" role="alert">{error}</p>}
      <button className="lab-button" type="submit">Dodaj produkt</button>
    </form>
  )
}

class ClassProductForm extends Component<{ onAdd: AddProduct }, FormState> {
  state = emptyForm()

  change = (name: keyof Draft, value: string) => {
    this.setState(({ draft }) => ({ draft: { ...draft, [name]: value }, error: null }))
  }

  submit = (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    const error = this.props.onAdd(this.state.draft)
    this.setState(error ? { ...this.state, error } : emptyForm())
  }

  render() {
    return <ProductFields {...this.state} change={this.change} submit={this.submit} />
  }
}

function FunctionalProductForm({ onAdd }: { onAdd: AddProduct }) {
  const [form, setForm] = useState(emptyForm)

  function change(name: keyof Draft, value: string) {
    setForm(({ draft }) => ({ draft: { ...draft, [name]: value }, error: null }))
  }

  function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const error = onAdd(form.draft)
    setForm(error ? { ...form, error } : emptyForm())
  }

  return <ProductFields {...form} change={change} submit={submit} />
}

function ProductFacts({ id, name, type, price }: Product) {
  return (
    <article className="lab-product">
      <h4>{name}</h4>
      <dl>
        <div><dt>Identyfikator</dt><dd>{id}</dd></div>
        <div><dt>Typ</dt><dd>{type}</dd></div>
        <div><dt>Cena</dt><dd>{String(price).replace('.', ',')}</dd></div>
      </dl>
    </article>
  )
}

class ClassProductListItem extends Component<Product> {
  render() { return <ProductFacts {...this.props} /> }
}

function FunctionalProductListItem(product: Product) {
  return <ProductFacts {...product} />
}

function ListName({ title, change }: { title: string; change: (name: string) => void }) {
  return (
    <label className="lab-list-name">
      <span>Nazwa listy</span>
      <input value={title} onChange={event => change(event.currentTarget.value)} placeholder="np. Sprzęt do pracowni" />
    </label>
  )
}

class ClassProductList extends Component<{ initial: readonly Product[] }, ListState> {
  state: ListState = { title: '', products: [...this.props.initial] }

  add: AddProduct = draft => {
    const result = readProduct(draft, this.state.products)
    if ('error' in result) return result.error
    this.setState(({ products }) => ({ products: [...products, result.product] }))
    return null
  }

  render() {
    const { title, products } = this.state
    return (
      <div className="lab-product-list">
        <ListName title={title} change={title => this.setState({ title })} />
        {title ? (
          <div className="lab-list-results">
            <h3>{title}</h3>
            <div className="lab-product-grid">
              {products.map(product => <ClassProductListItem key={product.id} {...product} />)}
            </div>
          </div>
        ) : <p className="lab-empty">Nadaj liście nazwę, aby zobaczyć produkty.</p>}
        <ClassProductForm onAdd={this.add} />
      </div>
    )
  }
}

function FunctionalProductList({ initial }: { initial: readonly Product[] }) {
  const [title, setTitle] = useState('')
  const [products, setProducts] = useState(() => [...initial])

  const add: AddProduct = draft => {
    const result = readProduct(draft, products)
    if ('error' in result) return result.error
    setProducts(current => [...current, result.product])
    return null
  }

  return (
    <div className="lab-product-list">
      <ListName title={title} change={setTitle} />
      {title ? (
        <div className="lab-list-results">
          <h3>{title}</h3>
          <div className="lab-product-grid">
            {products.map(product => <FunctionalProductListItem key={product.id} {...product} />)}
          </div>
        </div>
      ) : <p className="lab-empty">Nadaj liście nazwę, aby zobaczyć produkty.</p>}
      <FunctionalProductForm onAdd={add} />
    </div>
  )
}

export function ProductLists() {
  const [variant, setVariant] = useState<'class' | 'function'>('class')

  return (
    <>
      <div className="lab-switch" role="group" aria-label="Wariant listy">
        <button type="button" aria-pressed={variant === 'class'} onClick={() => setVariant('class')}>Klasowy</button>
        <button type="button" aria-pressed={variant === 'function'} onClick={() => setVariant('function')}>Funkcyjny</button>
      </div>
      <div hidden={variant !== 'class'}><ClassProductList initial={initialProducts} /></div>
      <div hidden={variant !== 'function'}><FunctionalProductList initial={initialProducts} /></div>
    </>
  )
}
