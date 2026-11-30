import { useEffect, useState } from 'react'
import Cargando from '../components/Cargando.jsx'
import MensajeError from '../components/MensajeError.jsx'
import SinDatos from '../components/SinDatos.jsx'
import { useAuth } from '../context/authContext.js'
import { obtenerPerfil } from '../services/authService.js'

function PerfilPage() {
  const { usuario, actualizarUsuario, guardarPerfil } = useAuth()
  const [reintento, setReintento] = useState(0)
  const [resultado, setResultado] = useState(null)
  const [form, setForm] = useState({ nombre: '', apellidos: '', telefono: '' })
  const [enviando, setEnviando] = useState(false)
  const [errorAccion, setErrorAccion] = useState('')
  const [mensaje, setMensaje] = useState('')
  const cargando = resultado?.reintento !== reintento
  const error = resultado?.reintento === reintento ? resultado.error : ''
  const perfil = resultado?.reintento === reintento ? resultado.perfil : null

  useEffect(() => {
    const controller = new AbortController()
    obtenerPerfil({ signal: controller.signal })
      .then((perfilCargado) => {
        setResultado({ reintento, perfil: perfilCargado, error: '' })
        setForm({
          nombre: perfilCargado.nombre ?? '',
          apellidos: perfilCargado.apellidos ?? '',
          telefono: perfilCargado.telefono ?? '',
        })
        actualizarUsuario(perfilCargado)
      })
      .catch((loadError) => {
        if (loadError.name !== 'AbortError') {
          setResultado({ reintento, perfil: null, error: loadError.message })
        }
      })
    return () => controller.abort()
  }, [reintento, actualizarUsuario])

  const actualizarCampo = (event) => {
    setForm((actual) => ({ ...actual, [event.target.name]: event.target.value }))
  }

  const guardar = async (event) => {
    event.preventDefault()
    setErrorAccion('')
    setMensaje('')
    if (!form.nombre.trim() || !form.apellidos.trim()) {
      setErrorAccion('Nombre y apellidos son obligatorios.')
      return
    }

    setEnviando(true)
    try {
      await guardarPerfil({
        nombre: form.nombre.trim(),
        apellidos: form.apellidos.trim(),
        telefono: form.telefono.trim(),
      })
      setMensaje('Tu perfil se actualizó correctamente.')
    } catch (saveError) {
      setErrorAccion(saveError.message)
    } finally {
      setEnviando(false)
    }
  }

  if (cargando) return <Cargando mensaje="Cargando perfil..." />
  if (error) {
    return (
      <section className="cliente-page">
        <MensajeError mensaje={error} onReintentar={() => setReintento((actual) => actual + 1)} />
      </section>
    )
  }
  if (perfil?.id === null || perfil?.id === undefined || perfil.id === '') {
    return <SinDatos mensaje="No hay información de perfil disponible." />
  }

  return (
    <section className="cliente-page">
      <header className="cliente-page-header">
        <div>
          <span className="etiqueta-seccion">Mi cuenta</span>
          <h1>Mi perfil</h1>
        </div>
      </header>
      <div className="cliente-card perfil-card">
        {mensaje && <p className="form-feedback" role="status">{mensaje}</p>}
        {errorAccion && <MensajeError mensaje={errorAccion} />}
        <form className="auth-form form-grid" onSubmit={guardar}>
          <label>
            Nombre *
            <input name="nombre" required value={form.nombre} onChange={actualizarCampo} />
          </label>
          <label>
            Apellidos *
            <input name="apellidos" required value={form.apellidos} onChange={actualizarCampo} />
          </label>
          <label>
            Correo electrónico
            <input type="email" value={perfil?.email ?? usuario?.email ?? ''} readOnly />
          </label>
          <label>
            Teléfono
            <input
              name="telefono"
              type="tel"
              autoComplete="tel"
              value={form.telefono}
              onChange={actualizarCampo}
            />
          </label>
          <button type="submit" className="ml-btn-primary" disabled={enviando}>
            {enviando ? 'Guardando...' : 'Guardar perfil'}
          </button>
        </form>
      </div>
    </section>
  )
}

export default PerfilPage
