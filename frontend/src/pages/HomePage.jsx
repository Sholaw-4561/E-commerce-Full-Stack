import { useEffect, useMemo, useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import { useCarrito } from '../context/carritoContext.js'
import { obtenerCategorias } from '../services/categoriaService.js'
import { obtenerProductos } from '../services/productoService.js'
import BannerInteractivo from '../components/BannerInteractivo.jsx'
import Cargando from '../components/Cargando.jsx'
import Hero from '../components/Hero.jsx'
import MensajeError from '../components/MensajeError.jsx'
import ProductCard from '../components/ProductCard.jsx'
import SinDatos from '../components/SinDatos.jsx'

function HomePage() {
  const [searchParams] = useSearchParams()
  const buscar = searchParams.get('buscar') ?? ''
  const [buscarDebounced, setBuscarDebounced] = useState(buscar)
  const [categoriaId, setCategoriaId] = useState('')
  const [categorias, setCategorias] = useState([])
  const [productos, setProductos] = useState([])
  const [categoriasCargadas, setCategoriasCargadas] = useState(null)
  const [categoriaError, setCategoriaError] = useState(null)
  const [productosCargados, setProductosCargados] = useState(null)
  const [productoError, setProductoError] = useState(null)
  const [errorAgregar, setErrorAgregar] = useState('')
  const [reintentoCategorias, setReintentoCategorias] = useState(0)
  const [reintentoProductos, setReintentoProductos] = useState(0)
  const { agregar } = useCarrito()
  const productRequestKey = `${categoriaId}|${buscarDebounced}|${reintentoProductos}`
  const cargandoCategorias = categoriasCargadas !== reintentoCategorias
  const cargandoProductos = productosCargados !== productRequestKey
  const errorCategorias = categoriaError?.attempt === reintentoCategorias
    ? categoriaError.message
    : ''
  const errorProductos = productoError?.key === productRequestKey
    ? productoError.message
    : ''

  useEffect(() => {
    const timer = window.setTimeout(() => setBuscarDebounced(buscar.trim()), 400)
    return () => window.clearTimeout(timer)
  }, [buscar])

  useEffect(() => {
    const controller = new AbortController()

    obtenerCategorias({ signal: controller.signal })
      .then((result) => {
        setCategorias(result.filter((category) => category.activa))
        setCategoriasCargadas(reintentoCategorias)
      })
      .catch((error) => {
        if (error.name !== 'AbortError') {
          setCategoriaError({ attempt: reintentoCategorias, message: error.message })
          setCategoriasCargadas(reintentoCategorias)
        }
      })

    return () => controller.abort()
  }, [reintentoCategorias])

  useEffect(() => {
    const controller = new AbortController()

    obtenerProductos({
      categoriaId,
      buscar: buscarDebounced,
      signal: controller.signal,
    })
      .then((result) => {
        setProductos(result.filter((product) => product.activo))
        setProductosCargados(productRequestKey)
      })
      .catch((error) => {
        if (error.name !== 'AbortError') {
          setProductoError({ key: productRequestKey, message: error.message })
          setProductosCargados(productRequestKey)
        }
      })

    return () => controller.abort()
  }, [categoriaId, buscarDebounced, reintentoProductos, productRequestKey])

  const categoriasPorId = useMemo(
    () => new Map(categorias.map((category) => [String(category.id), category.nombre])),
    [categorias],
  )

  const handleAgregar = async (productoId) => {
    setErrorAgregar('')
    try {
      await agregar(productoId, 1)
    } catch (error) {
      setErrorAgregar(error.message)
    }
  }

  return (
    <>
      <Hero
        descripcion="Explora computadoras, audio y accesorios para tu espacio de trabajo o juego."
        numeroProductosDisponibles={productos.length}
      />
      <BannerInteractivo />

      <section id="categoria" className="catalogo">
        <div className="seccion-encabezado">
          <div>
            <span className="etiqueta-seccion">Catálogo</span>
            <h2>Productos destacados</h2>
          </div>
          <label className="filtro-categoria">
            Categoría
            <select
              value={categoriaId}
              onChange={(event) => setCategoriaId(event.target.value)}
              disabled={cargandoCategorias || Boolean(errorCategorias)}
            >
              <option value="">Todas</option>
              {categorias.map((category) => (
                <option key={category.id} value={category.id}>{category.nombre}</option>
              ))}
            </select>
          </label>
        </div>

        {errorCategorias && (
          <MensajeError
            mensaje={`No se pudieron cargar las categorías: ${errorCategorias}`}
            onReintentar={() => setReintentoCategorias((count) => count + 1)}
          />
        )}
        {errorAgregar && <MensajeError mensaje={errorAgregar} />}
        {cargandoCategorias && <Cargando mensaje="Cargando categorías..." />}
        {!cargandoCategorias && !errorCategorias && categorias.length === 0 && (
          <SinDatos mensaje="No hay categorías activas." />
        )}

        <div id="productos" className="catalogo-grid">
          {cargandoProductos ? (
            <Cargando mensaje="Cargando productos..." />
          ) : errorProductos ? (
            <MensajeError
              mensaje={errorProductos}
              onReintentar={() => setReintentoProductos((count) => count + 1)}
            />
          ) : productos.length === 0 ? (
            <SinDatos mensaje="No se encontraron productos." />
          ) : (
            productos.map((producto) => (
              <ProductCard
                key={producto.id}
                producto={producto}
                categoria={categoriasPorId.get(String(producto.categoriaId))}
                onAgregar={handleAgregar}
              />
            ))
          )}
        </div>
      </section>
    </>
  )
}

export default HomePage
