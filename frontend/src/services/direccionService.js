import { api } from './api.js'
import { adaptarDireccion, adaptarDireccionEntrada, adaptarLista } from './contrato.js'

export async function obtenerDirecciones({ signal } = {}) {
  const response = await api.get('/api/direcciones', { signal })
  return adaptarLista(response, 'direcciones').map(adaptarDireccion)
}

export async function crearDireccion(direccion) {
  return api.post('/api/direcciones', adaptarDireccionEntrada(direccion))
}

export async function actualizarDireccion(id, direccion) {
  return api.put(
    `/api/direcciones/${encodeURIComponent(id)}`,
    adaptarDireccionEntrada(direccion),
  )
}

export async function eliminarDireccion(id) {
  return api.delete(`/api/direcciones/${encodeURIComponent(id)}`)
}
