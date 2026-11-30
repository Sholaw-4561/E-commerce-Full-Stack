import { Navigate, Outlet, useLocation } from 'react-router-dom'
import { useAuth } from '../context/authContext.js'
import Cargando from './Cargando.jsx'

function RutaAdmin() {
  const { usuario, esAdmin, cargando } = useAuth()
  const location = useLocation()

  if (cargando) return <Cargando mensaje="Verificando permisos..." />
  if (!usuario) {
    return <Navigate to="/login" replace state={{ from: location }} />
  }
  if (!esAdmin) return <Navigate to="/403" replace />

  return <Outlet />
}

export default RutaAdmin
