import { useRef, useState } from 'react'
import type { FormEvent, ReactNode } from 'react'
import { Alert, Button, Checkbox, FormControlLabel, FormGroup, MenuItem, Stack, TextField, Typography } from '@mui/material'
import { LosslessNumber } from 'lossless-json'
import { errorText } from './api'
import type { Address, Invoice, Lookups, Option, Order, Product, Store } from './models'
import { labelOf, utcDisplay, utcDraft, utcValue } from './models'

type Save = (data: object) => Promise<void>
type FormProps<T> = { record?: T; save: Save; back: () => void }

function EditorForm({ children, serialize, save, back }: {
  children: ReactNode; serialize: () => object | Promise<object>; save: Save; back: () => void
}) {
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)
  const submitting = useRef(false)
  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    if (submitting.current) return
    submitting.current = true
    setBusy(true)
    setError('')
    try { await save(await serialize()) }
    catch (failure) { setError(errorText(failure)) }
    finally { submitting.current = false; setBusy(false) }
  }

  return <form className="l4-editor" onSubmit={submit}>
    {error && <Alert severity="error">{error}</Alert>}
    <div className="l4-fields">{children}</div>
    <Stack direction="row" spacing={1.5}>
      <Button variant="contained" type="submit" disabled={busy}>{busy ? 'Zapisywanie…' : 'Zapisz'}</Button>
      <Button variant="outlined" type="button" onClick={back} disabled={busy}>Anuluj</Button>
    </Stack>
  </form>
}

function Choice({ label, value, options, setValue, disabled = false }: {
  label: string; value: string; options: Option[]; setValue: (value: string) => void; disabled?: boolean
}) {
  return <TextField select required fullWidth label={label} value={value}
    disabled={disabled || options.length === 0}
    helperText={options.length ? undefined : 'Brak dostępnych pozycji.'} onChange={event => setValue(event.target.value)}>
    <MenuItem value="">Wybierz…</MenuItem>
    {options.map(option => <MenuItem key={option.id} value={String(option.id)}>{option.label} · #{option.id}</MenuItem>)}
  </TextField>
}

function UtcField({ label, value, setValue }: { label: string; value: string; setValue: (value: string) => void }) {
  return <TextField required fullWidth type="datetime-local" label={label + ' (UTC)'} value={value}
    slotProps={{ inputLabel: { shrink: true }, htmlInput: { step: 1 } }}
    onChange={event => setValue(event.target.value)} />
}

function requireId(value: string, message: string) {
  const id = Number(value)
  if (!Number.isInteger(id) || id <= 0) throw new Error(message)
  return id
}

function money(value: string) {
  const parts = /^([+-]?)(\d*)(?:[.,](\d{0,2}))?$/.exec(value.trim())
  if (!parts || (!parts[2] && !parts[3]) || (parts[1] === '-' && /[1-9]/.test(parts[2] + (parts[3] ?? ''))))
    throw new Error('Wprowadź nieujemną cenę z najwyżej dwoma miejscami po przecinku.')
  const whole = parts[2].replace(/^0+/, '') || '0'
  if (whole.length > 16) throw new Error('Cena przekracza dozwolony zakres.')
  return new LosslessNumber(whole + (parts[3] ? '.' + parts[3] : ''))
}

function weight(value: string) {
  const text = value.trim().replace(',', '.')
  const parts = /^([+-]?)(\d+(?:\.\d*)?|\.\d+)(?:e[+-]?\d+)?$/i.exec(text)
  const number = Number(text)
  if (!parts || (parts[1] === '-' && /[1-9]/.test(parts[2])) || !Number.isFinite(Math.fround(number)))
    throw new Error('Wprowadź skończoną, nieujemną wagę.')
  return number
}

function trackingNumber(value: string) {
  const text = value.trim()
  if (!/^\d+$/.test(text) || BigInt(text) > 9223372036854775807n)
    throw new Error('Numer śledzenia musi być nieujemną liczbą całkowitą z zakresu 64 bitów.')
  return new LosslessNumber(BigInt(text).toString())
}

function imageBytes(file: File) {
  return new Promise<string>((resolve, reject) => {
    const reader = new FileReader()
    reader.onload = () => resolve(String(reader.result).split(',', 2)[1] ?? '')
    reader.onerror = () => reject(new Error('Nie udało się odczytać pliku obrazu.'))
    reader.readAsDataURL(file)
  })
}

export function AddressForm({ record, save, back, lookups, stores }: FormProps<Address> & { lookups: Lookups; stores: Store[] }) {
  const [owner, setOwner] = useState<'customer' | 'store'>(record?.stationaryStoreId ? 'store' : 'customer')
  const [ownerId, setOwnerId] = useState(String(record?.customerId ?? record?.stationaryStoreId ?? ''))
  const [fields, setFields] = useState({
    street: record?.street ?? '', buildingNumber: record?.buildingNumber ?? '',
    apartmentNumber: record?.apartmentNumber ?? '', postalCode: record?.postalCode ?? '',
    city: record?.city ?? '', country: record?.country ?? '',
  })
  const addressFields = [
    ['street', 'Ulica'], ['buildingNumber', 'Numer budynku'], ['apartmentNumber', 'Numer lokalu'],
    ['postalCode', 'Kod pocztowy'], ['city', 'Miasto'], ['country', 'Kraj'],
  ] as const
  const options = owner === 'customer' ? lookups.customers : stores.map(store => ({ id: store.id, label: store.name }))

  return <EditorForm save={save} back={back} serialize={() => {
    const selected = requireId(ownerId, 'Wybierz właściciela adresu.')
    return {
      ...fields, apartmentNumber: fields.apartmentNumber.trim() || null,
      customerId: owner === 'customer' ? selected : null, stationaryStoreId: owner === 'store' ? selected : null,
    }
  }}>
    <TextField select label="Typ właściciela" value={owner} disabled={!!record}
      onChange={event => { setOwner(event.target.value as 'customer' | 'store'); setOwnerId('') }}>
      <MenuItem value="customer">Klient</MenuItem><MenuItem value="store">Sklep</MenuItem>
    </TextField>
    <Choice label={owner === 'customer' ? 'Klient' : 'Sklep'} value={ownerId} options={options} setValue={setOwnerId} disabled={!!record} />
    {addressFields.map(([key, label]) => <TextField key={key} label={label} value={fields[key]}
      required={key !== 'apartmentNumber'} onChange={event => setFields(current => ({ ...current, [key]: event.target.value }))} />)}
  </EditorForm>
}

export function ProductForm({ record, save, back, lookups }: FormProps<Product> & { lookups: Lookups }) {
  const [name, setName] = useState(record?.name ?? '')
  const [description, setDescription] = useState(record?.description ?? '')
  const [price, setPrice] = useState(record?.price ?? '')
  const [mass, setMass] = useState(String(record?.weight ?? ''))
  const [category, setCategory] = useState(String(record?.categoryId ?? ''))
  const [supplier, setSupplier] = useState(String(record?.supplierId ?? ''))
  const [file, setFile] = useState<File | null>(null)

  return <EditorForm save={save} back={back} serialize={async () => {
    const categoryId = requireId(category, 'Wybierz kategorię produktu.')
    const supplierId = requireId(supplier, 'Wybierz dostawcę produktu.')
    if (!file && !record) throw new Error('Wybierz plik obrazu produktu.')
    const fields = { name, description, price: money(price), weight: weight(mass), categoryId, supplierId }
    return file ? { ...fields, imageBytes: await imageBytes(file) } : fields
  }}>
    <TextField required label="Nazwa produktu" value={name} onChange={e => setName(e.target.value)} />
    <TextField required label="Cena" value={price} onChange={e => setPrice(e.target.value)} slotProps={{ htmlInput: { inputMode: 'decimal' } }} />
    <TextField required label="Waga" value={mass} onChange={e => setMass(e.target.value)} slotProps={{ htmlInput: { inputMode: 'decimal' } }} />
    <Choice label="Kategoria" value={category} options={lookups.categories} setValue={setCategory} />
    <Choice label="Dostawca" value={supplier} options={lookups.suppliers} setValue={setSupplier} />
    <TextField required className="l4-wide" multiline minRows={3} label="Opis produktu" value={description} onChange={e => setDescription(e.target.value)} />
    <div className="l4-file l4-wide">
      <label htmlFor="l4-product-image">Obraz produktu</label>
      <input id="l4-product-image" type="file" onChange={e => setFile(e.target.files?.[0] ?? null)} />
      {record?.imageBytes && <span>Zapis bez nowego pliku zachowuje obraz zapisany na serwerze.</span>}
    </div>
  </EditorForm>
}

type Line = { key: number; productId: string; quantity: string }

export function OrderForm({ record, save, back, lookups, products }: FormProps<Order> & { lookups: Lookups; products: Product[] }) {
  const checkedOut = !!record?.delivery
  const [customer, setCustomer] = useState(String(record?.customerId ?? ''))
  const [delivery, setDelivery] = useState(utcDraft(record?.deliveryDate))
  const [tracking, setTracking] = useState(record?.trackingNumber ?? '')
  const [lines, setLines] = useState<Line[]>(record?.items.map((item, key) => ({
    key, productId: String(item.productId), quantity: String(item.quantity),
  })) ?? [])
  const nextKey = useRef(lines.length)
  const options = products.map(product => ({ id: product.id, label: product.name + ' · dostępne ' + product.quantity }))

  function changeLine(key: number, field: 'productId' | 'quantity', value: string) {
    setLines(current => current.map(line => line.key === key ? { ...line, [field]: value } : line))
  }

  return <EditorForm save={save} back={back} serialize={() => {
    const customerId = requireId(customer, 'Wybierz klienta.')
    if (!lines.length) throw new Error('Dodaj co najmniej jedną pozycję zamówienia.')
    const items = lines.map(line => ({
      productId: requireId(line.productId, 'Wybierz produkt w każdej pozycji zamówienia.'),
      quantity: requireId(line.quantity, 'Ilość w każdej pozycji musi być dodatnią liczbą całkowitą.'),
    }))
    if (new Set(items.map(item => item.productId)).size !== items.length)
      throw new Error('Produkt może wystąpić w zamówieniu tylko raz.')
    return { customerId, deliveryDate: utcValue(delivery, record?.deliveryDate), trackingNumber: trackingNumber(tracking), items }
  }}>
    <Choice label="Klient" value={customer} options={lookups.customers} setValue={setCustomer} disabled={checkedOut} />
    <UtcField label="Termin dostawy" value={delivery} setValue={setDelivery} />
    <TextField required label="Numer śledzenia" value={tracking} onChange={e => setTracking(e.target.value)}
      helperText="Wpisz 0, jeśli numer nie został nadany." slotProps={{ htmlInput: { inputMode: 'numeric' } }} />
    <section className="l4-wide l4-lines" aria-label="Pozycje zamówienia">
      <Typography component="h2" variant="h6">Pozycje zamówienia</Typography>
      {lines.map((line, index) => <div key={line.key} className="l4-line">
        <Choice label={'Produkt ' + (index + 1)} options={options} value={line.productId} disabled={checkedOut} setValue={value => changeLine(line.key, 'productId', value)} />
        <TextField required type="number" label={'Ilość ' + (index + 1)} value={line.quantity} disabled={checkedOut}
          slotProps={{ htmlInput: { min: 1, step: 1 } }} onChange={e => changeLine(line.key, 'quantity', e.target.value)} />
        {!checkedOut && <Button color="error" onClick={() => setLines(current => current.filter(x => x.key !== line.key))}>Usuń pozycję {index + 1}</Button>}
      </div>)}
      {!checkedOut && <Button variant="outlined" onClick={() => {
        const line = { key: nextKey.current++, productId: '', quantity: '' }
        setLines(current => [...current, line])
      }}>Dodaj pozycję</Button>}
    </section>
  </EditorForm>
}

export function InvoiceForm({ record, save, back, orders, lookups, preselected }: FormProps<Invoice>
  & { orders: Order[]; lookups: Lookups; preselected: number }) {
  const [number, setNumber] = useState(record?.number ?? '')
  const [date, setDate] = useState(utcDraft(record?.issueDate))
  const eligible = orders.filter(order => !order.invoiceId && (order.status === null || order.status === 'Shipped'))
  const [orderIds, setOrderIds] = useState(record?.orderIds ?? eligible.filter(order => order.id === preselected).map(order => order.id))
  const options = record ? orders.filter(order => orderIds.includes(order.id)) : eligible
  const first = options.find(option => orderIds.includes(option.id))

  return <EditorForm save={save} back={back} serialize={() => {
    if (!orderIds.length) throw new Error('Wybierz co najmniej jedno zamówienie.')
    return { number, issueDate: utcValue(date, record?.issueDate), orderIds }
  }}>
    <TextField required label="Numer faktury" value={number} onChange={e => setNumber(e.target.value)}
      slotProps={{ htmlInput: { maxLength: 64 } }} />
    <UtcField label="Data wystawienia" value={date} setValue={setDate} />
    <section className="l4-wide l4-lines" aria-label="Zamówienia na fakturze">
      <Typography component="h2" variant="h6">Zamówienia na fakturze</Typography>
      {options.length === 0 && <Typography>Brak zamówień dostępnych do zafakturowania.</Typography>}
      <FormGroup>
        {options.map(order => <FormControlLabel key={order.id}
          control={<Checkbox checked={orderIds.includes(order.id)} disabled={!!record || (!!first && first.customerId !== order.customerId)}
            onChange={e => setOrderIds(current => e.target.checked ? [...current, order.id] : current.filter(id => id !== order.id))} />}
          label={'#' + order.id + ' · ' + labelOf(lookups.customers, order.customerId) + ' · ' + utcDisplay(order.orderDate) + ' · ' + order.totalAmount} />)}
      </FormGroup>
    </section>
  </EditorForm>
}

export function StoreForm({ record, save, back }: FormProps<Store>) {
  const [name, setName] = useState(record?.name ?? '')
  return <EditorForm save={save} back={back} serialize={() => ({ name })}>
    <TextField required label="Nazwa sklepu" value={name} onChange={e => setName(e.target.value)} />
  </EditorForm>
}
