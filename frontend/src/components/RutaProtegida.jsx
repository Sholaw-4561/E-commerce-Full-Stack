import { Navigate, Outlet, useLocation } from 'react-router-dom'
import { useAuth } from '../context/authContext.js'
import Cargando from './Cargando.jsx'

function RutaProtegida() {
  const { usuario, cargando } = useAuth()
  const location = useLocation()

  if (cargando) return <Cargando mensaje="Verificando sesión..." />
  if (!usuario) {
    return <Navigate to="/login" replace state={{ from: location }} />
  }

  return <Outlet />
}

export default RutaProtegida
