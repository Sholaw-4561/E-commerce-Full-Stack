import { Link } from 'react-router-dom'
import Cargando from '../components/Cargando.jsx'
import MensajeError from '../components/MensajeError.jsx'
import SinDatos from '../components/SinDatos.jsx'
import { useCarrito } from '../context/carritoContext.js'
import formatoMoneda from '../utils/formatoMoneda.js'

function mostrarImporte(value) {
  return value === null ? '—' : formatoMoneda.format(value)
}

function CarritoView() {
  const {
    items,
    subtotal,
    costoEnvio,
    total,
    cargando,
    error,
    cargarCarrito,
    cambiarCantidad,
    eliminar,
  } = useCarrito()

  const actualizarCantidad = async (item, cantidad) => {
    try {
      await cambiarCantidad(item.id, cantidad)
    } catch {
      // El error se muestra desde el estado del carrito compartido.
    }
  }

  const eliminarItem = async (id) => {
    try {
      await eliminar(id)
    } catch {
      // El error se muestra desde el estado del carrito compartido.
    }
  }

  if (cargando && items.length === 0) return <Cargando mensaje="Cargando carrito..." />

  return (
    <section className="ml-cart-page">
      <div className="ml-cart-topbar">
        <Link className="ml-back-btn" to="/">← Seguir comprando</Link>
      </div>
      {error && <MensajeError mensaje={error} onReintentar={cargarCarrito} />}
      {error && items.length === 0 ? null : items.length === 0 ? (
        <div className="ml-cart-empty-card">
          <div className="ml-cart-empty-icon" aria-hidden="true">🛒</div>
          <h1>Tu carrito está vacío</h1>
          <SinDatos mensaje="Aún no agregas productos al carrito." />
          <Link className="ml-btn-primary" to="/">Descubrir productos</Link>
        </div>
      ) : (
        <div className="ml-cart-layout">
          <div className="ml-card ml-cart-group">
            <div className="ml-cart-group-header"><h1>Carrito</h1></div>
            <ul className="ml-cart-list">
              {items.map((item) => (
                <li key={item.id} className="ml-cart-item">
                  <div className="ml-cart-item-thumb">
                    {item.imagenUrl
                      ? <img src={item.imagenUrl} alt="" />
                      : <span aria-hidden="true">📦</span>}
                  </div>
                  <div className="ml-cart-item-info">
                    <h2>{item.nombre}</h2>
                    <p className="ml-unit-price">{mostrarImporte(item.precioUnitario)} c/u</p>
                    <label className="cantidad-selector">
                      Cantidad
                      <input
                        type="number"
                        min="1"
                        max={item.stockDisponible ?? undefined}
                        value={item.cantidad}
                        onChange={(event) => {
                          const next = Number(event.target.value)
                          if (next > 0 && (item.stockDisponible === null || next <= item.stockDisponible)) {
                            actualizarCantidad(item, next)
                          }
                        }}
                      />
                    </label>
                  </div>
                  <div className="ml-cart-item-price">
                    <strong>{mostrarImporte(item.subtotal)}</strong>
                    <button type="button" className="ml-delete-btn" onClick={() => eliminarItem(item.id)}>
                      Eliminar
                    </button>
                  </div>
                </li>
              ))}
            </ul>
          </div>
          <aside className="ml-card ml-summary-card">
            <h2>Resumen de compra</h2>
            <div className="ml-summary-rows">
              <div className="ml-summary-row"><span>Subtotal</span><span>{mostrarImporte(subtotal)}</span></div>
              <div className="ml-summary-row"><span>Envío</span><span>{mostrarImporte(costoEnvio)}</span></div>
            </div>
            <div className="ml-summary-total"><span>Total</span><strong>{mostrarImporte(total)}</strong></div>
            <Link className="ml-btn-primary ml-btn-full" to="/checkout">Continuar compra</Link>
          </aside>
        </div>
      )}
    </section>
  )
}

export default CarritoView
