import { Outlet, useLocation } from 'react-router-dom'
import { useCarrito } from '../context/carritoContext.js'
import Footer from './Footer.jsx'
import Header from './Header.jsx'
import MensajeError from './MensajeError.jsx'

function Layout() {
  const { error: errorCarrito, cargarCarrito } = useCarrito()
  const location = useLocation()

  return (
    <div className="app">
      <Header />
      {errorCarrito && location.pathname !== '/carrito' && (
        <div className="contenido-principal">
          <MensajeError mensaje={errorCarrito} onReintentar={cargarCarrito} />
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
