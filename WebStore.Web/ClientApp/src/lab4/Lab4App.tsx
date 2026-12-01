import { ThemeProvider, createTheme } from '@mui/material'
import { Link, NavLink, Navigate, Outlet, Route, Routes, useLocation } from 'react-router'
import { resourceKeys, resourcePath, resources } from './models'
import { DeletePage, DetailPage, EditPage, ListPage, StockPage } from './views'
import './lab4.css'

const theme = createTheme({
  palette: {
    primary: { main: '#275b45' },
    error: { main: '#a23e35' },
    text: { primary: '#19372a', secondary: '#506659' },
  },
  shape: { borderRadius: 10 },
  typography: { fontFamily: '"Segoe UI", system-ui, sans-serif', button: { textTransform: 'none', fontWeight: 650 } },
  components: {
    MuiButton: { defaultProps: { disableElevation: true } },
    MuiTextField: { defaultProps: { size: 'small' } },
  },
})

function PanelLayout() {
  const location = useLocation()
  return <div className="l4-shell">
    <aside className="l4-rail">
      <strong>Panel administratora</strong>
      <nav aria-label="Zasoby panelu">
        {resourceKeys.map(resource => <NavLink key={resource} to={resourcePath(resource)}>{resources[resource].name}</NavLink>)}
      </nav>
    </aside>
    <div className="l4-workspace">
      <main className="l4-main" key={location.pathname}><Outlet /></main>
    </div>
  </div>
}

function MissingPage() {
  return <><h1>Nie znaleziono widoku</h1><Link className="button" to="/lab4">Wróć do panelu</Link></>
}

export default function Lab4App() {
  return <ThemeProvider theme={theme}>
    <div className="l4">
      <Routes>
        <Route element={<PanelLayout />}>
          <Route index element={<Navigate to={resourcePath('produkty')} replace />} />
          {resourceKeys.map(resource => <Route path={resource} key={resource}>
            <Route index element={<ListPage resource={resource} />} />
            <Route path="dodaj" element={<EditPage resource={resource} creating />} />
            <Route path=":id/edycja" element={<EditPage resource={resource} />} />
            <Route path=":id/usun" element={<DeletePage resource={resource} />} />
            {resource === 'produkty' && <Route path=":id/stan" element={<StockPage />} />}
            {(resource === 'zamowienia' || resource === 'faktury' || resource === 'sklepy') &&
              <Route path=":id" element={<DetailPage resource={resource} />} />}
          </Route>)}
          <Route path="*" element={<MissingPage />} />
        </Route>
      </Routes>
    </div>
  </ThemeProvider>
}
