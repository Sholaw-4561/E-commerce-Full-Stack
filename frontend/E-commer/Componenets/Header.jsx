import { useState } from 'react'

function DireccionModal({ direccion, usuarioActivo, onGuardar, onCerrar }) {
  const [form, setForm] = useState(
    direccion ?? {
      destinatario: usuarioActivo || '',
      calle: '',
      ciudad: '',
      estado: '',
      codigoPostal: '',
    },
  )
  const [error, setError] = useState('')

  const handleChange = (event) => {
    const { name, value } = event.target
    setForm((prev) => ({ ...prev, [name]: value }))
    if (error) setError('')
  }

  const handleSubmit = (event) => {
    event.preventDefault()
    if (!form.calle.trim() || !form.ciudad.trim() || !form.estado.trim() || !form.codigoPostal.trim()) {
      setError('Completa calle, ciudad, estado y código postal.')
      return
    }
    onGuardar({
      destinatario: form.destinatario.trim() || usuarioActivo,
      calle: form.calle.trim(),
      ciudad: form.ciudad.trim(),
      estado: form.estado.trim(),
      codigoPostal: form.codigoPostal.trim(),
    })
    onCerrar()
  }



  return (
    <div
      className="ml-modal-backdrop"
      role="dialog"
      aria-modal="true"
      aria-labelledby="titulo-modal-direccion"
      onClick={onCerrar}
    >
      <div className="ml-modal" onClick={(event) => event.stopPropagation()}>
        <div className="ml-modal-header">
          <h2 id="titulo-modal-direccion">Elige dónde recibir tus compras</h2>
          <button
            type="button"
            className="ml-modal-close"
            onClick={onCerrar}
            aria-label="Cerrar ventana de dirección"
          >
            ✕
          </button>
        </div>

        <p className="ml-modal-subtitulo">
          Podrás ver costos y tiempos de entrega precisos en todo lo que busques. (Vista previa local, sin backend)
        </p>

        <form className="ml-modal-form" onSubmit={handleSubmit}>
          <label>
            Nombre de quien recibe
            <input
              type="text"
              name="destinatario"
              value={form.destinatario}
              onChange={handleChange}
              placeholder="Ej. Alvaro"
            />
          </label>

          <label>
            Calle y número
            <input
              type="text"
              name="calle"
              value={form.calle}
              onChange={handleChange}
              placeholder="Ej. Av. Tecnológico 450"
            />
          </label>

          <div className="ml-modal-row">
            <label>
              Ciudad
              <input
                type="text"
                name="ciudad"
                value={form.ciudad}
                onChange={handleChange}
                placeholder="Ej. León"
              />
            </label>

            <label>
              Estado
              <input
                type="text"
                name="estado"
                value={form.estado}
                onChange={handleChange}
                placeholder="Ej. Guanajuato"
              />
            </label>
          </div>

          <label>
            Código Postal
            <input
              type="text"
              name="codigoPostal"
              value={form.codigoPostal}
              onChange={handleChange}
              placeholder="Ej. 37157"
              maxLength={10}
            />
          </label>

          {error && <p className="ml-modal-error" role="alert">{error}</p>}

          <div className="ml-modal-actions">
            <button type="button" className="ml-btn-secondary" onClick={onCerrar}>
              Cancelar
            </button>
            <button type="submit" className="ml-btn-primary">
              Guardar dirección
            </button>
          </div>
        </form>
      </div>
    </div>
  )
}

function Header({
  nombreTienda,
  cantidadCarrito = 0,
  busqueda = '',
  onBuscar,
  usuarioActivo = null,
  direccion = null,
  onActualizarDireccion,
  vistaActual = 'tienda',
  onCambiarVista,
}) {
  const [modalAbierto, setModalAbierto] = useState(false)
  const [avisoLogin, setAvisoLogin] = useState(false)

  const handleSubmitBusqueda = (event) => {
    event.preventDefault()
    if (vistaActual !== 'tienda') {
      onCambiarVista('tienda')
    }
    window.setTimeout(() => {
      document.getElementById('productos')?.scrollIntoView({ behavior: 'smooth' })
    }, 60)
  }

  const handleNavClick = (event, targetId) => {
    if (vistaActual !== 'tienda') {
      event.preventDefault()
      onCambiarVista('tienda')
      window.setTimeout(() => {
        document.getElementById(targetId)?.scrollIntoView({ behavior: 'smooth' })
      }, 60)
    }
  }

  const handleClickUbicacion = () => {
    if (!usuarioActivo) {
      setAvisoLogin(true)
      if (vistaActual !== 'tienda') {
        onCambiarVista('tienda')
      }
      window.setTimeout(() => {
        document.getElementById('Usuario')?.scrollIntoView({ behavior: 'smooth' })
      }, 60)
      return
    }
    setAvisoLogin(false)
    setModalAbierto(true)
  }

  const etiquetaUbicacion = usuarioActivo
    ? `Enviar a ${direccion?.destinatario || usuarioActivo}`
    : 'Enviar a...'

  const valorUbicacion = direccion?.codigoPostal
    ? `CP ${direccion.codigoPostal}`
    : usuarioActivo
      ? 'Ingresa tu dirección'
      : 'Inicia sesión primero'

  return (
    <>
      <header className="nav-header" role="banner">
        <div className="nav-bounds">
          <button
            type="button"
            className="nav-logo"
            onClick={() => onCambiarVista('tienda')}
            aria-label={`Ir al inicio de ${nombreTienda}`}
          >
            <span className="nav-logo-badge" aria-hidden="true">⚡</span>
            <span className="nav-logo-text">{nombreTienda}</span>
          </button>

          <form className="nav-search" role="search" onSubmit={handleSubmitBusqueda}>
            <input
              type="search"
              className="nav-search-input"
              placeholder="Buscar productos, marcas y más..."
              aria-label="Buscar productos, marcas y más"
              value={busqueda}
              onChange={(event) => onBuscar?.(event.target.value)}
            />
            <button type="submit" className="nav-search-btn" aria-label="Buscar">
              🔍
            </button>
          </form>

          <div className="nav-promo-pill" aria-hidden="true">
            <span>Envíos gratis desde $999</span>
          </div>

          <button
            type="button"
            className="nav-location"
            onClick={handleClickUbicacion}
            title={
              direccion
                ? `${direccion.calle}, ${direccion.ciudad}, CP ${direccion.codigoPostal}`
                : 'Asignar dirección de envío'
            }
          >
            <span className="nav-location-pin" aria-hidden="true">📍</span>
            <span className="nav-location-text">
              <span className="nav-location-label">{etiquetaUbicacion}</span>
              <span className="nav-location-value">{valorUbicacion}</span>
            </span>
          </button>

          <nav className="nav-menu" aria-label="Navegación principal">
            <a href="#categoria" onClick={(e) => handleNavClick(e, 'categoria')}>
              Categorías
            </a>
            <a href="#ofertas" onClick={(e) => handleNavClick(e, 'ofertas')}>
              Ofertas
            </a>
            <a href="#productos" onClick={(e) => handleNavClick(e, 'productos')}>
              Productos
            </a>
            <a href="#Usuario" onClick={(e) => handleNavClick(e, 'Usuario')}>
              Cuenta
            </a>
          </nav>

          <div className="nav-user-actions">
            <a
              href="#Usuario"
              className="nav-action-link"
              onClick={(e) => handleNavClick(e, 'Usuario')}
            >
              👤 {usuarioActivo || 'Ingresar'}
            </a>
            <button
              type="button"
              className={`nav-cart-btn ${vistaActual === 'carrito' ? 'activo' : ''}`}
              onClick={() => onCambiarVista(vistaActual === 'carrito' ? 'tienda' : 'carrito')}
              aria-label={`Abrir carrito, ${cantidadCarrito} productos`}
            >
              <span className="nav-cart-icon" aria-hidden="true">🛒</span>
              <span className="nav-cart-badge">{cantidadCarrito}</span>
            </button>
          </div>
        </div>

        {avisoLogin && !usuarioActivo && (
          <div className="nav-login-notice" role="status">
            <span>Inicia sesión en la sección <strong>Cuenta</strong> para poder asignar tu dirección de envío.</span>
            <button
              type="button"
              onClick={() => setAvisoLogin(false)}
              aria-label="Cerrar aviso"
            >
              ✕
            </button>
          </div>
        )}
      </header>

      {modalAbierto && usuarioActivo && (
        <DireccionModal
          direccion={direccion}
          usuarioActivo={usuarioActivo}
          onGuardar={onActualizarDireccion}
          onCerrar={() => setModalAbierto(false)}
        />
      )}
    </>
  )
}

export default Header