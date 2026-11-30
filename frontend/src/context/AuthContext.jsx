import { useCallback, useEffect, useMemo, useState } from 'react'
import { AUTH_STORAGE_KEY } from '../services/api.js'
import {
  actualizarPerfil as actualizarPerfilApi,
  iniciarSesion as iniciarSesionApi,
  registrarUsuario as registrarUsuarioApi,
} from '../services/authService.js'
import { AuthContext } from './authContext.js'
import { ROLES } from '../utils/constantes.js'

function leerSesionGuardada() {
  if (typeof window === 'undefined') return null

  const stored = window.localStorage.getItem(AUTH_STORAGE_KEY)
  if (!stored) return null

  try {
    const session = JSON.parse(stored)
    if (typeof session?.token === 'string' && session.usuario && typeof session.usuario === 'object') {
      return session
    }
    console.warn('La sesión guardada está incompleta y se eliminará.')
    window.localStorage.removeItem(AUTH_STORAGE_KEY)
    return null
  } catch (error) {
    console.warn('La sesión guardada no pudo restaurarse y se eliminará.', error)
    window.localStorage.removeItem(AUTH_STORAGE_KEY)
    return null
  }
}

function guardarSesion(session) {
  if (typeof window === 'undefined') return

  if (session) {
    // localStorage restaura la sesión tras recargar; un XSS podría leer el JWT, así que se debe escapar/sanitizar todo contenido externo.
    window.localStorage.setItem(AUTH_STORAGE_KEY, JSON.stringify(session))
  } else {
    window.localStorage.removeItem(AUTH_STORAGE_KEY)
  }
}

export function AuthProvider({ children }) {
  const [session, setSession] = useState(leerSesionGuardada)

  useEffect(() => {
    const handleUnauthorized = () => setSession(null)
    window.addEventListener('auth:unauthorized', handleUnauthorized)

    return () => window.removeEventListener('auth:unauthorized', handleUnauthorized)
  }, [])

  useEffect(() => {
    guardarSesion(session)
  }, [session])

  const login = useCallback(async (credentials) => {
    const result = await iniciarSesionApi(credentials)
    if (!result.token) {
      throw new Error('La respuesta de autenticación no contiene un token JWT.')
    }
    if (!result.usuario?.id || !result.usuario?.rol) {
      throw new Error('La respuesta de autenticación no contiene un usuario válido.')
    }

    const nextSession = { token: result.token, usuario: result.usuario }
    setSession(nextSession)
    return nextSession.usuario
  }, [])

  const registro = useCallback(async (user) => {
    const result = await registrarUsuarioApi(user)
    let autenticado = false
    if (result.token) {
      if (!result.usuario?.id || !result.usuario?.rol) {
        throw new Error('La respuesta de registro no contiene un usuario válido.')
      }
      const nextSession = { token: result.token, usuario: result.usuario }
      setSession(nextSession)
      autenticado = true
    }
    return { usuario: result.usuario, autenticado }
  }, [])

  const logout = useCallback(() => {
    setSession(null)
  }, [])

  const actualizarUsuario = useCallback((usuarioActualizado) => {
    setSession((current) => {
      if (!current) return current
      return {
        ...current,
        usuario: { ...current.usuario, ...usuarioActualizado },
      }
    })
  }, [])

  const guardarPerfil = useCallback(async (profile) => {
    const result = await actualizarPerfilApi(profile)
    const usuarioActualizado = { ...profile, ...(result ?? {}) }
    actualizarUsuario(usuarioActualizado)
    return usuarioActualizado
  }, [actualizarUsuario])

  const value = useMemo(() => ({
    usuario: session?.usuario ?? null,
    token: session?.token ?? null,
    cargando: false,
    esAdmin: session?.usuario?.rol === ROLES.ADMINISTRADOR,
    login,
    registro,
    logout,
    actualizarUsuario,
    guardarPerfil,
  }), [session, login, registro, logout, actualizarUsuario, guardarPerfil])

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}
