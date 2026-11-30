import { useCallback, useEffect, useState } from 'react'
import { obtenerDirecciones } from '../services/direccionService.js'

export default function useDirecciones() {
  const [intento, setIntento] = useState(0)
  const [resultado, setResultado] = useState(null)
  const cargando = resultado?.intento !== intento

  useEffect(() => {
    const controller = new AbortController()

    obtenerDirecciones({ signal: controller.signal })
      .then((direcciones) => setResultado({ intento, direcciones, error: '' }))
      .catch((error) => {
        if (error.name !== 'AbortError') {
          setResultado({ intento, direcciones: [], error: error.message })
        }
      })

    return () => controller.abort()
  }, [intento])

  const reintentar = useCallback(() => setIntento((actual) => actual + 1), [])
  const actual = resultado?.intento === intento ? resultado : null

  return {
    direcciones: actual?.direcciones ?? [],
    cargando,
    error: actual?.error ?? '',
    reintentar,
  }
}
