import { useEffect, useState } from 'react'
import Cargando from '../../components/Cargando.jsx'
import MensajeError from '../../components/MensajeError.jsx'
import SinDatos from '../../components/SinDatos.jsx'
import { actualizarEstadoPedidoAdmin, obtenerPedidosAdmin } from '../../services/adminService.js'
import {
  CLASES_ESTADO_PEDIDO,
  ESTADOS_PEDIDO,
  TRANSICIONES_ESTADO_PEDIDO,
} from '../../utils/constantes.js'
import formatearFecha from '../../utils/formatoFecha.js'
import formatoMoneda from '../../utils/formatoMoneda.js'

const FILTROS_ESTADO = ['', ...Object.values(ESTADOS_PEDIDO)]

function AdminPedidosPage() {
  const [estadoFiltro, setEstadoFiltro] = useState('')
  const [reintento, setReintento] = useState(0)
  const [resultado, setResultado] = useState(null)
  const [selecciones, setSelecciones] = useState({})
  const [operacionId, setOperacionId] = useState('')
  const [errorAccion, setErrorAccion] = useState('')
  const [mensaje, setMensaje] = useState('')
  const cargando = resultado?.key !== `${estadoFiltro}:${reintento}`
  const requestKey = `${estadoFiltro}:${reintento}`
  const error = resultado?.key === requestKey ? resultado.error : ''
  const pedidos = resultado?.key === requestKey ? resultado.pedidos : []

  useEffect(() => {
    const controller = new AbortController()
    obtenerPedidosAdmin(estadoFiltro, { signal: controller.signal })
      .then((pedidosCargados) => {
        const ordenados = [...pedidosCargados].sort(
          (a, b) => new Date(b.fecha).getTime() - new Date(a.fecha).getTime(),
        )
        setResultado({ key: requestKey, pedidos: ordenados, error: '' })
      })
      .catch((loadError) => {
        if (loadError.name !== 'AbortError') {
          setResultado({ key: requestKey, pedidos: [], error: loadError.message })
        }
      })
    return () => controller.abort()
  }, [estadoFiltro, reintento, requestKey])

  const cambiarEstado = async (pedido, estadoSiguiente) => {
    if (!estadoSiguiente) return
    const estadosValidos = TRANSICIONES_ESTADO_PEDIDO[pedido.estado] ?? []
    if (!estadosValidos.includes(estadoSiguiente)) {
      setErrorAccion('La transición seleccionada no está permitida.')
      return
    }

    if (estadoSiguiente === ESTADOS_PEDIDO.CANCELADO) {
      const confirmado = window.confirm(
        `¿Cancelar el pedido ${pedido.folio || `#${pedido.id}`}? Al cancelarlo se devolverá el stock.`,
      )
      if (!confirmado) {
        setSelecciones((actuales) => ({ ...actuales, [pedido.id]: '' }))
        return
      }
    }

    setOperacionId(String(pedido.id))
    setErrorAccion('')
    setMensaje('')
    try {
      await actualizarEstadoPedidoAdmin(pedido.id, estadoSiguiente)
      setMensaje(`El pedido ${pedido.folio || `#${pedido.id}`} cambió a ${estadoSiguiente}.`)
      setReintento((actual) => actual + 1)
    } catch (actionError) {
      setErrorAccion(actionError.message)
    } finally {
      setOperacionId('')
      setSelecciones((actuales) => ({ ...actuales, [pedido.id]: '' }))
    }
  }

  if (cargando) return <Cargando mensaje="Cargando pedidos administrativos..." />

  return (
    <div className="admin-content">
      <header className="admin-page-heading">
        <div>
          <span className="etiqueta-seccion">Ventas</span>
          <h2>Pedidos</h2>
        </div>
        <label className="admin-filtro-estado">
          Filtrar por estado
          <select
            value={estadoFiltro}
            onChange={(event) => {
              setEstadoFiltro(event.target.value)
              setErrorAccion('')
              setMensaje('')
            }}
          >
            <option value="">Todos los estados</option>
            {FILTROS_ESTADO.slice(1).map((estado) => (
              <option key={estado} value={estado}>{estado}</option>
            ))}
          </select>
        </label>
      </header>

      {error && <MensajeError mensaje={error} onReintentar={() => setReintento((actual) => actual + 1)} />}
      {errorAccion && <MensajeError mensaje={errorAccion} />}
      {mensaje && <p className="form-feedback" role="status">{mensaje}</p>}

      {!error && pedidos.length === 0 && (
        <div className="admin-panel">
          <SinDatos mensaje="No hay pedidos para el filtro seleccionado." />
        </div>
      )}

      {!error && pedidos.length > 0 && (
        <div className="admin-table-wrap">
          <table className="admin-table">
            <thead>
              <tr>
                <th scope="col">Cliente</th>
                <th scope="col">Folio</th>
                <th scope="col">Fecha</th>
                <th scope="col">Total</th>
                <th scope="col">Estado</th>
                <th scope="col">Cambiar estado</th>
              </tr>
            </thead>
            <tbody>
              {pedidos.map((pedido) => {
                const transiciones = TRANSICIONES_ESTADO_PEDIDO[pedido.estado] ?? []
                const ocupada = operacionId === String(pedido.id)
                return (
                  <tr key={pedido.id}>
                    <td data-label="Cliente">
                      {pedido.cliente?.nombre || pedido.cliente?.email || 'Cliente no disponible'}
                    </td>
                    <td data-label="Folio">{pedido.folio || `#${pedido.id}`}</td>
                    <td data-label="Fecha">{formatearFecha(pedido.fecha)}</td>
                    <td data-label="Total">
                      {pedido.total === null ? '—' : formatoMoneda.format(pedido.total)}
                    </td>
                    <td data-label="Estado">
                      <span className={CLASES_ESTADO_PEDIDO[pedido.estado] ?? 'estado-badge'}>
                        {pedido.estado || 'Estado no disponible'}
                      </span>
                    </td>
                    <td data-label="Cambiar estado">
                      {transiciones.length === 0 ? (
                        <span className="texto-secundario">Sin acciones disponibles</span>
                      ) : (
                        <select
                          aria-label={`Cambiar estado del pedido ${pedido.folio || pedido.id}`}
                          value={selecciones[pedido.id] ?? ''}
                          disabled={Boolean(operacionId)}
                          onChange={(event) => {
                            const estadoSiguiente = event.target.value
                            setSelecciones((actuales) => ({
                              ...actuales,
                              [pedido.id]: estadoSiguiente,
                            }))
                            cambiarEstado(pedido, estadoSiguiente)
                          }}
                        >
                          <option value="">Selecciona...</option>
                          {transiciones.map((estado) => (
                            <option key={estado} value={estado}>{estado}</option>
                          ))}
                        </select>
                      )}
                      {ocupada && <span className="texto-secundario">Actualizando...</span>}
                    </td>
                  </tr>
                )
              })}
            </tbody>
          </table>
        </div>
      )}
    </div>
  )
}

export default AdminPedidosPage
