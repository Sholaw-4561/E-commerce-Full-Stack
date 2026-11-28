import { useState } from 'react'
import Icon from './Icon.jsx'

const ENVIO_GRATIS_MINIMO = 999
const COSTO_ENVIO_ESTANDAR = 149

function CarritoView({
  carrito,
  productos,
  usuarioActivo,
  direccion,
  formatoMoneda,
  onCambiarCantidad,
  onEliminarProducto,
  onToggleSeleccion,
  onToggleTodos,
  onVaciarCarrito,
  onVolverTienda,
}) {
  const [mensajeDemo, setMensajeDemo] = useState('')

  const itemsDetallados = carrito
    .map((detalle) => {
      const producto = productos.find((p) => p.id === detalle.productoId)
      if (!producto) return null
      return {
        ...detalle,
        producto,
        subtotal: producto.precio * detalle.cantidad,
      }
    })
    .filter(Boolean)

  const todosSeleccionados =
    itemsDetallados.length > 0 && itemsDetallados.every((item) => item.seleccionado)

  const itemsSeleccionados = itemsDetallados.filter((item) => item.seleccionado)

  const cantidadSeleccionada = itemsSeleccionados.reduce(
    (acc, item) => acc + item.cantidad,
    0,
  )

  const subtotalProductos = itemsSeleccionados.reduce(
    (acc, item) => acc + item.subtotal,
    0,
  )

  const envioGratis =
    subtotalProductos === 0 || subtotalProductos >= ENVIO_GRATIS_MINIMO
  const costoEnvio = envioGratis ? 0 : COSTO_ENVIO_ESTANDAR
  const totalFinal = Math.max(subtotalProductos + costoEnvio, 0)

  const progresoEnvio = Math.min(
    (subtotalProductos / ENVIO_GRATIS_MINIMO) * 100,
    100,
  )
  const faltanteEnvioGratis = Math.max(ENVIO_GRATIS_MINIMO - subtotalProductos, 0)

  const handleContinuarCompra = () => {
    if (cantidadSeleccionada === 0) return
    if (!usuarioActivo) {
      setMensajeDemo(
        'Inicia sesión en la sección Cuenta para poder asignar tu dirección de envío.',
      )
      return
    }
    if (!direccion) {
      setMensajeDemo(
        'Asigna tu dirección usando el botón "Enviar a..." en el encabezado antes de continuar.',
      )
      return
    }
    setMensajeDemo(
      `Vista previa lista (sin backend): ${cantidadSeleccionada} producto(s) por ${formatoMoneda.format(totalFinal)} — Envío a ${direccion.calle}, ${direccion.ciudad}, CP ${direccion.codigoPostal}.`,
    )
  }

  return (
    <section className="ml-cart-page" aria-labelledby="titulo-carrito-pagina">
      <div className="ml-cart-topbar">
        <button
          type="button"
          className="ml-back-btn"
          onClick={onVolverTienda}
        >
          ← Seguir comprando
        </button>
      </div>

      {itemsDetallados.length === 0 ? (
        <div className="ml-cart-empty-card">
          <div className="ml-cart-empty-icon">
            <Icon nombre="carrito" />
          </div>
          <h2 id="titulo-carrito-pagina">Tu carrito está vacío</h2>
          <p>Aún no agregas productos a tu carrito.</p>
          <button
            type="button"
            className="ml-btn-primary"
            onClick={onVolverTienda}
          >
            Descubrir productos
          </button>
        </div>
      ) : (
        <div className="ml-cart-layout">
          {/* Columna izquierda: Lista de productos */}
          <div className="ml-cart-items-col">
            <div className="ml-card ml-cart-select-all">
              <label className="ml-checkbox-label">
                <input
                  type="checkbox"
                  checked={todosSeleccionados}
                  onChange={(e) => onToggleTodos(e.target.checked)}
                />
                <span>Todos los productos ({itemsDetallados.length})</span>
              </label>

              <button
                type="button"
                className="ml-link-action"
                onClick={onVaciarCarrito}
              >
                Vaciar carrito
              </button>
            </div>

            <div className="ml-card ml-cart-group">
              <div className="ml-cart-group-header">
                <h2 id="titulo-carrito-pagina">Productos</h2>
                <span className="ml-group-address">
                  {direccion ? `Enviar a CP ${direccion.codigoPostal}` : 'Sin dirección asignada'}
                </span>
              </div>

              <ul className="ml-cart-list">
                {itemsDetallados.map(({ producto, cantidad, seleccionado, subtotal }) => (
                  <li key={producto.id} className="ml-cart-item">
                    <div className="ml-cart-item-check">
                      <input
                        type="checkbox"
                        checked={seleccionado}
                        onChange={() => onToggleSeleccion(producto.id)}
                        aria-label={`Seleccionar ${producto.nombre}`}
                      />
                    </div>

                    <div className="ml-cart-item-thumb" aria-hidden="true">
                      <img src={producto.imagen} alt="" />
                    </div>

                    <div className="ml-cart-item-info">
                      <div className="ml-cart-item-top">
                        <div>
                          <h3>{producto.nombre}</h3>
                          <p className="ml-cart-item-cat">{producto.categoria}</p>
                        </div>
                        <button
                          type="button"
                          className="ml-delete-btn"
                          onClick={() => onEliminarProducto(producto.id)}
                          aria-label={`Eliminar ${producto.nombre} del carrito`}
                          title="Eliminar"
                        >
                          Eliminar
                        </button>
                      </div>

                      <div className="ml-cart-item-controls">
                        <div className="ml-qty-box">
                          <button
                            type="button"
                            onClick={() => onCambiarCantidad(producto.id, cantidad - 1)}
                            aria-label={`Disminuir cantidad de ${producto.nombre}`}
                          >
                            −
                          </button>
                          <span aria-live="polite">{cantidad}</span>
                          <button
                            type="button"
                            onClick={() => onCambiarCantidad(producto.id, cantidad + 1)}
                            disabled={cantidad >= producto.stock}
                            aria-label={`Aumentar cantidad de ${producto.nombre}`}
                          >
                            +
                          </button>
                        </div>

                        <span className="ml-stock-hint">
                          {producto.stock - cantidad} disponibles
                        </span>
                      </div>
                    </div>

                    <div className="ml-cart-item-price">
                      <span className="ml-unit-price">
                        {formatoMoneda.format(producto.precio)} c/u
                      </span>
                      <strong>{formatoMoneda.format(subtotal)}</strong>
                    </div>
                  </li>
                ))}
              </ul>

              {/* Barra de progreso de envío gratis */}
              <div className="ml-shipping-footer">
                <div className="ml-shipping-row">
                  <span>Envío</span>
                  {envioGratis ? (
                    <span className="ml-free-text">Gratis</span>
                  ) : (
                    <span>{formatoMoneda.format(costoEnvio)}</span>
                  )}
                </div>
                <div className="ml-progress-track" aria-hidden="true">
                  <div
                    className="ml-progress-fill"
                    style={{ width: `${progresoEnvio}%` }}
                  />
                </div>
                <p className="ml-shipping-note">
                  {envioGratis
                    ? '¡Tienes envío gratis en tu compra!'
                    : `Agrega ${formatoMoneda.format(faltanteEnvioGratis)} más para obtener envío gratis.`}
                </p>
              </div>
            </div>
          </div>

          {/* Columna derecha: Resumen de compra */}
          <aside className="ml-cart-summary-col" aria-label="Resumen de compra">
            <div className="ml-card ml-summary-card">
              <h2>Resumen de compra</h2>

              <div className="ml-summary-rows">
                <div className="ml-summary-row">
                  <span>Productos ({cantidadSeleccionada})</span>
                  <span>{formatoMoneda.format(subtotalProductos)}</span>
                </div>

                <div className="ml-summary-row">
                  <span>Envío</span>
                  <span className={envioGratis ? 'ml-free-text' : ''}>
                    {envioGratis ? 'Gratis' : formatoMoneda.format(costoEnvio)}
                  </span>
                </div>
              </div>

              <div className="ml-summary-total">
                <span>Total</span>
                <strong>{formatoMoneda.format(totalFinal)}</strong>
              </div>

              {envioGratis && cantidadSeleccionada > 0 && (
                <p className="ml-summary-savings">Envío gratis incluido</p>
              )}

              <button
                type="button"
                className="ml-btn-primary ml-btn-full"
                disabled={cantidadSeleccionada === 0}
                onClick={handleContinuarCompra}
              >
                Continuar ({cantidadSeleccionada})
              </button>

              {mensajeDemo && (
                <p className="ml-demo-feedback" role="status">
                  {mensajeDemo}
                </p>
              )}
            </div>
          </aside>
        </div>
      )}
    </section>
  )
}

export default CarritoView
