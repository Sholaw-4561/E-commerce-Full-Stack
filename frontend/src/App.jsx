import { BrowserRouter, Route, Routes } from 'react-router-dom'
import AdminLayout from './components/AdminLayout.jsx'
import Layout from './components/Layout.jsx'
import RutaAdmin from './components/RutaAdmin.jsx'
import RutaProtegida from './components/RutaProtegida.jsx'
import { AuthProvider } from './context/AuthContext.jsx'
import { CarritoProvider } from './context/CarritoContext.jsx'
import CarritoView from './pages/CarritoView.jsx'
import CheckoutPage from './pages/CheckoutPage.jsx'
import DireccionesPage from './pages/DireccionesPage.jsx'
import HomePage from './pages/HomePage.jsx'
import LoginPage from './pages/LoginPage.jsx'
import NoEncontradoPage from './pages/NoEncontradoPage.jsx'
import PedidoDetallePage from './pages/PedidoDetallePage.jsx'
import PedidosPage from './pages/PedidosPage.jsx'
import PaginaInformativa from './pages/PaginaInformativa.jsx'
import PerfilPage from './pages/PerfilPage.jsx'
import ProductoDetallePage from './pages/ProductoDetallePage.jsx'
import RegistroPage from './pages/RegistroPage.jsx'
import AdminCategoriasPage from './pages/admin/AdminCategoriasPage.jsx'
import AdminPedidosPage from './pages/admin/AdminPedidosPage.jsx'
import AdminProductosPage from './pages/admin/AdminProductosPage.jsx'
import AdminResumenPage from './pages/admin/AdminResumenPage.jsx'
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
                <Route path="checkout" element={<CheckoutPage />} />
                <Route path="pedidos" element={<PedidosPage />} />
                <Route path="pedidos/:id" element={<PedidoDetallePage />} />
                <Route path="direcciones" element={<DireccionesPage />} />
                <Route path="perfil" element={<PerfilPage />} />
                <Route element={<RutaAdmin />}>
                  <Route path="admin" element={<AdminLayout />}>
                    <Route index element={<AdminResumenPage />} />
                    <Route path="productos" element={<AdminProductosPage />} />
                    <Route path="categorias" element={<AdminCategoriasPage />} />
                    <Route path="pedidos" element={<AdminPedidosPage />} />
                  </Route>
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
