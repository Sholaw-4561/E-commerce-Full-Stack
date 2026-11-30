import { Link, useNavigate } from 'react-router-dom'
import { useState } from 'react'
import Cargando from '../components/Cargando.jsx'
import MensajeError from '../components/MensajeError.jsx'
import SinDatos from '../components/SinDatos.jsx'
import { useCarrito } from '../context/carritoContext.js'
import formatoMoneda from '../utils/formatoMoneda.js'

function mostrarImporte(value) {
  return value === null ? '—' : formatoMoneda.format(value)
}

function CarritoView() {
  const navigate = useNavigate()
  const [operacionActiva, setOperacionActiva] = useState('')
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
    setOperacionActiva(String(item.id))
    try {
      await cambiarCantidad(item.id, cantidad)
    } catch {
      // El error se muestra desde el estado del carrito compartido.
    } finally {
      setOperacionActiva('')
    }
  }

  const eliminarItem = async (id) => {
    setOperacionActiva(String(id))
    try {
      await eliminar(id)
    } catch {
      // El error se muestra desde el estado del carrito compartido.
    } finally {
      setOperacionActiva('')
    }
  }

  const reintentarCarrito = async () => {
    try {
      await cargarCarrito()
    } catch (loadError) {
      console.error('No se pudo reintentar la carga del carrito.', loadError)
    }
  }

  if (cargando && items.length === 0) return <Cargando mensaje="Cargando carrito..." />

  return (
    <section className="ml-cart-page">
      <div className="ml-cart-topbar">
        <Link className="ml-back-btn" to="/">← Seguir comprando</Link>
      </div>
      {error && <MensajeError mensaje={error} onReintentar={reintentarCarrito} />}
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
                    <div className="ml-cart-item-controls">
                      <div className="ml-qty-box" aria-label={`Cantidad de ${item.nombre}`}>
                        <button
                          type="button"
                          aria-label={`Disminuir cantidad de ${item.nombre}`}
                          disabled={cargando || Boolean(operacionActiva) || item.cantidad <= 1}
                          onClick={() => actualizarCantidad(item, item.cantidad - 1)}
                        >
                          −
                        </button>
                        <span aria-live="polite">{item.cantidad}</span>
                        <button
                          type="button"
                          aria-label={`Aumentar cantidad de ${item.nombre}`}
                          disabled={
                            cargando
                            || Boolean(operacionActiva)
                            || item.stockDisponible === null
                            || item.cantidad >= item.stockDisponible
                          }
                          onClick={() => actualizarCantidad(item, item.cantidad + 1)}
                        >
                          +
                        </button>
                      </div>
                      {item.stockDisponible !== null && (
                        <span className="ml-stock-hint">Disponibles: {item.stockDisponible}</span>
                      )}
                    </div>
                  </div>
                  <div className="ml-cart-item-price">
                    <strong>{mostrarImporte(item.subtotal)}</strong>
                    <button
                      type="button"
                      className="ml-delete-btn"
                      disabled={cargando || Boolean(operacionActiva)}
                      onClick={() => eliminarItem(item.id)}
                    >
                      {operacionActiva === String(item.id) ? 'Procesando...' : 'Eliminar'}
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
            <p className="ml-shipping-note">Envío gratis desde $999.</p>
            <div className="ml-summary-total"><span>Total</span><strong>{mostrarImporte(total)}</strong></div>
            <button
              type="button"
              className="ml-btn-primary ml-btn-full"
              disabled={items.length === 0 || cargando}
              onClick={() => navigate('/checkout')}
            >
              Ir al checkout
            </button>
          </aside>
        </div>
      )}
      {items.length === 0 && !error && (
        <button
          type="button"
          className="ml-btn-primary ml-btn-full checkout-vacio"
          disabled
        >
          Ir al checkout
        </button>
      )}
    </section>
  )
}

export default CarritoView
