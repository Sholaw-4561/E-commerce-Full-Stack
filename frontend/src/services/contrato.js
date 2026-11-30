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
  return asObject(object.usuario ?? object.user ?? object)
}

export function adaptarProducto(payload) {
  // TODO: confirmar con backend si el detalle de producto se envuelve en "producto".
  const object = asObject(payload)
  return asObject(object.producto ?? object)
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

export function adaptarResumenAdmin(payload) {
  // TODO: confirmar con backend la forma de productosStockBajo en el resumen.
  const object = asObject(payload)
  return {
    totalPedidos: object.totalPedidos,
    ventasTotales: object.ventasTotales,
    productosStockBajo: adaptarLista(object.productosStockBajo),
  }
}
