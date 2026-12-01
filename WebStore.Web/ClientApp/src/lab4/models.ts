import type { OrderStatus } from '../shop/data'

export type Identified = { id: number }
export type Option = Identified & { label: string }
export type Lookups = { categories: Option[]; suppliers: Option[]; customers: Option[] }

export type Address = Identified & {
  street: string; buildingNumber: string; apartmentNumber: string | null
  postalCode: string; city: string; country: string
  customerId: number | null; stationaryStoreId: number | null
}
export type Product = Identified & {
  name: string; description: string; imageBytes: string; price: string
  weight: number; quantity: number; categoryId: number; supplierId: number
}
export type Order = Identified & {
  customerId: number; orderDate: string; deliveryDate: string; trackingNumber: string
  totalAmount: string; invoiceId: number | null
  status: OrderStatus | null
  delivery: Pick<Address, 'street' | 'buildingNumber' | 'apartmentNumber' | 'postalCode' | 'city'>
    & { deliveryMethod: string; paymentMethod: string } | null
  items: { productId: number; productName: string | null; quantity: number; unitPrice: string }[]
}
export type Invoice = Identified & {
  number: string; issueDate: string; totalAmount: string; orderIds: number[]; isArchived: boolean
}
export type Store = Identified & {
  name: string; addresses: Address[]; employeeIds: number[]
}
export type BusinessRecord = Address | Product | Order | Invoice | Store

export const resources = {
  adresy: { name: 'Adresy', add: 'Dodaj adres', endpoint: '/api/AddressApi' },
  produkty: { name: 'Produkty', add: 'Dodaj produkt', endpoint: '/api/ProductApi' },
  zamowienia: { name: 'Zamówienia', add: 'Dodaj zamówienie', endpoint: '/api/OrderApi' },
  faktury: { name: 'Faktury', add: 'Dodaj fakturę', endpoint: '/api/InvoiceApi' },
  sklepy: { name: 'Sklepy', add: 'Dodaj sklep', endpoint: '/api/StoreApi' },
} as const
export type Resource = keyof typeof resources
export const resourceKeys = Object.keys(resources) as Resource[]
export const resourcePath = (resource: Resource) => '/lab4/' + resource
export const lookupsPath = '/api/LookupsApi'
export const emptyLookups: Lookups = { categories: [], suppliers: [], customers: [] }

export function utcDisplay(value: string) {
  return value.slice(0, 19).replace('T', ' ') + ' UTC'
}

export function utcDraft(value?: string) {
  return value?.slice(0, 19) ?? ''
}

export function utcValue(value: string, original?: string) {
  if (original && value === utcDraft(original)) return original
  const date = new Date(value + 'Z')
  if (!value || !Number.isFinite(date.getTime())) throw new Error('Wprowadź poprawną datę i godzinę UTC.')
  return date.toISOString()
}

export const labelOf = (options: Option[], id: number) =>
  options.find(option => option.id === id)?.label ?? '#' + id
