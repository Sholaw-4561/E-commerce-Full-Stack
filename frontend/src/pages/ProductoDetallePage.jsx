import { useEffect, useState } from 'react'
import { useLocation, useNavigate, useParams } from 'react-router-dom'
import Cargando from '../components/Cargando.jsx'
import MensajeError from '../components/MensajeError.jsx'
import SinDatos from '../components/SinDatos.jsx'
import { useAuth } from '../context/authContext.js'
import { useCarrito } from '../context/carritoContext.js'
import { obtenerProducto } from '../services/productoService.js'
import formatoMoneda from '../utils/formatoMoneda.js'

function ProductoDetallePage() {
  const { id } = useParams()
  const { usuario } = useAuth()
  const { agregar } = useCarrito()
  const location = useLocation()
  const navigate = useNavigate()
  const [cantidad, setCantidad] = useState(1)
  const [reintento, setReintento] = useState(0)
  const [mensaje, setMensaje] = useState('')
  const requestKey = `${id}:${reintento}`
  const [resultado, setResultado] = useState(null)
  const cargando = resultado?.key !== requestKey
  const error = resultado?.key === requestKey ? resultado.error : ''
  const producto = resultado?.key === requestKey ? resultado.producto : null

  useEffect(() => {
    const controller = new AbortController()

    obtenerProducto(id, { signal: controller.signal })
      .then((result) => {
        setResultado({
          key: requestKey,
          producto: result?.activo ? result : null,
          error: '',
        })
      })
      .catch((loadError) => {
        if (loadError.name !== 'AbortError') {
          setResultado({ key: requestKey, producto: null, error: loadError.message })
        }
      })

    return () => controller.abort()
  }, [id, reintento, requestKey])

  const handleAgregar = async () => {
    if (!usuario) {
      navigate('/login', { state: { from: location } })
      return
    }

    setMensaje('')
    try {
      await agregar(producto.id, cantidad)
      setMensaje('Producto agregado al carrito.')
    } catch (addError) {
      setMensaje(addError.message)
    }
  }

  if (cargando) return <Cargando mensaje="Cargando producto..." />
  if (error) {
    return <MensajeError mensaje={error} onReintentar={() => setReintento((count) => count + 1)} />
  }
  if (!producto) return <SinDatos mensaje="El producto no está disponible." />

  const agotado = producto.stock <= 0

  return (
    <section className="detalle-producto">
      <div className="detalle-imagen">
        {producto.imagenUrl
          ? <img src={producto.imagenUrl} alt={producto.nombre} />
          : <span aria-hidden="true">📦</span>}
      </div>
      <div className="detalle-info">
        <span className="etiqueta-seccion">Producto</span>
        <h1>{producto.nombre}</h1>
        <p>{producto.descripcion}</p>
        <strong className="detalle-precio">{formatoMoneda.format(producto.precio)}</strong>
        <p className={agotado ? 'producto-stock agotado' : 'producto-stock disponible'}>
          {agotado ? 'Agotado' : `Stock disponible: ${producto.stock}`}
        </p>
        <label className="cantidad-selector">
          Cantidad
          <input
            type="number"
            min="1"
            max={producto.stock}
            value={cantidad}
            disabled={agotado}
            onChange={(event) => {
              const next = Number(event.target.value)
              setCantidad(Math.max(1, Math.min(next || 1, producto.stock)))
            }}
          />
        </label>
        <button
          type="button"
          className="ml-btn-primary"
          disabled={agotado}
          onClick={handleAgregar}
        >
          Agregar al carrito
        </button>
        {mensaje && <p className="form-feedback" role="status">{mensaje}</p>}
      </div>
    </section>
  )
}

export default ProductoDetallePage
