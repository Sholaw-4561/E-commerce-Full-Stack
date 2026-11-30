import { useEffect, useMemo, useState } from 'react'
import FormularioProducto from '../../components/FormularioProducto.jsx'
import Cargando from '../../components/Cargando.jsx'
import MensajeError from '../../components/MensajeError.jsx'
import SinDatos from '../../components/SinDatos.jsx'
import ImagenProducto from '../../components/ImagenProducto.jsx'
import {
  actualizarProducto,
  activarProducto,
  crearProducto,
  desactivarProducto,
  obtenerProductosAdmin,
} from '../../services/productoService.js'
import { obtenerCategoriasAdmin } from '../../services/categoriaService.js'
import formatoMoneda from '../../utils/formatoMoneda.js'

const SIN_CATEGORIAS = []

function AdminProductosPage() {
  const [reintento, setReintento] = useState(0)
  const [resultado, setResultado] = useState(null)
  const [mostrarFormulario, setMostrarFormulario] = useState(false)
  const [productoEditando, setProductoEditando] = useState(null)
  const [enviando, setEnviando] = useState(false)
  const [operacionId, setOperacionId] = useState('')
  const [errorAccion, setErrorAccion] = useState('')
  const [mensaje, setMensaje] = useState('')
  const cargando = resultado?.reintento !== reintento
  const error = resultado?.reintento === reintento ? resultado.error : ''
  const productos = resultado?.reintento === reintento ? resultado.productos : []
  const categorias = resultado?.reintento === reintento ? resultado.categorias : SIN_CATEGORIAS
  const categoriaPorId = useMemo(
    () => new Map(categorias.map((categoria) => [String(categoria.id), categoria.nombre])),
    [categorias],
  )

  useEffect(() => {
    const controller = new AbortController()
    Promise.all([
      obtenerProductosAdmin({ signal: controller.signal }),
      obtenerCategoriasAdmin({ signal: controller.signal }),
    ])
      .then(([productosCargados, categoriasCargadas]) => {
        setResultado({
          reintento,
          productos: productosCargados,
          categorias: categoriasCargadas,
          error: '',
        })
      })
      .catch((loadError) => {
        if (loadError.name !== 'AbortError') {
          setResultado({
            reintento,
            productos: [],
            categorias: [],
            error: loadError.message,
          })
        }
      })
    return () => controller.abort()
  }, [reintento])

  const guardar = async (datos) => {
    setEnviando(true)
    setErrorAccion('')
    setMensaje('')
    try {
      if (productoEditando) {
        await actualizarProducto(productoEditando.id, datos)
        setMensaje('Producto actualizado.')
      } else {
        await crearProducto(datos)
        setMensaje('Producto creado.')
      }
      setMostrarFormulario(false)
      setProductoEditando(null)
      setReintento((actual) => actual + 1)
    } finally {
      setEnviando(false)
    }
  }

  const cambiarActivo = async (producto) => {
    const activar = !producto.activo
    const mensajeConfirmacion = activar
      ? `¿Activar "${producto.nombre}"?`
      : `¿Desactivar "${producto.nombre}"? El producto dejará de mostrarse en la tienda.`
    if (!window.confirm(mensajeConfirmacion)) return

    setOperacionId(String(producto.id))
    setErrorAccion('')
    setMensaje('')
    try {
      if (activar) {
        await activarProducto(producto.id, producto)
      } else {
        await desactivarProducto(producto.id)
      }
      setMensaje(`Producto ${activar ? 'activado' : 'desactivado'}.`)
      setReintento((actual) => actual + 1)
    } catch (actionError) {
      setErrorAccion(actionError.message)
    } finally {
      setOperacionId('')
    }
  }

  if (cargando) return <Cargando mensaje="Cargando productos administrativos..." />

  return (
    <div className="admin-content">
      <header className="admin-page-heading">
        <div>
          <span className="etiqueta-seccion">Inventario</span>
          <h2>Productos</h2>
        </div>
        {!mostrarFormulario && (
          <button
            type="button"
            className="ml-btn-primary"
            disabled={Boolean(error) || categorias.length === 0}
            onClick={() => {
              setProductoEditando(null)
              setMostrarFormulario(true)
            }}
          >
            Crear producto
          </button>
        )}
      </header>

      {error && <MensajeError mensaje={error} onReintentar={() => setReintento((actual) => actual + 1)} />}
      {errorAccion && <MensajeError mensaje={errorAccion} />}
      {mensaje && <p className="form-feedback" role="status">{mensaje}</p>}

      {mostrarFormulario && !error && (
        <section className="admin-panel">
          <h3>{productoEditando ? 'Editar producto' : 'Nuevo producto'}</h3>
          <FormularioProducto
            key={productoEditando?.id ?? 'nuevo'}
            producto={productoEditando}
            categorias={categorias}
            enviando={enviando}
            onSubmit={guardar}
            onCancelar={() => {
              setMostrarFormulario(false)
              setProductoEditando(null)
            }}
          />
        </section>
      )}

      {!error && productos.length === 0 && !mostrarFormulario && (
        <div className="admin-panel">
          <SinDatos mensaje="No hay productos registrados." />
        </div>
      )}

      {!error && productos.length > 0 && (
        <div className="admin-table-wrap">
          <table className="admin-table">
            <thead>
              <tr>
                <th scope="col">Producto</th>
                <th scope="col">Categoría</th>
                <th scope="col">Precio</th>
                <th scope="col">Stock</th>
                <th scope="col">Estado</th>
                <th scope="col">Acciones</th>
              </tr>
            </thead>
            <tbody>
              {productos.map((producto) => {
                const stockBajo = Number(producto.stock) <= 5
                const accionActiva = operacionId === String(producto.id)
                return (
                  <tr key={producto.id}>
                    <td data-label="Producto">
                      <div className="admin-producto-info">
                        <ImagenProducto className="imagen-miniatura" src={producto.imagenUrl} alt="" />
                        <div>
                          <strong>{producto.nombre}</strong>
                          {stockBajo && <span className="stock-bajo-etiqueta">Stock bajo</span>}
                        </div>
                      </div>
                    </td>
                    <td data-label="Categoría">
                      {categoriaPorId.get(String(producto.categoriaId)) ?? 'Sin categoría'}
                    </td>
                    <td data-label="Precio">
                      {Number.isFinite(Number(producto.precio))
                        ? formatoMoneda.format(Number(producto.precio))
                        : '—'}
                    </td>
                    <td data-label="Stock" className={stockBajo ? 'stock-bajo-valor' : ''}>
                      {producto.stock ?? '—'}
                    </td>
                    <td data-label="Estado">
                      <span className={producto.activo ? 'estado-badge estado-badge-exito' : 'estado-badge estado-badge-cancelado'}>
                        {producto.activo ? 'Activo' : 'Inactivo'}
                      </span>
                    </td>
                    <td data-label="Acciones">
                      <div className="admin-acciones">
                        <button
                          type="button"
                          className="ml-btn-secondary"
                          disabled={Boolean(operacionId)}
                          onClick={() => {
                            setProductoEditando(producto)
                            setMostrarFormulario(true)
                          }}
                        >
                          Editar
                        </button>
                        <button
                          type="button"
                          className="ml-btn-secondary"
                          disabled={Boolean(operacionId)}
                          onClick={() => cambiarActivo(producto)}
                        >
                          {accionActiva ? 'Procesando...' : producto.activo ? 'Desactivar' : 'Activar'}
                        </button>
                      </div>
                    </td>
                  </tr>
                )
              })}
            </tbody>
          </table>
        </div>
      )}
    </div>
  )
}

export default AdminProductosPage
