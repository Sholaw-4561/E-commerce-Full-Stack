import { api } from './api.js'
import {
  adaptarLista,
  adaptarProducto,
  adaptarProductoEntrada,
} from './contrato.js'

export async function obtenerProductos({ categoriaId, buscar, signal } = {}) {
  const response = await api.getWithQuery('/api/productos', {
    categoriaId,
    buscar,
  }, { signal })
  return adaptarLista(response, 'productos')
}

export async function obtenerProducto(id, { signal } = {}) {
  return adaptarProducto(await api.get(`/api/productos/${encodeURIComponent(id)}`, { signal }))
}

export async function obtenerProductosAdmin({ signal } = {}) {
  const response = await api.getWithQuery(
    '/api/productos',
    { incluirInactivos: true },
    { signal },
  )
  return adaptarLista(response, 'productos').map(adaptarProducto)
}

export async function crearProducto(producto) {
  return api.post('/api/productos', adaptarProductoEntrada(producto))
}

export async function actualizarProducto(id, producto) {
  return api.put(
    `/api/productos/${encodeURIComponent(id)}`,
    adaptarProductoEntrada(producto),
  )
}

export async function desactivarProducto(id) {
  return api.delete(`/api/productos/${encodeURIComponent(id)}`)
}

export async function activarProducto(id, producto) {
  return actualizarProducto(id, { ...producto, activo: true })
}
