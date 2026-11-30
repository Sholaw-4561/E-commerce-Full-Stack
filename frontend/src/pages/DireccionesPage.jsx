import { useState } from 'react'
import Cargando from '../components/Cargando.jsx'
import FormularioDireccion from '../components/FormularioDireccion.jsx'
import MensajeError from '../components/MensajeError.jsx'
import SinDatos from '../components/SinDatos.jsx'
import useDirecciones from '../hooks/useDirecciones.js'
import {
  actualizarDireccion,
  crearDireccion,
  eliminarDireccion,
} from '../services/direccionService.js'

function describirDireccion(direccion) {
  const numeroInterior = direccion.numeroInterior ? `, Int. ${direccion.numeroInterior}` : ''
  return `${direccion.calle} ${direccion.numeroExterior}${numeroInterior}, ${direccion.colonia}, ${direccion.ciudad}, ${direccion.estado}, C.P. ${direccion.codigoPostal}`
}

function DireccionesPage() {
  const { direcciones, cargando, error, reintentar } = useDirecciones()
  const [mostrarFormulario, setMostrarFormulario] = useState(false)
  const [direccionEditando, setDireccionEditando] = useState(null)
  const [operacionActiva, setOperacionActiva] = useState('')
  const [errorOperacion, setErrorOperacion] = useState('')
  const [mensaje, setMensaje] = useState('')

  const guardar = async (datos) => {
    setOperacionActiva('guardar')
    setErrorOperacion('')
    setMensaje('')
    try {
      if (direccionEditando) {
        await actualizarDireccion(direccionEditando.id, datos)
        setMensaje('Dirección actualizada.')
      } else {
        await crearDireccion(datos)
        setMensaje('Dirección agregada.')
      }
      setMostrarFormulario(false)
      setDireccionEditando(null)
      reintentar()
    } finally {
      setOperacionActiva('')
    }
  }

  const marcarPredeterminada = async (direccion) => {
    setOperacionActiva(String(direccion.id))
    setErrorOperacion('')
    setMensaje('')
    try {
      await actualizarDireccion(direccion.id, { ...direccion, predeterminada: true })
      setMensaje('Dirección predeterminada actualizada.')
      reintentar()
    } catch (actionError) {
      setErrorOperacion(actionError.message)
    } finally {
      setOperacionActiva('')
    }
  }

  const borrar = async (direccion) => {
    if (!window.confirm(`¿Eliminar la dirección de ${direccion.calle} ${direccion.numeroExterior}?`)) {
      return
    }
    setOperacionActiva(String(direccion.id))
    setErrorOperacion('')
    setMensaje('')
    try {
      await eliminarDireccion(direccion.id)
      setMensaje('Dirección eliminada.')
      reintentar()
    } catch (actionError) {
      setErrorOperacion(actionError.message)
    } finally {
      setOperacionActiva('')
    }
  }

  if (cargando) return <Cargando mensaje="Cargando direcciones..." />

  return (
    <section className="cliente-page">
      <header className="cliente-page-header">
        <div>
          <span className="etiqueta-seccion">Mi cuenta</span>
          <h1>Mis direcciones</h1>
        </div>
        {!mostrarFormulario && (
          <button
            type="button"
            className="ml-btn-primary"
            disabled={Boolean(error) || Boolean(operacionActiva)}
            onClick={() => {
              setDireccionEditando(null)
              setMostrarFormulario(true)
            }}
          >
            Agregar dirección
          </button>
        )}
      </header>

      {error && <MensajeError mensaje={error} onReintentar={reintentar} />}
      {errorOperacion && <MensajeError mensaje={errorOperacion} />}
      {mensaje && <p className="form-feedback" role="status">{mensaje}</p>}

      {mostrarFormulario && !error && (
        <section className="cliente-card">
          <h2>{direccionEditando ? 'Editar dirección' : 'Nueva dirección'}</h2>
          <FormularioDireccion
            key={direccionEditando?.id ?? 'nueva'}
            direccion={direccionEditando}
            esPrimera={direcciones.length === 0}
            enviando={operacionActiva === 'guardar'}
            onSubmit={guardar}
            onCancelar={() => {
              setMostrarFormulario(false)
              setDireccionEditando(null)
            }}
          />
        </section>
      )}

      {!error && direcciones.length === 0 && !mostrarFormulario && (
        <div className="cliente-card">
          <SinDatos mensaje="Todavía no tienes direcciones guardadas." />
        </div>
      )}

      {!error && direcciones.length > 0 && (
        <div className="direcciones-lista">
          {direcciones.map((direccion) => {
            const ocupada = operacionActiva === String(direccion.id)
            return (
              <article className="cliente-card direccion-card" key={direccion.id}>
                <div className="direccion-card-titulo">
                  <h2>{direccion.calle} {direccion.numeroExterior}</h2>
                  {direccion.predeterminada && (
                    <span className="estado-badge estado-badge-activo">Predeterminada</span>
                  )}
                </div>
                <p>{describirDireccion(direccion)}</p>
                {direccion.referencias && <p className="texto-secundario">Referencias: {direccion.referencias}</p>}
                <div className="acciones-formulario">
                  {!direccion.predeterminada && (
                    <button
                      type="button"
                      className="ml-btn-secondary"
                      disabled={Boolean(operacionActiva)}
                      onClick={() => marcarPredeterminada(direccion)}
                    >
                      Marcar predeterminada
                    </button>
                  )}
                  <button
                    type="button"
                    className="ml-btn-secondary"
                    disabled={Boolean(operacionActiva)}
                    onClick={() => {
                      setDireccionEditando(direccion)
                      setMostrarFormulario(true)
                    }}
                  >
                    Editar
                  </button>
                  <button
                    type="button"
                    className="ml-btn-secondary boton-peligro"
                    disabled={Boolean(operacionActiva)}
                    onClick={() => borrar(direccion)}
                  >
                    {ocupada ? 'Procesando...' : 'Eliminar'}
                  </button>
                </div>
              </article>
            )
          })}
        </div>
      )}
    </section>
  )
}

export default DireccionesPage
