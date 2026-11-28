import { useEffect, useMemo, useState } from 'react'
import Header from '../Componenets/Header.jsx'
import Hero from '../Componenets/Hero.jsx'
import ProductCard from '../Componenets/Productcarde.jsx'
import CarritoView from '../Componenets/CarritoView.jsx'
import Footer from '../Componenets/footer.jsx'
import { getProducts } from '../Services/productService.js'
import './App.css'

const formatoMoneda = new Intl.NumberFormat('es-MX', {
  style: 'currency',
  currency: 'MXN',
})

function App() {
  const [products, setProducts] = useState([])
  const [cargandoProductos, setCargandoProductos] = useState(true)
  const [errorProductos, setErrorProductos] = useState('')
  const [vista, setVista] = useState('tienda')
  const [categoriaSeleccionada, setCategoriaSeleccionada] = useState('Todas')
  const [busqueda, setBusqueda] = useState('')
  const [usuariosRegistrados, setUsuariosRegistrados] = useState([])
  const [usuarioActivo, setUsuarioActivo] = useState(null)
  const [modoAuth, setModoAuth] = useState('login')
  const [formAuth, setFormAuth] = useState({ usuario: '', password: '' })
  const [mensajeAuth, setMensajeAuth] = useState({ tipo: '', texto: '' })
  const [direccion, setDireccion] = useState(null)
  const [carrito, setCarrito] = useState([])

  useEffect(() => {
    getProducts()
      .then(setProducts)
      .catch((error) => {
        console.error('No se pudo cargar el catálogo de productos.', error)
        setErrorProductos('No fue posible cargar el catálogo. Inténtalo de nuevo más tarde.')
      })
      .finally(() => setCargandoProductos(false))
  }, [])

  const categorias = useMemo(
    () => ['Todas', ...new Set(products.map((producto) => producto.categoria))],
    [products],
  )

  const termino = busqueda.trim().toLowerCase()
  const productosVisibles = products.filter((producto) => {
    const coincideCategoria =
      categoriaSeleccionada === 'Todas' ||
      producto.categoria === categoriaSeleccionada
    const coincideBusqueda =
      !termino ||
      producto.nombre.toLowerCase().includes(termino) ||
      producto.categoria.toLowerCase().includes(termino)
    return coincideCategoria && coincideBusqueda
  })

  const cantidadCarrito = carrito.reduce(
    (total, detalle) => total + detalle.cantidad,
    0,
  )

  const agregarAlCarrito = (productoId) => {
    const producto = products.find((item) => item.id === productoId)
    if (!producto) return

    setCarrito((actual) => {
      const detalleActual = actual.find((item) => item.productoId === productoId)
      if (detalleActual?.cantidad >= producto.stock) return actual

      if (detalleActual) {
        return actual.map((item) =>
          item.productoId === productoId
            ? { ...item, cantidad: item.cantidad + 1, seleccionado: true }
            : item,
        )
      }

      return [...actual, { productoId, cantidad: 1, seleccionado: true }]
    })
  }

  const cambiarCantidad = (productoId, nuevaCantidad) => {
    const producto = products.find((item) => item.id === productoId)
    if (!producto) return

    if (nuevaCantidad <= 0) {
      eliminarDelCarrito(productoId)
      return
    }

    const cantidadAcotada = Math.min(nuevaCantidad, producto.stock)
    setCarrito((actual) =>
      actual.map((item) =>
        item.productoId === productoId
          ? { ...item, cantidad: cantidadAcotada }
          : item,
      ),
    )
  }

  const eliminarDelCarrito = (productoId) => {
    setCarrito((actual) =>
      actual.filter((item) => item.productoId !== productoId),
    )
  }

  const toggleSeleccion = (productoId) => {
    setCarrito((actual) =>
      actual.map((item) =>
        item.productoId === productoId
          ? { ...item, seleccionado: !item.seleccionado }
          : item,
      ),
    )
  }

  const toggleTodos = (seleccionado) => {
    setCarrito((actual) =>
      actual.map((item) => ({ ...item, seleccionado })),
    )
  }

  const vaciarCarrito = () => {
    setCarrito([])
  }

  const handleSubmitAuth = (event) => {
    event.preventDefault()
    const usuarioLimpio = formAuth.usuario.trim()
    const passwordLimpia = formAuth.password.trim()

    if (!usuarioLimpio || !passwordLimpia) {
      setMensajeAuth({
        tipo: 'error',
        texto: 'Ingresa tu usuario y contraseña.',
      })
      return
    }

    if (modoAuth === 'registro') {
      const yaExiste = usuariosRegistrados.some(
        (item) => item.usuario.toLowerCase() === usuarioLimpio.toLowerCase(),
      )
      if (yaExiste) {
        setMensajeAuth({
          tipo: 'error',
          texto: 'Ese nombre de usuario ya está registrado. Elige otro.',
        })
        return
      }

      setUsuariosRegistrados((prev) => [
        ...prev,
        { usuario: usuarioLimpio, password: passwordLimpia },
      ])
      setUsuarioActivo(usuarioLimpio)
      setFormAuth({ usuario: '', password: '' })
      setMensajeAuth({
        tipo: 'exito',
        texto: `Cuenta creada. Bienvenido, ${usuarioLimpio}. Ahora puedes asignar tu dirección en "Enviar a..." arriba.`,
      })
      return
    }

    const encontrado = usuariosRegistrados.find(
      (item) =>
        item.usuario.toLowerCase() === usuarioLimpio.toLowerCase() &&
        item.password === passwordLimpia,
    )

    if (!encontrado) {
      setMensajeAuth({
        tipo: 'error',
        texto: 'Usuario o contraseña incorrectos. Si aún no tienes cuenta, créala en "Crear cuenta".',
      })
      return
    }

    setUsuarioActivo(encontrado.usuario)
    setFormAuth({ usuario: '', password: '' })
    setMensajeAuth({
      tipo: 'exito',
      texto: `Sesión iniciada como ${encontrado.usuario}.`,
    })
  }

  const handleCerrarSesion = () => {
    setUsuarioActivo(null)
    setDireccion(null)
    setMensajeAuth({ tipo: '', texto: '' })
  }

  return (
    <div className="app">
      <Header
        nombreTienda="TECH PRIME"
        cantidadCarrito={cantidadCarrito}
        busqueda={busqueda}
        onBuscar={setBusqueda}
        usuarioActivo={usuarioActivo}
        direccion={direccion}
        onActualizarDireccion={setDireccion}
        vistaActual={vista}
        onCambiarVista={setVista}
      />

      <main className="contenido-principal">
        {vista === 'carrito' ? (
          <CarritoView
            carrito={carrito}
            productos={products}
            usuarioActivo={usuarioActivo}
            direccion={direccion}
            formatoMoneda={formatoMoneda}
            onCambiarCantidad={cambiarCantidad}
            onEliminarProducto={eliminarDelCarrito}
            onToggleSeleccion={toggleSeleccion}
            onToggleTodos={toggleTodos}
            onVaciarCarrito={vaciarCarrito}
            onVolverTienda={() => setVista('tienda')}
          />
        ) : (
          <>
            <Hero
              descripcion="Explora computadoras, audio y accesorios para tu espacio de trabajo o juego."
              numeroProductosDisponibles={products.length}
            />

            <section id="categoria" className="catalogo">
              <div className="seccion-encabezado">
                <div>
                  <span className="etiqueta-seccion">Catálogo</span>
                  <h2>Productos destacados</h2>
                </div>
                <div className="catalogo-controles">
                  <label className="filtro-categoria">
                    Categoría
                    <select
                      value={categoriaSeleccionada}
                      onChange={(event) => setCategoriaSeleccionada(event.target.value)}
                    >
                      {categorias.map((categoria) => (
                        <option key={categoria} value={categoria}>
                          {categoria}
                        </option>
                      ))}
                    </select>
                  </label>
                  <button
                    type="button"
                    className="btn-ir-carrito"
                    onClick={() => setVista('carrito')}
                  >
                    Ver carrito ({cantidadCarrito})
                  </button>
                </div>
              </div>

              <div id="productos" className="catalogo-grid">
                {cargandoProductos ? (
                  <p className="estado-vacio" role="status">Cargando catálogo...</p>
                ) : errorProductos ? (
                  <p className="estado-vacio" role="alert">{errorProductos}</p>
                ) : productosVisibles.length === 0 ? (
                  <p className="estado-vacio">
                    No se encontraron productos para "{busqueda}".
                  </p>
                ) : (
                  productosVisibles.map((producto) => {
                    const cantidadEnCarrito =
                      carrito.find((detalle) => detalle.productoId === producto.id)
                        ?.cantidad ?? 0

                    return (
                      <ProductCard
                        key={producto.id}
                        id={producto.id}
                        imagen={producto.imagen}
                        nombre={producto.nombre}
                        descripcion={producto.descripcion}
                        categoria={producto.categoria}
                        precio={formatoMoneda.format(producto.precio)}
                        stock={producto.stock}
                        cantidadEnCarrito={cantidadEnCarrito}
                        onAgregar={agregarAlCarrito}
                      />
                    )
                  })
                )}
              </div>
            </section>

            <section id="Usuario" className="panel-integracion panel-auth">
              <div className="auth-header">
                <div>
                  <span className="etiqueta-seccion">Cuenta</span>
                  <h2>{usuarioActivo ? `Hola, ${usuarioActivo}` : 'Acceso de usuario'}</h2>
                </div>
                {usuarioActivo && (
                  <button
                    type="button"
                    className="ml-btn-secondary"
                    onClick={handleCerrarSesion}
                  >
                    Cerrar sesión
                  </button>
                )}
              </div>

              {usuarioActivo ? (
                <div className="auth-sesion-activa">
                  <p>
                    Sesión iniciada correctamente.{' '}
                    {direccion
                      ? `Tu dirección actual es ${direccion.calle}, ${direccion.ciudad}, CP ${direccion.codigoPostal}.`
                      : 'Ya puedes asignar tu dirección desde "Enviar a..." en el encabezado.'}
                  </p>
                </div>
              ) : (
                <>
                  <div className="auth-tabs" role="tablist" aria-label="Opciones de cuenta">
                    <button
                      type="button"
                      role="tab"
                      aria-selected={modoAuth === 'login'}
                      className={`auth-tab ${modoAuth === 'login' ? 'activo' : ''}`}
                      onClick={() => {
                        setModoAuth('login')
                        setMensajeAuth({ tipo: '', texto: '' })
                      }}
                    >
                      Iniciar sesión
                    </button>
                    <button
                      type="button"
                      role="tab"
                      aria-selected={modoAuth === 'registro'}
                      className={`auth-tab ${modoAuth === 'registro' ? 'activo' : ''}`}
                      onClick={() => {
                        setModoAuth('registro')
                        setMensajeAuth({ tipo: '', texto: '' })
                      }}
                    >
                      Crear cuenta
                    </button>
                  </div>

                  <form className="auth-form" onSubmit={handleSubmitAuth}>
                    <label>
                      Usuario
                      <input
                        type="text"
                        value={formAuth.usuario}
                        onChange={(e) =>
                          setFormAuth((prev) => ({ ...prev, usuario: e.target.value }))
                        }
                        placeholder="Ingresa tu usuario"
                        autoComplete="username"
                      />
                    </label>

                    <label>
                      Contraseña
                      <input
                        type="password"
                        value={formAuth.password}
                        onChange={(e) =>
                          setFormAuth((prev) => ({ ...prev, password: e.target.value }))
                        }
                        placeholder="Ingresa tu contraseña"
                        autoComplete={modoAuth === 'registro' ? 'new-password' : 'current-password'}
                      />
                    </label>

                    <button type="submit" className="ml-btn-primary">
                      {modoAuth === 'registro' ? 'Registrarme' : 'Iniciar sesión'}
                    </button>
                  </form>
                </>
              )}

              {mensajeAuth.texto && (
                <p
                  className={`auth-mensaje ${mensajeAuth.tipo === 'error' ? 'error' : 'exito'}`}
                  role="status"
                >
                  {mensajeAuth.texto}
                </p>
              )}

              <p className="nota-integracion">
                Inicia sesión para poder asignar tu dirección de envío en el encabezado (modo local, sin backend).
              </p>
            </section>
          </>
        )}
      </main>

      <Footer nombreTienda="TECH PRIME" />
    </div>
  )
}

export default App
