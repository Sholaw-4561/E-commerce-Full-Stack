function asObject(value) {
  return value && typeof value === 'object' && !Array.isArray(value) ? value : {}
}

function amount(value) {
  if (value === null || value === undefined || value === '') return null
  const parsed = Number(value)
  return Number.isFinite(parsed) ? parsed : null
}

export function adaptarLista(payload, property = 'items') {
  if (Array.isArray(payload)) return payload
  const object = asObject(payload)
  if (Array.isArray(object[property])) return object[property]
  throw new Error(`La respuesta del servidor no contiene una colección "${property}".`)
}

export function adaptarUsuario(payload) {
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
  const object = asObject(payload)
  return asObject(object.producto ?? object)
}

export function adaptarProductoEntrada(producto) {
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
  return {
    nombre: categoria.nombre,
    descripcion: categoria.descripcion || null,
    activa: Boolean(categoria.activa),
  }
}

export function adaptarRespuestaAuth(payload) {
  const object = asObject(payload)
  return {
    token: object.token ?? object.accessToken ?? null,
    usuario: adaptarUsuario(object),
  }
}

export function adaptarCarrito(payload) {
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
      imagenUrl: detalle.imagenUrl ?? null,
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
  const object = asObject(payload)
  return {
    totalPedidos: object.totalPedidos,
    ventasTotales: object.ventasTotales,
    productosStockBajo: adaptarLista(object.productosStockBajo),
  }
}
