import { useEffect, useState } from 'react'
import { Link, useLocation, useParams } from 'react-router-dom'
import Cargando from '../components/Cargando.jsx'
import MensajeError from '../components/MensajeError.jsx'
import SinDatos from '../components/SinDatos.jsx'
import ImagenProducto from '../components/ImagenProducto.jsx'
import { cancelarPedido, obtenerPedido } from '../services/pedidoService.js'
import { CLASES_ESTADO_PEDIDO, ESTADOS_PEDIDO } from '../utils/constantes.js'
import formatearFecha from '../utils/formatoFecha.js'
import formatoMoneda from '../utils/formatoMoneda.js'

function importe(value) {
  return value === null ? '—' : formatoMoneda.format(value)
}

function direccionTexto(direccion) {
  if (!direccion) return 'Dirección no disponible.'
  const interior = direccion.numeroInterior ? `, Int. ${direccion.numeroInterior}` : ''
  return `${direccion.calle} ${direccion.numeroExterior}${interior}, ${direccion.colonia}, ${direccion.ciudad}, ${direccion.estado}, C.P. ${direccion.codigoPostal}`
}

function PedidoDetallePage() {
  const { id } = useParams()
  const location = useLocation()
  const [reintento, setReintento] = useState(0)
  const [resultado, setResultado] = useState(null)
  const [operacion, setOperacion] = useState(false)
  const [errorAccion, setErrorAccion] = useState('')
  const [mensaje, setMensaje] = useState(
    location.state?.confirmacion
      ? `Pedido confirmado${location.state.folio ? `: ${location.state.folio}` : ''}.`
      : '',
  )
  const requestKey = `${id}:${reintento}`
  const cargando = resultado?.key !== requestKey
  const error = resultado?.key === requestKey ? resultado.error : ''
  const pedido = resultado?.key === requestKey ? resultado.pedido : null

  useEffect(() => {
    const controller = new AbortController()
    obtenerPedido(id, { signal: controller.signal })
      .then((pedidoCargado) => setResultado({ key: requestKey, pedido: pedidoCargado, error: '' }))
      .catch((loadError) => {
        if (loadError.name !== 'AbortError') {
          setResultado({
            key: requestKey,
            pedido: null,
            error: loadError.status === 404 ? '' : loadError.message,
          })
        }
      })
    return () => controller.abort()
  }, [id, reintento, requestKey])

  const cancelar = async () => {
    if (!pedido || pedido.estado !== ESTADOS_PEDIDO.PENDIENTE || operacion) return
    if (!window.confirm(`¿Cancelar el pedido ${pedido.folio || `#${pedido.id}`}?`)) return

    setOperacion(true)
    setErrorAccion('')
    setMensaje('')
    try {
      await cancelarPedido(pedido.id)
      setMensaje('El pedido fue cancelado.')
      setReintento((actual) => actual + 1)
    } catch (actionError) {
      setErrorAccion(actionError.message)
    } finally {
      setOperacion(false)
    }
  }

  if (cargando) return <Cargando mensaje="Cargando detalle del pedido..." />
  if (error) {
    return (
      <section className="cliente-page">
        <MensajeError mensaje={error} onReintentar={() => setReintento((actual) => actual + 1)} />
      </section>
    )
  }
  if (!pedido) {
    return <SinDatos mensaje="No se encontró el pedido." />
  }

  return (
    <section className="cliente-page">
      <header className="cliente-page-header">
        <div>
          <span className="etiqueta-seccion">Detalle del pedido</span>
          <h1>{pedido.folio || `Pedido #${pedido.id}`}</h1>
          <p>{formatearFecha(pedido.fecha)}</p>
        </div>
        <Link className="ml-back-btn" to="/pedidos">Volver a mis pedidos</Link>
      </header>

      {mensaje && <p className="form-feedback" role="status">{mensaje}</p>}
      {errorAccion && <MensajeError mensaje={errorAccion} />}

      <div className="pedido-detalle-grid">
        <div className="pedido-detalle-contenido">
          <section className="cliente-card">
            <div className="direccion-card-titulo">
              <h2>Productos</h2>
              <span className={CLASES_ESTADO_PEDIDO[pedido.estado] ?? 'estado-badge'}>
                {pedido.estado || 'Estado no disponible'}
              </span>
            </div>
            {pedido.detalles.length === 0 ? (
              <SinDatos mensaje="El pedido no contiene detalles disponibles." />
            ) : (
              <ul className="pedido-detalles">
                {pedido.detalles.map((detalle, index) => (
                  <li key={`${detalle.productoId}-${index}`}>
                    <ImagenProducto className="imagen-miniatura" src={detalle.imagenUrl} alt="" />
                    <div className="pedido-detalle-producto">
                      <strong>{detalle.nombre}</strong>
                      <span>{detalle.cantidad} × {importe(detalle.precioUnitario)}</span>
                    </div>
                    <strong>{importe(detalle.subtotal)}</strong>
                  </li>
                ))}
              </ul>
            )}
          </section>

          <section className="cliente-card">
            <h2>Entrega</h2>
            <p>{direccionTexto(pedido.direccion)}</p>
            {pedido.direccion?.referencias && (
              <p className="texto-secundario">Referencias: {pedido.direccion.referencias}</p>
            )}
            <p><strong>Método de pago:</strong> {pedido.metodoPago || 'No disponible'}</p>
          </section>
        </div>

        <aside className="cliente-card resumen-checkout">
          <h2>Resumen del pedido</h2>
          <div className="resumen-filas">
            <div><span>Subtotal</span><span>{importe(pedido.subtotal)}</span></div>
            <div><span>Envío</span><span>{importe(pedido.costoEnvio)}</span></div>
          </div>
          <div className="resumen-total"><span>Total</span><strong>{importe(pedido.total)}</strong></div>
          {pedido.estado === ESTADOS_PEDIDO.PENDIENTE && (
            <button
              type="button"
              className="ml-btn-secondary boton-peligro ml-btn-full"
              disabled={operacion}
              onClick={cancelar}
            >
              {operacion ? 'Cancelando...' : 'Cancelar pedido'}
            </button>
          )}
        </aside>
      </div>
    </section>
  )
}

export default PedidoDetallePage
