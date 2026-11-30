import { BrowserRouter, Route, Routes } from 'react-router-dom'
import Layout from './components/Layout.jsx'
import RutaAdmin from './components/RutaAdmin.jsx'
import RutaProtegida from './components/RutaProtegida.jsx'
import { AuthProvider } from './context/AuthContext.jsx'
import { CarritoProvider } from './context/CarritoContext.jsx'
import CarritoView from './pages/CarritoView.jsx'
import HomePage from './pages/HomePage.jsx'
import LoginPage from './pages/LoginPage.jsx'
import NoEncontradoPage from './pages/NoEncontradoPage.jsx'
import PaginaInformativa from './pages/PaginaInformativa.jsx'
import ProductoDetallePage from './pages/ProductoDetallePage.jsx'
import RegistroPage from './pages/RegistroPage.jsx'
import './App.css'

function App() {
  return (
    <BrowserRouter>
      <AuthProvider>
        <CarritoProvider>
          <Routes>
            <Route element={<Layout />}>
              <Route index element={<HomePage />} />
              <Route path="producto/:id" element={<ProductoDetallePage />} />
              <Route path="login" element={<LoginPage />} />
              <Route path="registro" element={<RegistroPage />} />
              <Route path="403" element={<PaginaInformativa titulo="Acceso denegado" mensaje="No tienes permisos para ver esta página." />} />

              <Route element={<RutaProtegida />}>
                <Route path="carrito" element={<CarritoView />} />
                <Route path="checkout" element={<PaginaInformativa titulo="Checkout" mensaje="Esta pantalla se implementará en la siguiente fase." />} />
                <Route path="pedidos" element={<PaginaInformativa titulo="Mis pedidos" mensaje="El historial de pedidos se implementará en la siguiente fase." />} />
                <Route path="pedidos/:id" element={<PaginaInformativa titulo="Detalle del pedido" mensaje="El detalle del pedido se implementará en la siguiente fase." />} />
                <Route path="direcciones" element={<PaginaInformativa titulo="Direcciones" mensaje="La administración de direcciones se implementará en la siguiente fase." />} />
                <Route path="perfil" element={<PaginaInformativa titulo="Perfil" mensaje="La edición del perfil se implementará en la siguiente fase." />} />
                <Route element={<RutaAdmin />}>
                  <Route path="admin/*" element={<PaginaInformativa titulo="Administración" mensaje="El panel de administración se implementará en la siguiente fase." />} />
                </Route>
              </Route>

              <Route path="*" element={<NoEncontradoPage />} />
            </Route>
          </Routes>
        </CarritoProvider>
      </AuthProvider>
    </BrowserRouter>
  )
}

export default App
