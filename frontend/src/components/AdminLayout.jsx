import { NavLink, Outlet } from 'react-router-dom'

const ENLACES_ADMIN = [
  { to: '/admin', texto: 'Resumen', end: true },
  { to: '/admin/productos', texto: 'Productos' },
  { to: '/admin/categorias', texto: 'Categorías' },
  { to: '/admin/pedidos', texto: 'Pedidos' },
]

function AdminLayout() {
  return (
    <section className="admin-layout">
      <header className="admin-header">
        <div>
          <span className="etiqueta-seccion">Panel de control</span>
          <h1>Administración</h1>
        </div>
        <nav className="admin-nav" aria-label="Navegación de administración">
          {ENLACES_ADMIN.map((enlace) => (
            <NavLink
              key={enlace.to}
              to={enlace.to}
              end={enlace.end}
              className={({ isActive }) => isActive ? 'admin-nav-link activo' : 'admin-nav-link'}
            >
              {enlace.texto}
            </NavLink>
          ))}
        </nav>
      </header>
      <Outlet />
    </section>
  )
}

export default AdminLayout
