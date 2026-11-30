import { useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { useAuth } from '../context/authContext.js'
import MensajeError from '../components/MensajeError.jsx'

function RegistroPage() {
  const { registro } = useAuth()
  const navigate = useNavigate()
  const [form, setForm] = useState({
    nombre: '',
    apellidos: '',
    email: '',
    telefono: '',
    password: '',
    confirmarPassword: '',
  })
  const [error, setError] = useState('')
  const [enviando, setEnviando] = useState(false)

  const handleChange = (event) => {
    setForm((current) => ({ ...current, [event.target.name]: event.target.value }))
  }

  const handleSubmit = async (event) => {
    event.preventDefault()
    setError('')
    if (form.password !== form.confirmarPassword) {
      setError('Las contraseñas no coinciden.')
      return
    }

    setEnviando(true)
    try {
      const result = await registro({
        nombre: form.nombre.trim(),
        apellidos: form.apellidos.trim(),
        email: form.email.trim(),
        telefono: form.telefono.trim(),
        password: form.password,
      })
      navigate(result.autenticado ? '/' : '/login?registro=correcto', { replace: true })
    } catch (registrationError) {
      setError(registrationError.status === 409
        ? 'Ese correo ya está registrado. Inicia sesión o usa otro correo.'
        : registrationError.message)
    } finally {
      setEnviando(false)
    }
  }

  return (
    <section className="form-page">
      <div className="form-card">
        <span className="etiqueta-seccion">Cuenta</span>
        <h1>Crear cuenta</h1>
        <MensajeError mensaje={error} />
        <form className="auth-form form-grid" onSubmit={handleSubmit}>
          <label>
            Nombre
            <input name="nombre" autoComplete="given-name" required value={form.nombre} onChange={handleChange} />
          </label>
          <label>
            Apellidos
            <input name="apellidos" autoComplete="family-name" required value={form.apellidos} onChange={handleChange} />
          </label>
          <label>
            Correo electrónico
            <input name="email" type="email" autoComplete="email" required value={form.email} onChange={handleChange} />
          </label>
          <label>
            Teléfono
            <input name="telefono" type="tel" autoComplete="tel" required value={form.telefono} onChange={handleChange} />
          </label>
          <label>
            Contraseña
            <input name="password" type="password" autoComplete="new-password" required minLength="8" value={form.password} onChange={handleChange} />
          </label>
          <label>
            Confirmar contraseña
            <input name="confirmarPassword" type="password" autoComplete="new-password" required minLength="8" value={form.confirmarPassword} onChange={handleChange} />
          </label>
          <button type="submit" className="ml-btn-primary" disabled={enviando}>
            {enviando ? 'Creando cuenta...' : 'Registrarme'}
          </button>
        </form>
        <p>¿Ya tienes cuenta? <Link to="/login">Inicia sesión</Link></p>
      </div>
    </section>
  )
}

export default RegistroPage
