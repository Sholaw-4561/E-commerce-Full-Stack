import { api } from './api.js'
import {
  adaptarLista,
  adaptarPedidoAdmin,
  adaptarResumenAdmin,
} from './contrato.js'

export async function obtenerResumenAdmin({ signal } = {}) {
  return adaptarResumenAdmin(await api.get('/api/admin/resumen', { signal }))
}

export async function obtenerPedidosAdmin(estado = '', { signal } = {}) {
  const response = await api.getWithQuery(
    '/api/admin/pedidos',
    { estado },
    { signal },
  )
  return adaptarLista(response, 'pedidos').map(adaptarPedidoAdmin)
}

export async function actualizarEstadoPedidoAdmin(id, estado) {
  return api.put(
    `/api/admin/pedidos/${encodeURIComponent(id)}/estado`,
    { estado },
  )
}
