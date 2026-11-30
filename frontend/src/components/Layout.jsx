import { Outlet, useLocation } from 'react-router-dom'
import { useCarrito } from '../context/carritoContext.js'
import Footer from './Footer.jsx'
import Header from './Header.jsx'
import MensajeError from './MensajeError.jsx'

function Layout() {
  const { error: errorCarrito, cargarCarrito } = useCarrito()
  const location = useLocation()
  const esRutaAdmin = location.pathname.startsWith('/admin')

  const reintentarCarrito = async () => {
    try {
      await cargarCarrito()
    } catch (error) {
      console.error('No se pudo reintentar la carga del carrito.', error)
    }
  }

  return (
    <div className="app">
      <Header />
      {errorCarrito && !esRutaAdmin && !['/carrito', '/checkout'].includes(location.pathname) && (
        <div className="contenido-principal">
          <MensajeError mensaje={errorCarrito} onReintentar={reintentarCarrito} />
        </div>
      )}
      <main className="contenido-principal">
        <Outlet />
      </main>
      <Footer nombreTienda="TECH PRIME" />
    </div>
  )
}

export default Layout
