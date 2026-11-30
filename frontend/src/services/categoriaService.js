import { api } from './api.js'
import { adaptarLista } from './contrato.js'

export async function obtenerCategorias({ signal } = {}) {
  const response = await api.get('/api/categorias', { signal })
  return adaptarLista(response, 'categorias')
}
