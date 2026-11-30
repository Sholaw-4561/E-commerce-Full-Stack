import { api } from './api.js'
import { adaptarRespuestaAuth, adaptarUsuario } from './contrato.js'

export async function iniciarSesion(credentials) {
  const response = await api.post('/api/auth/login', credentials)
  return adaptarRespuestaAuth(response)
}

export async function registrarUsuario(user) {
  const response = await api.post('/api/auth/registro', user)
  return adaptarRespuestaAuth(response)
}

export async function obtenerPerfil({ signal } = {}) {
  const response = await api.get('/api/auth/perfil', { signal })
  return adaptarUsuario(response)
}

export async function actualizarPerfil(profile, { signal } = {}) {
  const response = await api.put('/api/auth/perfil', profile, { signal })
  return response === null ? null : adaptarUsuario(response)
}
