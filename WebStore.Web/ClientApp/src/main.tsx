import { lazy, StrictMode, Suspense } from 'react'
import { createRoot } from 'react-dom/client'
import { BrowserRouter, Link, NavLink, Route, Routes } from 'react-router'
import { AuthPage, RequireAccess } from './app/AuthPage'
import { CartProvider, useCart } from './app/cart'
import { SessionProvider, useSession } from './app/session'
import { Catalog, HomePage, ProductDetails } from './shop/Catalog'
import { CartPage, CheckoutPage } from './shop/Checkout'
import { CustomerInvoice, CustomerOrder, CustomerOrders } from './shop/Orders'
import './styles.css'

const Chat = lazy(() => import('./chat/ChatApp'))
const Panel = lazy(() => import('./lab4/Lab4App'))
const Workshop = lazy(() => import('./lab3/LabApp').then(module => ({ default: module.LabApp })))

function Header() {
  const { session, logout } = useSession()
  const { quantities } = useCart()
  const size = Object.values(quantities).reduce((sum, quantity) => sum + quantity, 0)
  return <header className="site-header">
    <div className="header-inner">
      <Link className="site-brand" to="/" aria-label="WebStore — strona główna">
        <span aria-hidden="true">W</span>WebStore
      </Link>
      <nav className="site-nav" aria-label="Nawigacja główna">
        <NavLink to="/katalog">Katalog</NavLink>
        <NavLink to="/chat">Czat</NavLink>
        {session?.profile.isCustomer && <NavLink to="/konto/zamowienia">Moje zamówienia</NavLink>}
        {session?.profile.isAdmin && <NavLink to="/lab4">Panel</NavLink>}
      </nav>
      <div className="site-actions">
        {session ? <button type="button" className="text-button account-button" onClick={logout}
          title={session.profile.firstName + ' ' + session.profile.lastName}>Wyloguj</button>
          : <NavLink to="/logowanie" className="account-link">Zaloguj się</NavLink>}
        <NavLink className="cart-link" to="/koszyk">Koszyk <span>{size}</span></NavLink>
      </div>
    </div>
  </header>
}

function App() {
  return <div className="site">
    <a className="skip-link" href="#main-content">Przejdź do treści</a>
    <Header />
    <div id="main-content" tabIndex={-1}>
      <Suspense fallback={<p className="content" role="status">Wczytywanie widoku…</p>}>
        <Routes>
          <Route path="/" element={<HomePage />} />
          <Route path="/katalog" element={<Catalog />} />
          <Route path="/katalog/:id" element={<ProductDetails />} />
          <Route path="/koszyk" element={<CartPage />} />
          <Route path="/kasa" element={<RequireAccess role="customer"><CheckoutPage /></RequireAccess>} />
          <Route path="/logowanie" element={<AuthPage key="login" />} />
          <Route path="/rejestracja" element={<AuthPage key="register" register />} />
          <Route path="/konto/zamowienia" element={<RequireAccess role="customer"><CustomerOrders /></RequireAccess>} />
          <Route path="/konto/zamowienia/:id" element={<RequireAccess role="customer"><CustomerOrder /></RequireAccess>} />
          <Route path="/konto/faktury/:id" element={<RequireAccess role="customer"><CustomerInvoice /></RequireAccess>} />
          <Route path="/chat" element={<RequireAccess><Chat /></RequireAccess>} />
          <Route path="/lab4/*" element={<RequireAccess role="admin"><Panel /></RequireAccess>} />
          <Route path="/lab3" element={<Workshop />} />
          <Route path="*" element={<main className="content"><div className="shop-empty">
            <h1>Nie znaleziono strony</h1><Link className="button" to="/">Wróć do sklepu</Link>
          </div></main>} />
        </Routes>
      </Suspense>
    </div>
    <footer className="site-footer">
      <div><Link className="site-brand" to="/"><span aria-hidden="true">W</span>WebStore</Link>
        <NavLink to="/lab3">Pracownia</NavLink></div>
    </footer>
  </div>
}

createRoot(document.getElementById('root')!).render(
  <StrictMode><BrowserRouter><CartProvider><SessionProvider><App /></SessionProvider></CartProvider></BrowserRouter></StrictMode>,
)
