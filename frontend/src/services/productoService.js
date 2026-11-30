import { api } from './api.js'
import { adaptarLista, adaptarProducto } from './contrato.js'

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
