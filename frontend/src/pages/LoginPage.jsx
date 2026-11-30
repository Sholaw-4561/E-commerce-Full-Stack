import { useState } from 'react'
import { Link, useLocation, useNavigate, useSearchParams } from 'react-router-dom'
import { useAuth } from '../context/authContext.js'
import MensajeError from '../components/MensajeError.jsx'

function LoginPage() {
  const { login } = useAuth()
  const navigate = useNavigate()
  const location = useLocation()
  const [searchParams] = useSearchParams()
  const registroCompleto = searchParams.get('registro') === 'correcto'
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState('')
  const [enviando, setEnviando] = useState(false)

  const handleSubmit = async (event) => {
    event.preventDefault()
    setError('')
    setEnviando(true)
    try {
      await login({ email: email.trim(), password })
      const statePath = location.state?.from?.pathname
      const queryPath = searchParams.get('returnTo')
      const destination = statePath ?? (
        queryPath?.startsWith('/') && !queryPath.startsWith('//') ? queryPath : '/'
      )
      navigate(destination, { replace: true })
    } catch (loginError) {
      setError(loginError.message)
    } finally {
      setEnviando(false)
    }
  }

  return (
    <section className="form-page">
      <div className="form-card">
        <span className="etiqueta-seccion">Cuenta</span>
        <h1>Iniciar sesión</h1>
        {registroCompleto && (
          <p className="form-feedback" role="status">Cuenta creada. Ya puedes iniciar sesión.</p>
        )}
        <MensajeError mensaje={error} />
        <form className="auth-form form-grid" onSubmit={handleSubmit}>
          <label>
            Correo electrónico
            <input
              type="email"
              autoComplete="email"
              required
              value={email}
              onChange={(event) => setEmail(event.target.value)}
            />
          </label>
          <label>
            Contraseña
            <input
              type="password"
              autoComplete="current-password"
              required
              value={password}
              onChange={(event) => setPassword(event.target.value)}
            />
          </label>
          <button type="submit" className="ml-btn-primary" disabled={enviando}>
            {enviando ? 'Ingresando...' : 'Iniciar sesión'}
          </button>
        </form>
        <p>¿No tienes cuenta? <Link to="/registro">Regístrate</Link></p>
      </div>
    </section>
  )
}

export default LoginPage
