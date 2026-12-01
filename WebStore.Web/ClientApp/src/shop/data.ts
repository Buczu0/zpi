export type CatalogProduct = {
  id: number; name: string; description: string; price: string
  categoryId: number; category: string; quantity: number
}
export type CatalogPage = {
  products: CatalogProduct[]
  categories: { id: number; name: string }[]
  total: number
  pageSize: number
}

export const catalogPath = '/api/catalog'
export const customerOrdersPath = '/api/shop/orders'

export function cents(price: string) {
  const [whole, fraction = ''] = price.split('.')
  return BigInt(whole) * 100n + BigInt(fraction.padEnd(2, '0'))
}

const integerFormat = new Intl.NumberFormat('pl-PL')
export function pln(value: string | bigint) {
  const amount = typeof value === 'bigint' ? value : cents(value)
  return integerFormat.format(amount / 100n) + ',' + String(amount % 100n).padStart(2, '0') + '\u00a0zł'
}

const dateFormat = new Intl.DateTimeFormat('pl-PL', { dateStyle: 'long', timeZone: 'Europe/Warsaw' })
const dateParts = new Intl.DateTimeFormat('en-CA', { year: 'numeric', month: 'numeric', day: 'numeric', timeZone: 'Europe/Warsaw' })
export const localDate = (value: string) => dateFormat.format(new Date(value))

export function estimatedDelivery(now = new Date()) {
  const local = dateParts.formatToParts(now)
  const value = (name: Intl.DateTimeFormatPartTypes) => Number(local.find(part => part.type === name)?.value)
  return dateFormat.format(new Date(Date.UTC(value('year'), value('month') - 1, value('day') + 3, 12)))
}

export const statusLabels = { Placed: 'Złożone', Processing: 'W realizacji', Shipped: 'Wysłane', Cancelled: 'Anulowane' } as const
export type OrderStatus = keyof typeof statusLabels
