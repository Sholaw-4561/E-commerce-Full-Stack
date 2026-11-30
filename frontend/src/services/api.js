export const AUTH_STORAGE_KEY = 'tech-prime-session'

export function extraerMensajeError(payload, fallback = 'Ocurrió un error inesperado.') {
  if (typeof payload === 'string' && payload.trim()) {
    return payload
  }

  if (payload && typeof payload === 'object') {
    if (typeof payload.mensaje === 'string' && payload.mensaje.trim()) {
      return payload.mensaje
    }

    if (typeof payload.title === 'string' && payload.title.trim()) {
      const validationErrors = Object.values(payload.errors ?? {})
        .flat()
        .filter((message) => typeof message === 'string')

      return validationErrors.length
        ? `${payload.title} ${validationErrors.join(' ')}`
        : payload.title
    }
  }

  return fallback
}

function limpiarSesionPorNoAutorizado() {
  if (typeof window === 'undefined') return

  window.localStorage.removeItem(AUTH_STORAGE_KEY)
  window.dispatchEvent(new Event('auth:unauthorized'))

  if (!window.location.pathname.startsWith('/login')) {
    const returnTo = `${window.location.pathname}${window.location.search}`
    window.location.assign(`/login?returnTo=${encodeURIComponent(returnTo)}`)
  }
}

function leerToken() {
  if (typeof window === 'undefined') return null

  try {
    return JSON.parse(window.localStorage.getItem(AUTH_STORAGE_KEY) || 'null')?.token ?? null
  } catch (error) {
    console.warn('La sesión guardada no es válida y se eliminará.', error)
    window.localStorage.removeItem(AUTH_STORAGE_KEY)
    window.dispatchEvent(new Event('auth:unauthorized'))
    return null
  }
}

async function leerRespuesta(response) {
  if (response.status === 204) return null

  const text = await response.text()
  if (!text) return null

  try {
    return JSON.parse(text)
  } catch {
    return text
  }
}

async function request(path, { method = 'GET', body, headers = {}, signal } = {}) {
  const apiUrl = import.meta.env.VITE_API_URL
  if (!apiUrl) {
    throw new Error('VITE_API_URL no está configurada. Revisa frontend/.env.local.')
  }

  const token = leerToken()
  const requestHeaders = new Headers(headers)

  if (body !== undefined) requestHeaders.set('Content-Type', 'application/json')
  if (token) requestHeaders.set('Authorization', `Bearer ${token}`)

  let response
  try {
    response = await fetch(`${apiUrl.replace(/\/+$/, '')}${path}`, {
      method,
      headers: requestHeaders,
      body: body === undefined ? undefined : JSON.stringify(body),
      signal,
    })
  } catch (error) {
    if (error?.name === 'AbortError') throw error
    throw new Error('No se pudo conectar con el servidor.')
  }

  const payload = await leerRespuesta(response)
  if (response.status === 401) {
    limpiarSesionPorNoAutorizado()
  }

  if (!response.ok) {
    const error = new Error(extraerMensajeError(payload, `Error HTTP ${response.status}.`))
    error.status = response.status
    throw error
  }

  return payload
}

function withQuery(path, params = {}) {
  const query = new URLSearchParams()
  for (const [key, value] of Object.entries(params)) {
    if (value !== undefined && value !== null && value !== '') {
      query.set(key, String(value))
    }
  }
  const suffix = query.toString()
  return suffix ? `${path}?${suffix}` : path
}

export const api = {
  get: (path, options) => request(path, options),
  getWithQuery: (path, params, options) => request(withQuery(path, params), options),
  post: (path, body, options) => request(path, { ...options, method: 'POST', body }),
  put: (path, body, options) => request(path, { ...options, method: 'PUT', body }),
  delete: (path, options) => request(path, { ...options, method: 'DELETE' }),
}
