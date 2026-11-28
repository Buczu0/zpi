import { useRef, useState } from 'react'
import type { FormEvent } from 'react'
import { Alert, Button, Stack, TextField, ThemeProvider, createTheme } from '@mui/material'
import { BrowserRouter, Link, NavLink, Navigate, Outlet, Route, Routes, useLocation } from 'react-router'
import { errorText, SessionProvider, useSession } from './api'
import { resourceKeys, resourcePath, resources } from './models'
import { DeletePage, DetailPage, EditPage, ListPage } from './views'
import './lab4.css'

const theme = createTheme({
  palette: {
    primary: { main: '#285947' },
    error: { main: '#a23e35' },
    text: { primary: '#182822', secondary: '#52645b' },
  },
  shape: { borderRadius: 8 },
  typography: {
    fontFamily: 'Inter, system-ui, sans-serif',
    button: { textTransform: 'none', fontWeight: 650 },
  },
  components: {
    MuiButton: { defaultProps: { disableElevation: true } },
    MuiTextField: { defaultProps: { size: 'small' } },
  },
})

function Brand() {
  return <a className="l4-brand" aria-label="WebStore — strona główna" href="/">
    <span aria-hidden="true">W</span>WebStore
  </a>
}

function LoginPage() {
  const { login, notice } = useSession()
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)
  const submitting = useRef(false)
  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    if (submitting.current) return
    submitting.current = true
    setBusy(true)
    setError('')
    try { await login(email, password) }
    catch (failure) { setError(errorText(failure)); setPassword('') }
    finally { submitting.current = false; setBusy(false) }
  }
  return <div className="l4-login">
    <header><Brand /><a href="/lab3">Ćwiczenia Lab3</a></header>
    <main className="l4-login-main">
      <form className="l4-login-card" onSubmit={submit}>
        <div><p>Panel administratora</p><h1>Zaloguj się</h1></div>
        {notice && !error && <Alert severity="info">{notice}</Alert>}
        {error && <Alert severity="error">{error}</Alert>}
        <Stack spacing={2}>
          <TextField required label="E-mail" type="email" autoComplete="username" value={email}
            onChange={e => setEmail(e.target.value)} />
          <TextField required label="Hasło" type="password" autoComplete="current-password" value={password}
            onChange={e => setPassword(e.target.value)} />
          <Button size="large" variant="contained" type="submit" disabled={busy}>{busy ? 'Logowanie…' : 'Zaloguj się'}</Button>
        </Stack>
      </form>
    </main>
  </div>
}

function Lab4Layout() {
  const { session, logout } = useSession()
  const location = useLocation()
  if (!session) return <LoginPage />
  return <div className="l4-shell">
    <aside className="l4-rail">
      <Brand />
      <nav aria-label="Zasoby panelu">
        {resourceKeys.map(resource => <NavLink key={resource} to={resourcePath(resource)}>{resources[resource].name}</NavLink>)}
      </nav>
      <a className="l4-lab-link" href="/lab3">Ćwiczenia Lab3 <span aria-hidden="true">↗</span></a>
    </aside>
    <div className="l4-workspace">
      <header className="l4-top"><span>Panel administratora</span><Button onClick={logout} variant="outlined">Wyloguj</Button></header>
      <main className="l4-main" key={location.pathname}><Outlet /></main>
    </div>
  </div>
}

function MissingPage() {
  return <><h1>Nie znaleziono widoku</h1><Button component={Link} to="/lab4">Wróć do panelu</Button></>
}

export default function Lab4App() {
  return <ThemeProvider theme={theme}>
    <div className="l4">
      <BrowserRouter>
        <SessionProvider>
          <Routes>
            <Route path="/lab4" element={<Lab4Layout />}>
              <Route index element={<Navigate to={resourcePath('adresy')} replace />} />
              {resourceKeys.map(resource => <Route path={resource} key={resource}>
                <Route index element={<ListPage resource={resource} />} />
                <Route path="dodaj" element={<EditPage resource={resource} creating />} />
                <Route path=":id/edycja" element={<EditPage resource={resource} />} />
                <Route path=":id/usun" element={<DeletePage resource={resource} />} />
                {(resource === 'zamowienia' || resource === 'faktury' || resource === 'sklepy') &&
                  <Route path=":id" element={<DetailPage resource={resource} />} />}
              </Route>)}
              <Route path="*" element={<MissingPage />} />
            </Route>
          </Routes>
        </SessionProvider>
      </BrowserRouter>
    </div>
  </ThemeProvider>
}
