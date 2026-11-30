import { api } from './api.js'
import { adaptarLista, adaptarPedido } from './contrato.js'

export async function obtenerPedidos({ signal } = {}) {
  const response = await api.get('/api/pedidos', { signal })
  return adaptarLista(response, 'pedidos').map(adaptarPedido)
}

export async function obtenerPedido(id, { signal } = {}) {
  return adaptarPedido(await api.get(`/api/pedidos/${encodeURIComponent(id)}`, { signal }))
}

export async function crearPedido({ direccionId, metodoPago }) {
  return adaptarPedido(await api.post('/api/pedidos', { direccionId, metodoPago }))
}

export async function cancelarPedido(id) {
  return api.put(`/api/pedidos/${encodeURIComponent(id)}/cancelar`)
}
