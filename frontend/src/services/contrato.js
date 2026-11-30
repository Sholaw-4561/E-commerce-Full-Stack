function asObject(value) {
  return value && typeof value === 'object' && !Array.isArray(value) ? value : {}
}

function amount(value) {
  if (value === null || value === undefined || value === '') return null
  const parsed = Number(value)
  return Number.isFinite(parsed) ? parsed : null
}

export function adaptarLista(payload, property = 'items') {
  // TODO: confirmar con backend si las colecciones se devuelven como array o bajo una propiedad.
  if (Array.isArray(payload)) return payload
  const object = asObject(payload)
  if (Array.isArray(object[property])) return object[property]
  throw new Error(`La respuesta del servidor no contiene una colección "${property}".`)
}

export function adaptarUsuario(payload) {
  // TODO: confirmar con backend si auth responde el usuario directamente o envuelto en "usuario".
  const object = asObject(payload)
  const usuario = asObject(object.usuario ?? object.user ?? object)
  return {
    id: usuario.id,
    nombre: usuario.nombre,
    apellidos: usuario.apellidos,
    email: usuario.email,
    telefono: usuario.telefono,
    rol: usuario.rol,
    fechaRegistro: usuario.fechaRegistro,
    activo: usuario.activo,
  }
}

export function adaptarProducto(payload) {
  // TODO: confirmar con backend si el detalle de producto se envuelve en "producto".
  const object = asObject(payload)
  return asObject(object.producto ?? object)
}

export function adaptarProductoEntrada(producto) {
  // TODO: confirmar con backend si fechaAlta es administrada por el servidor y no forma parte del DTO de escritura.
  return {
    nombre: producto.nombre,
    descripcion: producto.descripcion || null,
    precio: amount(producto.precio),
    stock: Number(producto.stock),
    imagenUrl: producto.imagenUrl || null,
    categoriaId: producto.categoriaId,
    activo: Boolean(producto.activo),
  }
}

export function adaptarCategoriaEntrada(categoria) {
  // TODO: confirmar con backend si PUT de categoría requiere el DTO completo.
  return {
    nombre: categoria.nombre,
    descripcion: categoria.descripcion || null,
    activa: Boolean(categoria.activa),
  }
}

export function adaptarRespuestaAuth(payload) {
  // TODO: confirmar con backend los nombres definitivos de token y usuario en login/registro.
  const object = asObject(payload)
  return {
    token: object.token ?? object.accessToken ?? null,
    usuario: adaptarUsuario(object),
  }
}

export function adaptarCarrito(payload) {
  // TODO: confirmar con backend si el carrito viene directamente o bajo la propiedad "carrito".
  const object = asObject(payload)
  const carrito = asObject(object.carrito ?? object)
  if (!Array.isArray(carrito.items)) {
    throw new Error('La respuesta del servidor no contiene los artículos del carrito.')
  }
  const items = carrito.items

  return {
    items: items.map((item) => ({
      id: item.id,
      productoId: item.productoId,
      nombre: item.nombre ?? '',
      imagenUrl: item.imagenUrl ?? '',
      precioUnitario: amount(item.precioUnitario),
      cantidad: Number(item.cantidad) || 0,
      subtotal: amount(item.subtotal),
      stockDisponible: amount(item.stockDisponible),
    })),
    subtotal: amount(carrito.subtotal),
    costoEnvio: amount(carrito.costoEnvio),
    total: amount(carrito.total),
  }
}

export function adaptarDireccion(payload) {
  // TODO: confirmar con backend si una dirección se devuelve directamente o bajo "direccion".
  const object = asObject(payload)
  const direccion = asObject(object.direccion ?? object)
  if (direccion.id === null || direccion.id === undefined || direccion.id === '') {
    throw new Error('La respuesta del servidor no contiene el identificador de la dirección.')
  }
  return {
    id: direccion.id,
    calle: direccion.calle ?? '',
    numeroExterior: direccion.numeroExterior ?? '',
    numeroInterior: direccion.numeroInterior ?? '',
    colonia: direccion.colonia ?? '',
    ciudad: direccion.ciudad ?? '',
    estado: direccion.estado ?? '',
    codigoPostal: direccion.codigoPostal ?? '',
    referencias: direccion.referencias ?? '',
    predeterminada: Boolean(direccion.predeterminada),
  }
}

export function adaptarDireccionEntrada(direccion) {
  // TODO: confirmar con backend si PUT requiere todos estos campos y si predeterminada=true actualiza las demás direcciones del usuario.
  return {
    calle: direccion.calle,
    numeroExterior: direccion.numeroExterior,
    numeroInterior: direccion.numeroInterior || null,
    colonia: direccion.colonia,
    ciudad: direccion.ciudad,
    estado: direccion.estado,
    codigoPostal: direccion.codigoPostal,
    referencias: direccion.referencias || null,
    predeterminada: Boolean(direccion.predeterminada),
  }
}

export function adaptarPedido(payload) {
  // TODO: confirmar con backend si pedidos se devuelven directamente o bajo "pedido".
  const object = asObject(payload)
  const pedido = asObject(object.pedido ?? object)
  if (pedido.id === null || pedido.id === undefined || pedido.id === '') {
    throw new Error('La respuesta del servidor no contiene el identificador del pedido.')
  }
  const direccion = pedido.direccion ? adaptarDireccion(pedido.direccion) : null
  const detalles = Array.isArray(pedido.detalles)
    ? pedido.detalles.map((detalle) => ({
      productoId: detalle.productoId,
      nombre: detalle.nombre ?? '',
      cantidad: Number(detalle.cantidad) || 0,
      precioUnitario: amount(detalle.precioUnitario),
      subtotal: amount(detalle.subtotal),
    }))
    : []

  return {
    id: pedido.id,
    folio: pedido.folio ?? '',
    fecha: pedido.fecha,
    subtotal: amount(pedido.subtotal),
    costoEnvio: amount(pedido.costoEnvio),
    total: amount(pedido.total),
    metodoPago: pedido.metodoPago ?? '',
    estado: pedido.estado ?? '',
    direccion,
    detalles,
  }
}

export function adaptarPedidoAdmin(payload) {
  // TODO: confirmar con backend si el cliente viene bajo "cliente", "usuario" u otra propiedad.
  const object = asObject(payload)
  const pedido = asObject(object.pedido ?? object)
  const cliente = asObject(pedido.cliente ?? pedido.usuario)
  const nombre = [cliente.nombre, cliente.apellidos].filter(Boolean).join(' ')

  return {
    ...adaptarPedido(payload),
    cliente: nombre || cliente.email
      ? { nombre, email: cliente.email ?? '' }
      : null,
  }
}

export function adaptarResumenAdmin(payload) {
  // TODO: confirmar con backend la forma del resumen y de productosStockBajo.
  const object = asObject(payload)
  return {
    totalPedidos: object.totalPedidos,
    ventasTotales: object.ventasTotales,
    productosStockBajo: adaptarLista(object.productosStockBajo),
  }
}
