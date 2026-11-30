import { useCallback, useEffect, useMemo, useState } from 'react'
import {
  agregarItem,
  cambiarCantidad,
  eliminarItem,
  obtenerCarrito,
} from '../services/carritoService.js'
import { useAuth } from './authContext.js'
import { CarritoContext } from './carritoContext.js'

const EMPTY_CART = {
  items: [],
  subtotal: null,
  costoEnvio: null,
  total: null,
}

export function CarritoProvider({ children }) {
  const { token, cargando: authCargando } = useAuth()
  const [cartState, setCartState] = useState({ token: null, carrito: EMPTY_CART })
  const [loadingToken, setLoadingToken] = useState(null)
  const [errorState, setErrorState] = useState(null)

  const carrito = token && cartState.token === token ? cartState.carrito : EMPTY_CART
  const cargando = Boolean(token && loadingToken === token)
  const error = token && errorState?.token === token ? errorState.message : ''

  const vaciarLocal = useCallback(() => {
    setCartState({ token: null, carrito: EMPTY_CART })
    setErrorState(null)
  }, [])

  const cargarCarrito = useCallback(async () => {
    if (!token) {
      return EMPTY_CART
    }

    setLoadingToken(token)
    setErrorState(null)
    try {
      const nextCart = await obtenerCarrito()
      setCartState({ token, carrito: nextCart })
      return nextCart
    } catch (loadError) {
      setErrorState({ token, message: loadError.message })
      throw loadError
    } finally {
      setLoadingToken((current) => current === token ? null : current)
    }
  }, [token])

  useEffect(() => {
    if (authCargando) return
    if (!token) return

    const timer = window.setTimeout(() => {
      cargarCarrito().catch((loadError) => {
        console.error('No se pudo cargar el carrito.', loadError)
      })
    }, 0)
    return () => window.clearTimeout(timer)
  }, [authCargando, token, cargarCarrito])

  const agregar = useCallback(async (productoId, cantidad = 1) => {
    setErrorState(null)
    try {
      await agregarItem(productoId, cantidad)
      await cargarCarrito()
    } catch (mutationError) {
      setErrorState({ token, message: mutationError.message })
      throw mutationError
    }
  }, [token, cargarCarrito])

  const cambiar = useCallback(async (id, cantidad) => {
    setErrorState(null)
    try {
      await cambiarCantidad(id, cantidad)
      await cargarCarrito()
    } catch (mutationError) {
      setErrorState({ token, message: mutationError.message })
      throw mutationError
    }
  }, [token, cargarCarrito])

  const eliminar = useCallback(async (id) => {
    setErrorState(null)
    try {
      await eliminarItem(id)
      await cargarCarrito()
    } catch (mutationError) {
      setErrorState({ token, message: mutationError.message })
      throw mutationError
    }
  }, [token, cargarCarrito])

  const cantidad = useMemo(
    () => carrito.items.reduce((total, item) => total + item.cantidad, 0),
    [carrito.items],
  )

  const value = useMemo(() => ({
    ...carrito,
    cantidad,
    cargando,
    error,
    cargarCarrito,
    agregar,
    cambiarCantidad: cambiar,
    eliminar,
    vaciarLocal,
  }), [carrito, cantidad, cargando, error, cargarCarrito, agregar, cambiar, eliminar, vaciarLocal])

  return <CarritoContext.Provider value={value}>{children}</CarritoContext.Provider>
}
