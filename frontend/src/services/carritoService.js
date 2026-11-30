import { api } from './api.js'
import { adaptarCarrito } from './contrato.js'

export async function obtenerCarrito() {
  return adaptarCarrito(await api.get('/api/carrito'))
}

export async function agregarItem(productoId, cantidad) {
  return api.post('/api/carrito/items', { productoId, cantidad })
}

export async function cambiarCantidad(id, cantidad) {
  return api.put(`/api/carrito/items/${encodeURIComponent(id)}`, { cantidad })
}

export async function eliminarItem(id) {
  return api.delete(`/api/carrito/items/${encodeURIComponent(id)}`)
}
