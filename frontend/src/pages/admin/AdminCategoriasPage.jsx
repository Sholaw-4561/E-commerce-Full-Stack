import { useEffect, useState } from 'react'
import FormularioCategoria from '../../components/FormularioCategoria.jsx'
import Cargando from '../../components/Cargando.jsx'
import MensajeError from '../../components/MensajeError.jsx'
import SinDatos from '../../components/SinDatos.jsx'
import {
  activarCategoria,
  actualizarCategoria,
  crearCategoria,
  desactivarCategoria,
  obtenerCategoriasAdmin,
} from '../../services/categoriaService.js'

function AdminCategoriasPage() {
  const [reintento, setReintento] = useState(0)
  const [resultado, setResultado] = useState(null)
  const [mostrarFormulario, setMostrarFormulario] = useState(false)
  const [categoriaEditando, setCategoriaEditando] = useState(null)
  const [enviando, setEnviando] = useState(false)
  const [operacionId, setOperacionId] = useState('')
  const [errorAccion, setErrorAccion] = useState('')
  const [mensaje, setMensaje] = useState('')
  const cargando = resultado?.reintento !== reintento
  const error = resultado?.reintento === reintento ? resultado.error : ''
  const categorias = resultado?.reintento === reintento ? resultado.categorias : []

  useEffect(() => {
    const controller = new AbortController()
    obtenerCategoriasAdmin({ signal: controller.signal })
      .then((categoriasCargadas) => {
        setResultado({ reintento, categorias: categoriasCargadas, error: '' })
      })
      .catch((loadError) => {
        if (loadError.name !== 'AbortError') {
          setResultado({ reintento, categorias: [], error: loadError.message })
        }
      })
    return () => controller.abort()
  }, [reintento])

  const guardar = async (datos) => {
    setEnviando(true)
    setErrorAccion('')
    setMensaje('')
    try {
      if (categoriaEditando) {
        await actualizarCategoria(categoriaEditando.id, datos)
        setMensaje('Categoría actualizada.')
      } else {
        await crearCategoria(datos)
        setMensaje('Categoría creada.')
      }
      setMostrarFormulario(false)
      setCategoriaEditando(null)
      setReintento((actual) => actual + 1)
    } finally {
      setEnviando(false)
    }
  }

  const cambiarActiva = async (categoria) => {
    const activar = !categoria.activa
    const confirmacion = activar
      ? `¿Activar la categoría "${categoria.nombre}"?`
      : `¿Desactivar la categoría "${categoria.nombre}"?`
    if (!window.confirm(confirmacion)) return

    setOperacionId(String(categoria.id))
    setErrorAccion('')
    setMensaje('')
    try {
      if (activar) {
        await activarCategoria(categoria.id, categoria)
      } else {
        await desactivarCategoria(categoria.id)
      }
      setMensaje(`Categoría ${activar ? 'activada' : 'desactivada'}.`)
      setReintento((actual) => actual + 1)
    } catch (actionError) {
      setErrorAccion(actionError.message)
    } finally {
      setOperacionId('')
    }
  }

  if (cargando) return <Cargando mensaje="Cargando categorías administrativas..." />

  return (
    <div className="admin-content">
      <header className="admin-page-heading">
        <div>
          <span className="etiqueta-seccion">Catálogo</span>
          <h2>Categorías</h2>
        </div>
        {!mostrarFormulario && (
          <button
            type="button"
            className="ml-btn-primary"
            disabled={Boolean(error) || Boolean(operacionId)}
            onClick={() => {
              setCategoriaEditando(null)
              setMostrarFormulario(true)
            }}
          >
            Crear categoría
          </button>
        )}
      </header>

      {error && <MensajeError mensaje={error} onReintentar={() => setReintento((actual) => actual + 1)} />}
      {errorAccion && <MensajeError mensaje={errorAccion} />}
      {mensaje && <p className="form-feedback" role="status">{mensaje}</p>}

      {mostrarFormulario && !error && (
        <section className="admin-panel">
          <h3>{categoriaEditando ? 'Editar categoría' : 'Nueva categoría'}</h3>
          <FormularioCategoria
            key={categoriaEditando?.id ?? 'nueva'}
            categoria={categoriaEditando}
            enviando={enviando}
            onSubmit={guardar}
            onCancelar={() => {
              setMostrarFormulario(false)
              setCategoriaEditando(null)
            }}
          />
        </section>
      )}

      {!error && categorias.length === 0 && !mostrarFormulario && (
        <div className="admin-panel">
          <SinDatos mensaje="No hay categorías registradas." />
        </div>
      )}

      {!error && categorias.length > 0 && (
        <div className="admin-table-wrap">
          <table className="admin-table">
            <thead>
              <tr>
                <th scope="col">Nombre</th>
                <th scope="col">Descripción</th>
                <th scope="col">Estado</th>
                <th scope="col">Acciones</th>
              </tr>
            </thead>
            <tbody>
              {categorias.map((categoria) => (
                <tr key={categoria.id}>
                  <td data-label="Nombre"><strong>{categoria.nombre}</strong></td>
                  <td data-label="Descripción">{categoria.descripcion || '—'}</td>
                  <td data-label="Estado">
                    <span className={categoria.activa ? 'estado-badge estado-badge-exito' : 'estado-badge estado-badge-cancelado'}>
                      {categoria.activa ? 'Activa' : 'Inactiva'}
                    </span>
                  </td>
                  <td data-label="Acciones">
                    <div className="admin-acciones">
                      <button
                        type="button"
                        className="ml-btn-secondary"
                        disabled={Boolean(operacionId)}
                        onClick={() => {
                          setCategoriaEditando(categoria)
                          setMostrarFormulario(true)
                        }}
                      >
                        Editar
                      </button>
                      <button
                        type="button"
                        className="ml-btn-secondary"
                        disabled={Boolean(operacionId)}
                        onClick={() => cambiarActiva(categoria)}
                      >
                        {operacionId === String(categoria.id)
                          ? 'Procesando...'
                          : categoria.activa ? 'Desactivar' : 'Activar'}
                      </button>
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  )
}

export default AdminCategoriasPage
