import { Link, NavLink, useLocation, useNavigate, useSearchParams } from 'react-router-dom'
import { useAuth } from '../context/authContext.js'
import { useCarrito } from '../context/carritoContext.js'

function Header() {
  const { usuario, esAdmin, logout } = useAuth()
  const { cantidad } = useCarrito()
  const location = useLocation()
  const navigate = useNavigate()
  const [searchParams, setSearchParams] = useSearchParams()
  const buscar = searchParams.get('buscar') ?? ''

  const handleBuscar = (event) => {
    event.preventDefault()
    if (location.pathname !== '/') {
      navigate({ pathname: '/', search: location.search })
    }
  }

  const handleSearchChange = (event) => {
    const next = new URLSearchParams(searchParams)
    if (event.target.value) next.set('buscar', event.target.value)
    else next.delete('buscar')

    if (location.pathname === '/') {
      setSearchParams(next, { replace: true })
    } else {
      navigate({ pathname: '/', search: next.toString() ? `?${next}` : '' }, { replace: true })
    }
  }

  const handleLogout = () => {
    logout()
    navigate('/', { replace: true })
  }

  return (
    <header className="nav-header">
      <div className="nav-bounds">
        <Link className="nav-logo" to="/" aria-label="TECH PRIME, inicio">
          <span className="nav-logo-badge" aria-hidden="true">TP</span>
          <span className="nav-logo-text">TECH PRIME</span>
        </Link>

        <form className="nav-search" role="search" onSubmit={handleBuscar}>
          <input
            type="search"
            className="nav-search-input"
            aria-label="Buscar productos"
            placeholder="Buscar productos..."
            value={buscar}
            onChange={handleSearchChange}
          />
          <button type="submit" className="nav-search-btn" aria-label="Buscar">⌕</button>
        </form>

        <nav className="nav-menu" aria-label="Navegación principal">
          <NavLink to="/" end>Catálogo</NavLink>
          {usuario && <NavLink to="/pedidos">Mis pedidos</NavLink>}
          {usuario && <NavLink to="/direcciones">Direcciones</NavLink>}
          {usuario && <NavLink to="/perfil">Perfil</NavLink>}
          {esAdmin && <NavLink to="/admin">Administración</NavLink>}
        </nav>

        <div className="nav-user-actions">
          {usuario ? (
            <>
              <span className="nav-action-link">{usuario.nombre}</span>
              <button type="button" className="nav-action-button" onClick={handleLogout}>
                Cerrar sesión
              </button>
            </>
          ) : (
            <>
              <Link className="nav-action-link" to="/login">Ingresar</Link>
              <Link className="nav-action-link" to="/registro">Crear cuenta</Link>
            </>
          )}
          <Link className="nav-cart-btn" to="/carrito" aria-label={`Carrito, ${cantidad} artículos`}>
            <span aria-hidden="true">🛒</span>
            <span className="nav-cart-badge">{cantidad}</span>
          </Link>
        </div>
      </div>
    </header>
  )
}

export default Header
