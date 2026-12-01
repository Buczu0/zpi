import { lazy, Suspense, useCallback, useMemo, useRef, useState } from 'react'
import type { ReactNode } from 'react'
import { Alert, Button, Chip, LinearProgress, Stack, TextField, Typography } from '@mui/material'
import type { GridColDef } from '@mui/x-data-grid'
import { Link, useNavigate, useParams, useSearchParams } from 'react-router'
import { pln, statusLabels } from '../shop/data'
import type { OrderStatus } from '../shop/data'
import { errorText, useLoad, useSession } from './api'
import type { ApiRequest } from './api'
import { AddressForm, InvoiceForm, OrderForm, ProductForm, StoreForm } from './forms'
import { emptyLookups, labelOf, lookupsPath, resourcePath, resources, utcDisplay } from './models'
import type { Address, BusinessRecord, Invoice, Lookups, Order, Product, Resource, Store } from './models'

const ResourceGrid = lazy(() => import('./ResourceGrid'))

const storeApi = resources.sklepy.endpoint
const productApi = resources.produkty.endpoint
const orderApi = resources.zamowienia.endpoint

function Notice({ message, retry }: { message: string; retry: () => void }) {
  return <Alert severity="error" action={<Button color="inherit" onClick={retry}>Ponów odczyt</Button>}>{message}</Alert>
}

function Progress() {
  return <div role="status" className="l4-progress"><LinearProgress /><span>Wczytywanie danych…</span></div>
}

function addressLine(address: Pick<Address, 'street' | 'buildingNumber' | 'apartmentNumber'>) {
  return address.street + ' ' + address.buildingNumber + (address.apartmentNumber ? '/' + address.apartmentNumber : '')
}

function ownedAddress(address: Address, lookups: Lookups, stores: Store[]) {
  return address.customerId !== null ? 'Klient · ' + labelOf(lookups.customers, address.customerId)
    : 'Sklep · ' + (stores.find(store => store.id === address.stationaryStoreId)?.name ?? '#' + address.stationaryStoreId)
}

function recordTitle(record: BusinessRecord) {
  if ('name' in record) return record.name
  if ('street' in record) return addressLine(record) + ', ' + record.city
  if ('number' in record) return record.number
  return 'Zamówienie'
}

function dateColumn(field: string, headerName: string): GridColDef {
  return { field, headerName, minWidth: 205, flex: 1, valueFormatter: (value?: string) => value ? utcDisplay(value) : '' }
}

function numberColumn(field: string, headerName: string, width: number): GridColDef {
  return { field, headerName, width, type: 'number' }
}

function compareMoney(a: string, b: string) {
  const value = (text: string) => {
    const [whole, fraction = ''] = text.split('.')
    return BigInt(whole) * 100n + BigInt(fraction.padEnd(2, '0'))
  }
  const left = value(a)
  const right = value(b)
  return left < right ? -1 : left > right ? 1 : 0
}

type TableRecord = { id: number; [key: string]: string | number | boolean | null }
const idColumn = numberColumn('id', 'ID', 64)
const moneyColumn = (field: string, headerName: string) => ({ field, headerName, width: 135, sortComparator: compareMoney })

function table(resource: Resource, records: BusinessRecord[], lookups: Lookups, stores: Store[]):
{ rows: TableRecord[]; columns: GridColDef[] } {
  switch (resource) {
    case 'adresy':
      return {
        rows: (records as Address[]).map(row => ({
          id: row.id, street: row.street, building: row.buildingNumber, apartment: row.apartmentNumber ?? '—',
          city: row.city, postalCode: row.postalCode, country: row.country, owner: ownedAddress(row, lookups, stores),
        })),
        columns: [
          idColumn, { field: 'street', headerName: 'Ulica', minWidth: 140, flex: 1 },
          { field: 'building', headerName: 'Budynek', width: 97 },
          { field: 'apartment', headerName: 'Lokal', width: 80 },
          { field: 'postalCode', headerName: 'Kod pocztowy', width: 120 },
          { field: 'city', headerName: 'Miasto', minWidth: 110, flex: 1 },
          { field: 'country', headerName: 'Kraj', width: 110 },
          { field: 'owner', headerName: 'Właściciel', minWidth: 160, flex: 1 },
        ],
      }
    case 'produkty':
      return {
        rows: (records as Product[]).map(row => ({
          id: row.id, name: row.name, price: row.price, weight: row.weight, quantity: row.quantity,
          category: labelOf(lookups.categories, row.categoryId), supplier: labelOf(lookups.suppliers, row.supplierId),
        })),
        columns: [
          idColumn, { field: 'name', headerName: 'Produkt', minWidth: 160, flex: 1 },
          moneyColumn('price', 'Cena'), numberColumn('weight', 'Waga', 95), numberColumn('quantity', 'Stan', 90),
          { field: 'category', headerName: 'Kategoria', minWidth: 140, flex: 1 },
          { field: 'supplier', headerName: 'Dostawca', minWidth: 140, flex: 1 },
        ],
      }
    case 'zamowienia':
      return {
        rows: (records as Order[]).map(row => ({
          id: row.id, customer: labelOf(lookups.customers, row.customerId), orderDate: row.orderDate,
          deliveryDate: row.deliveryDate, trackingNumber: row.trackingNumber, totalAmount: row.totalAmount,
          invoiceId: row.invoiceId, status: row.status, orderStatus: row.status ? statusLabels[row.status] : 'Wcześniejsze',
        })),
        columns: [
          idColumn, { field: 'customer', headerName: 'Klient', minWidth: 125, flex: 1 },
          dateColumn('orderDate', 'Data zamówienia'), dateColumn('deliveryDate', 'Termin dostawy'),
          { field: 'trackingNumber', headerName: 'Numer śledzenia', width: 170, sortComparator: (a: string, b: string) => {
            const left = BigInt(a)
            const right = BigInt(b)
            return left < right ? -1 : left > right ? 1 : 0
          } },
          moneyColumn('totalAmount', 'Kwota'), { field: 'orderStatus', headerName: 'Status', width: 132 },
          numberColumn('invoiceId', 'Faktura', 96),
        ],
      }
    case 'faktury':
      return {
        rows: (records as Invoice[]).map(({ id, number, issueDate, totalAmount }) => ({ id, number, issueDate, totalAmount })),
        columns: [
          idColumn, { field: 'number', headerName: 'Numer faktury', minWidth: 170, flex: 1 },
          dateColumn('issueDate', 'Data wystawienia'), moneyColumn('totalAmount', 'Kwota'),
        ],
      }
    case 'sklepy':
      return {
        rows: (records as Store[]).map(row => ({ id: row.id, name: row.name, addresses: row.addresses.length, employees: row.employeeIds.length })),
        columns: [
          idColumn, { field: 'name', headerName: 'Sklep', minWidth: 180, flex: 1 },
          numberColumn('addresses', 'Adresy', 120), numberColumn('employees', 'Pracownicy', 130),
        ],
      }
  }
}

export function ListPage({ resource }: { resource: Resource }) {
  const path = resourcePath(resource)
  const info = resources[resource]
  const load = useCallback(async (api: ApiRequest, signal: AbortSignal) => {
    const [records, lookups, stores] = await Promise.all([
      api<BusinessRecord[]>(info.endpoint, { signal }),
      resource === 'sklepy' || resource === 'faktury' ? emptyLookups : api<Lookups>(lookupsPath, { signal }),
      resource === 'adresy' ? api<Store[]>(storeApi, { signal }) : [],
    ])
    return table(resource, records, lookups, stores)
  }, [info, resource])
  const { result, retry } = useLoad(load)
  const actions = useMemo<GridColDef>(() => ({
    field: 'actions', headerName: 'Akcje', width: 255, sortable: false, filterable: false,
    disableColumnMenu: true,
    renderCell: ({ row, hasFocus }) => {
      const editable = resource !== 'zamowienia' || (!row.invoiceId && row.status !== 'Shipped' && row.status !== 'Cancelled')
      const deletable = editable && (resource !== 'zamowienia' || !row.status)
      const detail = resource === 'zamowienia' || resource === 'faktury' || resource === 'sklepy'
      const tabIndex = hasFocus ? 0 : -1
      return <Stack direction="row" className="l4-grid-actions">
        {detail && <Button size="small" component={Link} to={path + '/' + row.id} tabIndex={tabIndex} aria-label={'Podgląd #' + row.id}>Podgląd</Button>}
        {resource === 'produkty' && <Button size="small" component={Link} to={path + '/' + row.id + '/stan'}
          tabIndex={tabIndex} aria-label={'Stan produktu #' + row.id}>Stan</Button>}
        {editable && <Button size="small" component={Link} to={path + '/' + row.id + '/edycja'} tabIndex={tabIndex} aria-label={'Edytuj #' + row.id}>Edytuj</Button>}
        {deletable && <Button size="small" color="error" component={Link} to={path + '/' + row.id + '/usun'} tabIndex={tabIndex}
          aria-label={(resource === 'faktury' ? 'Archiwizuj #' : 'Usuń #') + row.id}>
          {resource === 'faktury' ? 'Archiwizuj' : 'Usuń'}
        </Button>}
      </Stack>
    },
  }), [path, resource])
  const columns = useMemo(() => result.state === 'ready' ? [...result.data.columns, actions] : [], [result, actions])

  return <>
    <div className="l4-title"><h1>{info.name}</h1><Button variant="contained" component={Link} to={path + '/dodaj'}>{info.add}</Button></div>
    {result.state === 'loading' && <Progress />}
    {result.state === 'error' && <Notice message={result.message} retry={retry} />}
    {result.state === 'ready' && <Suspense fallback={<Progress />}>
      <ResourceGrid rows={result.data.rows} columns={columns} name={info.name} />
    </Suspense>}
  </>
}

function useRecordId() {
  const id = useParams().id
  if (!id || !/^\d+$/.test(id)) return null
  const value = Number(id)
  return value > 0 && value <= 2_147_483_647 ? value : null
}

export function EditPage({ resource, creating = false }: { resource: Resource; creating?: boolean }) {
  const id = useRecordId()
  const info = resources[resource]
  const path = resourcePath(resource)
  const navigate = useNavigate()
  const [search] = useSearchParams()
  const { request } = useSession()
  const load = useCallback(async (api: ApiRequest, signal: AbortSignal) => {
    const [record, lookups, stores, products, orders] = await Promise.all([
      creating || id === null ? undefined : api<BusinessRecord>(info.endpoint + '/' + id, { signal }),
      resource === 'sklepy' ? emptyLookups : api<Lookups>(lookupsPath, { signal }),
      resource === 'adresy' ? api<Store[]>(storeApi, { signal }) : [],
      resource === 'zamowienia' ? api<Product[]>(productApi, { signal }) : [],
      resource === 'faktury' ? api<Order[]>(orderApi, { signal }) : [],
    ])
    return { record, lookups, stores, products, orders }
  }, [creating, id, info, resource])
  const { result, retry } = useLoad(load)
  const back = () => { void navigate(path) }
  const save = async (data: object) => {
    await request(info.endpoint, { method: creating ? 'POST' : 'PUT', data: creating ? data : { ...data, id } })
    back()
  }
  if (!creating && id === null) return <InvalidRecord path={path} />
  return <>
    <div className="l4-title"><h1>{creating ? info.add : 'Edycja · ' + info.name + ' #' + id}</h1></div>
    {result.state === 'loading' && <Progress />}
    {result.state === 'error' && <><Notice message={result.message} retry={retry} /><Back path={path} /></>}
    {result.state === 'ready' && <div className="l4-surface">
      {(() => {
        const { record, lookups, stores, products, orders } = result.data
        if (record && (('isArchived' in record && record.isArchived)
          || ('invoiceId' in record && (record.invoiceId !== null || record.status === 'Shipped' || record.status === 'Cancelled')))) {
          return <><Alert severity="info">Ten rekord jest dostępny tylko do odczytu.</Alert>
            <Button component={Link} to={path + '/' + id}>Otwórz podgląd</Button></>
        }
        const props = { save, back }
        switch (resource) {
          case 'adresy': return <AddressForm {...props} record={record as Address | undefined} lookups={lookups} stores={stores} />
          case 'produkty': return <ProductForm {...props} record={record as Product | undefined} lookups={lookups} />
          case 'zamowienia': return <OrderForm {...props} record={record as Order | undefined} lookups={lookups} products={products} />
          case 'faktury': return <InvoiceForm {...props} record={record as Invoice | undefined} lookups={lookups} orders={orders}
            preselected={Number(search.get('zamowienie'))} />
          case 'sklepy': return <StoreForm {...props} record={record as Store | undefined} />
        }
      })()}
    </div>}
  </>
}

export function StockPage() {
  const id = useRecordId()
  const path = resourcePath('produkty')
  const navigate = useNavigate()
  const { request } = useSession()
  const load = useCallback((api: ApiRequest, signal: AbortSignal) => api<Product>(productApi + '/' + id, { signal }), [id])
  const { result, retry } = useLoad(load)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  if (id === null) return <InvalidRecord path={path} />
  return <>
    <div className="l4-title"><h1>Stan magazynowy</h1></div>
    {result.state === 'loading' && <Progress />}
    {result.state === 'error' && <Notice message={result.message} retry={retry} />}
    {result.state === 'ready' && <form className="l4-surface shop-form" onSubmit={async event => {
      event.preventDefault()
      if (busy) return
      const quantity = Number(new FormData(event.currentTarget).get('quantity'))
      setBusy(true)
      setError('')
      try {
        await request(productApi + '/' + id + '/stock', { method: 'PUT', data: { quantity } })
        void navigate(path)
      } catch (failure) { setError(errorText(failure)) }
      finally { setBusy(false) }
    }}>
      <h2>{result.data.name}</h2>
      <TextField label="Liczba dostępnych sztuk" type="number" name="quantity" required defaultValue={result.data.quantity}
        slotProps={{ htmlInput: { min: 0, max: 2_147_483_647, step: 1 } }} />
      {error && <Alert severity="error">{error}</Alert>}
      <Button variant="contained" type="submit" disabled={busy}>Zapisz stan</Button>
    </form>}
    <Back path={path} />
  </>
}

function Back({ path }: { path: string }) {
  return <Button className="l4-back" component={Link} to={path}>Wróć do listy</Button>
}

function InvalidRecord({ path }: { path: string }) {
  return <><Alert severity="error">Nieprawidłowy identyfikator rekordu.</Alert><Back path={path} /></>
}

export function DeletePage({ resource }: { resource: Resource }) {
  const id = useRecordId()
  const endpoint = resources[resource].endpoint + '/' + id
  const path = resourcePath(resource)
  const navigate = useNavigate()
  const archive = resource === 'faktury'
  const action = archive ? 'Archiwizuj' : 'Usuń'
  const { request } = useSession()
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  const submitting = useRef(false)
  const load = useCallback((api: ApiRequest, signal: AbortSignal) =>
    id === null ? Promise.resolve(null) : api<BusinessRecord>(endpoint, { signal }), [id, endpoint])
  const { result, retry } = useLoad(load)
  async function confirm() {
    if (submitting.current) return
    submitting.current = true
    setBusy(true)
    setError('')
    try { await request(endpoint, { method: 'DELETE' }); void navigate(path) }
    catch (failure) { setError(errorText(failure)) }
    finally { submitting.current = false; setBusy(false) }
  }
  if (id === null) return <InvalidRecord path={path} />
  return <>
    <div className="l4-title"><h1>{action} · {resources[resource].name}</h1></div>
    {result.state === 'loading' && <Progress />}
    {result.state === 'error' && <><Notice message={result.message} retry={retry} /><Back path={path} /></>}
    {result.state === 'ready' && result.data && <div className="l4-surface">
      {'isArchived' in result.data && result.data.isArchived
        ? <><Alert severity="info">Ta faktura została już zarchiwizowana.</Alert><Back path={path} /></>
        : <Stack spacing={2.5}>
          <Typography component="p"><strong>{recordTitle(result.data)} · #{id}</strong></Typography>
          <Typography component="p">{archive
            ? 'Faktura zniknie z bieżącej listy. Jej dane i powiązania pozostaną dostępne do odczytu.'
            : 'Potwierdź usunięcie tego rekordu.'}</Typography>
          {error && <Alert severity="error">{error}</Alert>}
          <Stack direction="row" spacing={1.5}>
            <Button color="error" variant="contained" disabled={busy} onClick={() => void confirm()}>{busy ? 'Zapisywanie…' : action}</Button>
            <Button variant="outlined" component={Link} to={path} disabled={busy}>Anuluj</Button>
          </Stack>
        </Stack>}
    </div>}
  </>
}

function Facts({ data }: { data: [string, ReactNode][] }) {
  return <dl className="l4-facts">{data.map(([label, value]) => <div key={label}><dt>{label}</dt><dd>{value}</dd></div>)}</dl>
}

function OrderActions({ order, onChange }: { order: Order; onChange: () => void }) {
  const { request } = useSession()
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  const [confirm, setConfirm] = useState(false)
  const canCancel = order.status === 'Placed' || order.status === 'Processing'
  const canInvoice = order.invoiceId === null && (order.status === 'Shipped' || order.status === null)
  async function update(status: OrderStatus) {
    if (busy) return
    setBusy(true)
    setError('')
    try {
      await request(orderApi + '/' + order.id + '/status', { method: 'PUT', data: { status } })
      onChange()
    } catch (failure) { setError(errorText(failure)) }
    finally { setBusy(false); setConfirm(false) }
  }
  return <div className="l4-order-actions">
    {canCancel && <Button component={Link} to={resourcePath('zamowienia') + '/' + order.id + '/edycja'}>Edytuj</Button>}
    {order.status === 'Placed' && <Button variant="contained" disabled={busy} onClick={() => void update('Processing')}>Rozpocznij realizację</Button>}
    {order.status === 'Processing' && <Button variant="contained" disabled={busy} onClick={() => void update('Shipped')}>Oznacz jako wysłane</Button>}
    {canCancel && !confirm && <Button color="error" disabled={busy} onClick={() => setConfirm(true)}>Anuluj zamówienie</Button>}
    {confirm && <Alert severity="warning" action={<Stack direction="row">
      <Button color="error" disabled={busy} onClick={() => void update('Cancelled')}>Potwierdź anulowanie</Button>
      <Button color="inherit" disabled={busy} onClick={() => setConfirm(false)}>Wróć</Button>
    </Stack>}>Anulowanie przywróci sztuki do magazynu.</Alert>}
    {canInvoice && <Button variant="outlined" component={Link}
      to={resourcePath('faktury') + '/dodaj?zamowienie=' + order.id}>Wystaw fakturę</Button>}
    {error && <Alert severity="error">{error}</Alert>}
  </div>
}

export function DetailPage({ resource }: { resource: 'zamowienia' | 'faktury' | 'sklepy' }) {
  const id = useRecordId()
  const path = resourcePath(resource)
  const info = resources[resource]
  const load = useCallback(async (api: ApiRequest, signal: AbortSignal) => {
    if (id === null) return null
    const [record, lookups, products] = await Promise.all([
      api<Order | Invoice | Store>(info.endpoint + '/' + id, { signal }),
      resource === 'zamowienia' ? api<Lookups>(lookupsPath, { signal }) : emptyLookups,
      resource === 'zamowienia' ? api<Product[]>(productApi, { signal }) : [],
    ])
    return { record, lookups, products }
  }, [id, info, resource])
  const { result, retry } = useLoad(load)
  if (id === null) return <InvalidRecord path={path} />
  return <>
    <div className="l4-title"><h1>{info.name} · #{id}</h1></div>
    {result.state === 'loading' && <Progress />}
    {result.state === 'error' && <Notice message={result.message} retry={retry} />}
    {result.state === 'ready' && result.data && <div className="l4-surface">
      {(() => {
        const { record, lookups, products } = result.data
        if ('invoiceId' in record) return <>
          <Facts data={[
            ['Klient', labelOf(lookups.customers, record.customerId)], ['Data zamówienia', utcDisplay(record.orderDate)],
            ['Termin dostawy', utcDisplay(record.deliveryDate)], ['Numer śledzenia', record.trackingNumber],
            ['Kwota', pln(record.totalAmount)], ['Status', record.status ? statusLabels[record.status] : 'Wcześniejsze zamówienie'],
            ...(record.delivery ? [
              ['Dostawa', addressLine(record.delivery) + ', ' + record.delivery.postalCode + ' ' + record.delivery.city + ' · Kurier'] as [string, ReactNode],
              ['Płatność', 'Przy odbiorze'] as [string, ReactNode],
            ] : []),
            ['Faktura', record.invoiceId ? <Link to={resourcePath('faktury') + '/' + record.invoiceId}>Faktura #{record.invoiceId}</Link> : 'Brak'],
          ]} />
          <h2>Pozycje</h2>
          <ul className="l4-detail-list">{record.items.map(item => <li key={item.productId}>
            {item.productName ?? products.find(product => product.id === item.productId)?.name ?? '#' + item.productId} · ilość {item.quantity} · cena jednostkowa {pln(item.unitPrice)}
          </li>)}</ul>
          <OrderActions order={record} onChange={retry} />
        </>
        if ('isArchived' in record) return <>
          <Chip label={record.isArchived ? 'Zarchiwizowana' : 'Aktywna'} />
          <Facts data={[
            ['Numer faktury', record.number], ['Data wystawienia', utcDisplay(record.issueDate)], ['Kwota', record.totalAmount],
            ['Zamówienia', <ul className="l4-detail-list">{record.orderIds.map(order => <li key={order}>
              <Link to={resourcePath('zamowienia') + '/' + order}>Zamówienie #{order}</Link>
            </li>)}</ul>],
          ]} />
        </>
        return <Facts data={[
          ['Nazwa sklepu', record.name],
          ['Adresy', record.addresses.length
            ? <ul className="l4-detail-list">{record.addresses.map(address => <li key={address.id}>{addressLine(address)}, {address.postalCode} {address.city}, {address.country}</li>)}</ul>
            : 'Brak'],
          ['Identyfikatory pracowników', record.employeeIds.length ? record.employeeIds.join(', ') : 'Brak'],
        ]} />
      })()}
    </div>}
    <Back path={path} />
  </>
}
