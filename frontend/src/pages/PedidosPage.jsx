import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import Cargando from '../components/Cargando.jsx'
import MensajeError from '../components/MensajeError.jsx'
import SinDatos from '../components/SinDatos.jsx'
import { obtenerPedidos } from '../services/pedidoService.js'
import { ESTADOS_PEDIDO } from '../utils/constantes.js'
import formatearFecha from '../utils/formatoFecha.js'
import formatoMoneda from '../utils/formatoMoneda.js'

function claseEstado(estado) {
  if (estado === ESTADOS_PEDIDO.ENTREGADO) return 'estado-badge estado-badge-exito'
  if (estado === ESTADOS_PEDIDO.CANCELADO) return 'estado-badge estado-badge-cancelado'
  if (estado === ESTADOS_PEDIDO.ENVIADO) return 'estado-badge estado-badge-envio'
  if (estado === ESTADOS_PEDIDO.PAGADO) return 'estado-badge estado-badge-pagado'
  return 'estado-badge estado-badge-pendiente'
}

function PedidosPage() {
  const [reintento, setReintento] = useState(0)
  const [resultado, setResultado] = useState(null)
  const cargando = resultado?.reintento !== reintento
  const error = resultado?.reintento === reintento ? resultado.error : ''
  const pedidos = resultado?.reintento === reintento ? resultado.pedidos : []

  useEffect(() => {
    const controller = new AbortController()
    obtenerPedidos({ signal: controller.signal })
      .then((pedidosCargados) => {
        const ordenados = [...pedidosCargados].sort(
          (a, b) => new Date(b.fecha).getTime() - new Date(a.fecha).getTime(),
        )
        setResultado({ reintento, pedidos: ordenados, error: '' })
      })
      .catch((loadError) => {
        if (loadError.name !== 'AbortError') {
          setResultado({ reintento, pedidos: [], error: loadError.message })
        }
      })
    return () => controller.abort()
  }, [reintento])

  if (cargando) return <Cargando mensaje="Cargando tus pedidos..." />

  return (
    <section className="cliente-page">
      <header className="cliente-page-header">
        <div>
          <span className="etiqueta-seccion">Mi cuenta</span>
          <h1>Mis pedidos</h1>
        </div>
        <Link className="ml-back-btn" to="/">Seguir comprando</Link>
      </header>
      {error && <MensajeError mensaje={error} onReintentar={() => setReintento((actual) => actual + 1)} />}
      {!error && pedidos.length === 0 && (
        <div className="cliente-card">
          <SinDatos mensaje="Aún no tienes pedidos." />
          <Link className="ml-btn-primary enlace-boton" to="/">Explorar el catálogo</Link>
        </div>
      )}
      {!error && pedidos.length > 0 && (
        <div className="pedidos-lista">
          {pedidos.map((pedido) => (
            <article className="cliente-card pedido-lista-item" key={pedido.id}>
              <div>
                <span className="texto-secundario">Pedido</span>
                <h2>{pedido.folio || `#${pedido.id}`}</h2>
                <p>{formatearFecha(pedido.fecha)}</p>
              </div>
              <span className={claseEstado(pedido.estado)}>{pedido.estado || 'Estado no disponible'}</span>
              <strong>{pedido.total === null ? '—' : formatoMoneda.format(pedido.total)}</strong>
              <Link to={`/pedidos/${encodeURIComponent(pedido.id)}`}>Ver detalle</Link>
            </article>
          ))}
        </div>
      )}
    </section>
  )
}

export default PedidosPage
