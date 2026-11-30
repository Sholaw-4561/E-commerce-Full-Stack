import { api } from './api.js'
import { adaptarCategoriaEntrada, adaptarLista } from './contrato.js'

export async function obtenerCategorias({ signal } = {}) {
  const response = await api.get('/api/categorias', { signal })
  return adaptarLista(response, 'categorias')
}

export async function obtenerCategoriasAdmin({ signal } = {}) {
  // TODO: confirmar con backend que admite incluirInactivos=true para el listado administrativo.
  const response = await api.getWithQuery(
    '/api/categorias',
    { incluirInactivos: true },
    { signal },
  )
  return adaptarLista(response, 'categorias')
}

export async function crearCategoria(categoria) {
  return api.post('/api/categorias', adaptarCategoriaEntrada(categoria))
}

export async function actualizarCategoria(id, categoria) {
  return api.put(
    `/api/categorias/${encodeURIComponent(id)}`,
    adaptarCategoriaEntrada(categoria),
  )
}

export async function desactivarCategoria(id) {
  // TODO: confirmar que DELETE desactiva lógicamente y no elimina físicamente la categoría.
  return api.delete(`/api/categorias/${encodeURIComponent(id)}`)
}

export async function activarCategoria(id, categoria) {
  return actualizarCategoria(id, { ...categoria, activa: true })
}
