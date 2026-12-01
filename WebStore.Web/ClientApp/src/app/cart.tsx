import { createContext, useCallback, useContext, useEffect, useState } from 'react'
import type { ReactNode } from 'react'

type Quantities = Record<number, number>
type Cart = {
  quantities: Quantities
  setQuantity: (id: number, quantity: number) => void
  add: (id: number, quantity: number, available: number) => void
  clear: () => void
}
const CartContext = createContext<Cart | null>(null)
const storageKey = 'webstore.cart'
const checkoutStorageKey = 'webstore.checkout'
const checkoutKeyFormat = /^[0-9a-f]{8}-(?:[0-9a-f]{4}-){3}[0-9a-f]{12}$/i
let unpersistedCheckoutKey: string | null = null

export function readCheckoutKey() {
  if (unpersistedCheckoutKey) return unpersistedCheckoutKey
  try {
    const key = sessionStorage.getItem(checkoutStorageKey)
    return key && checkoutKeyFormat.test(key) ? key : null
  } catch { return null }
}

export function startCheckout() {
  const existing = readCheckoutKey()
  if (existing) return existing
  const key = crypto.randomUUID()
  try { sessionStorage.setItem(checkoutStorageKey, key) }
  catch { unpersistedCheckoutKey = key }
  return key
}

function readCart(): Quantities {
  try {
    const saved: unknown = JSON.parse(sessionStorage.getItem(storageKey) ?? '{}')
    if (!saved || typeof saved !== 'object' || Array.isArray(saved)) return {}
    return Object.fromEntries(Object.entries(saved).filter(([id, quantity]) =>
      /^\d+$/.test(id) && Number(id) > 0 && Number(id) <= 2_147_483_647
      && Number.isInteger(quantity) && quantity > 0 && quantity <= 2_147_483_647))
  } catch { return {} }
}

export function CartProvider({ children }: { children: ReactNode }) {
  const [quantities, setQuantities] = useState(readCart)
  useEffect(() => {
    try { sessionStorage.setItem(storageKey, JSON.stringify(quantities)) }
    catch { /* Koszyk nadal działa w pamięci karty. */ }
  }, [quantities])

  const setQuantity = (id: number, quantity: number) => setQuantities(current => {
    const next = { ...current }
    if (quantity > 0) next[id] = quantity
    else delete next[id]
    return next
  })
  const add = (id: number, quantity: number, available: number) => setQuantities(current => {
    const old = current[id] ?? 0
    return available <= old ? current : { ...current, [id]: Math.min(available, old + quantity) }
  })
  const clear = useCallback(() => {
    unpersistedCheckoutKey = null
    try {
      sessionStorage.removeItem(storageKey)
      sessionStorage.removeItem(checkoutStorageKey)
    }
    catch { /* Koszyk jest czyszczony również w pamięci karty. */ }
    setQuantities({})
  }, [])
  return <CartContext.Provider value={{ quantities, setQuantity, add, clear }}>{children}</CartContext.Provider>
}

export function useCart() {
  const cart = useContext(CartContext)
  if (!cart) throw new Error('Brak kontekstu koszyka.')
  return cart
}
