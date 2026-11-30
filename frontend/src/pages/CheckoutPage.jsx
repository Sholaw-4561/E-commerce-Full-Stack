import { useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import Cargando from '../components/Cargando.jsx'
import MensajeError from '../components/MensajeError.jsx'
import SinDatos from '../components/SinDatos.jsx'
import ImagenProducto from '../components/ImagenProducto.jsx'
import { useCarrito } from '../context/carritoContext.js'
import useDirecciones from '../hooks/useDirecciones.js'
import { crearPedido } from '../services/pedidoService.js'
import { OPCIONES_METODO_PAGO } from '../utils/constantes.js'
import formatoMoneda from '../utils/formatoMoneda.js'

function importe(value) {
  return value === null ? '—' : formatoMoneda.format(value)
}

function CheckoutPage() {
  const navigate = useNavigate()
  const carrito = useCarrito()
  const { direcciones, cargando: cargandoDirecciones, error: errorDirecciones, reintentar } = useDirecciones()
  const [direccionId, setDireccionId] = useState('')
  const [metodoPago, setMetodoPago] = useState('')
  const [enviando, setEnviando] = useState(false)
  const [errorCheckout, setErrorCheckout] = useState('')
  const direccionSeleccionada = direcciones.find(
    (direccion) => String(direccion.id) === String(direccionId),
  ) ?? direcciones.find((direccion) => direccion.predeterminada)
  const direccionPedidoId = direccionSeleccionada?.id

  const reintentarCarrito = async () => {
    try {
      await carrito.cargarCarrito()
    } catch (loadError) {
      console.error('No se pudo reintentar la carga del carrito.', loadError)
    }
  }

  const confirmar = async (event) => {
    event.preventDefault()
    if (!direccionSeleccionada || !metodoPago || !carrito.items.length || enviando) return

    setEnviando(true)
    setErrorCheckout('')
    try {
      const pedido = await crearPedido({
        direccionId: direccionPedidoId,
        metodoPago,
      })
      const actualizacionCarrito = carrito.cargarCarrito()
      navigate(`/pedidos/${encodeURIComponent(pedido.id)}`, {
        replace: true,
        state: { confirmacion: true, folio: pedido.folio },
      })
      try {
        await actualizacionCarrito
      } catch (refreshError) {
        console.error('El pedido se creó, pero no se pudo actualizar el carrito.', refreshError)
      }
    } catch (orderError) {
      setErrorCheckout(orderError.message)
      try {
        await carrito.cargarCarrito()
      } catch (refreshError) {
        console.error('No se pudo actualizar el carrito después del error de checkout.', refreshError)
      }
    } finally {
      setEnviando(false)
    }
  }

  if (carrito.cargando || cargandoDirecciones) return <Cargando mensaje="Preparando checkout..." />

  return (
    <section className="cliente-page">
      <header className="cliente-page-header">
        <div>
          <span className="etiqueta-seccion">Compra segura</span>
          <h1>Confirmar pedido</h1>
        </div>
        <Link className="ml-back-btn" to="/carrito">Volver al carrito</Link>
      </header>

      {carrito.error && <MensajeError mensaje={carrito.error} onReintentar={reintentarCarrito} />}
      {errorDirecciones && <MensajeError mensaje={errorDirecciones} onReintentar={reintentar} />}
      {errorCheckout && <MensajeError mensaje={errorCheckout} />}

      {!carrito.error && carrito.items.length === 0 && (
        <div className="cliente-card">
          <SinDatos mensaje="Tu carrito está vacío." />
          <Link className="ml-btn-primary enlace-boton" to="/">Ir al catálogo</Link>
        </div>
      )}

      {!errorDirecciones && direcciones.length === 0 && carrito.items.length > 0 && (
        <div className="cliente-card">
          <SinDatos mensaje="Necesitas agregar una dirección antes de confirmar el pedido." />
          <Link className="ml-btn-primary enlace-boton" to="/direcciones">Agregar dirección</Link>
        </div>
      )}

      {carrito.items.length > 0 && direcciones.length > 0 && (
        <form className="checkout-layout" onSubmit={confirmar}>
          <div className="checkout-pasos">
            <section className="cliente-card">
              <h2>1. Elige la dirección de entrega</h2>
              <div className="opciones-direccion">
                {direcciones.map((direccion) => (
                  <label className="opcion-direccion" key={direccion.id}>
                    <input
                      type="radio"
                      name="direccionId"
                      value={direccion.id}
                      checked={String(direccionPedidoId) === String(direccion.id)}
                      onChange={(event) => {
                        const selected = direcciones.find(
                          (item) => String(item.id) === event.target.value,
                        )
                        if (selected) setDireccionId(selected.id)
                      }}
                    />
                    <span>
                      <strong>{direccion.calle} {direccion.numeroExterior}</strong>
                      <span>{direccion.colonia}, {direccion.ciudad}, {direccion.estado}, C.P. {direccion.codigoPostal}</span>
                      {direccion.predeterminada && <span className="texto-secundario">Predeterminada</span>}
                    </span>
                  </label>
                ))}
              </div>
              <Link to="/direcciones">Administrar direcciones</Link>
            </section>

            <section className="cliente-card">
              <h2>2. Método de pago</h2>
              <div className="opciones-pago">
                {OPCIONES_METODO_PAGO.map((opcion) => (
                  <label className="opcion-pago" key={opcion.valor}>
                    <input
                      type="radio"
                      name="metodoPago"
                      value={opcion.valor}
                      checked={metodoPago === opcion.valor}
                      onChange={(event) => setMetodoPago(event.target.value)}
                    />
                    {opcion.etiqueta}
                  </label>
                ))}
              </div>
            </section>
          </div>

          <aside className="cliente-card resumen-checkout">
            <h2>Resumen de compra</h2>
            <ul className="resumen-productos">
              {carrito.items.map((item) => (
                <li key={item.id}>
                  <ImagenProducto className="imagen-miniatura" src={item.imagenUrl} alt="" />
                  <span>{item.nombre} × {item.cantidad}</span>
                </li>
              ))}
            </ul>
            <div className="resumen-filas">
              <div><span>Subtotal</span><span>{importe(carrito.subtotal)}</span></div>
              <div><span>Envío</span><span>{importe(carrito.costoEnvio)}</span></div>
            </div>
            <p className="texto-secundario">Los importes se confirman al procesar el pedido.</p>
            <div className="resumen-total"><span>Total</span><strong>{importe(carrito.total)}</strong></div>
            <button
              type="submit"
              className="ml-btn-primary ml-btn-full"
              disabled={enviando || !direccionSeleccionada || !metodoPago || carrito.items.length === 0}
            >
              {enviando ? 'Procesando pedido...' : 'Confirmar pedido'}
            </button>
          </aside>
        </form>
      )}
    </section>
  )
}

export default CheckoutPage
