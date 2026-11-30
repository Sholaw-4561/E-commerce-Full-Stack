export const ROLES = Object.freeze({
  CLIENTE: 'Cliente',
  ADMINISTRADOR: 'Administrador',
})

export const ESTADOS_PEDIDO = Object.freeze({
  PENDIENTE: 'Pendiente',
  PAGADO: 'Pagado',
  ENVIADO: 'Enviado',
  ENTREGADO: 'Entregado',
  CANCELADO: 'Cancelado',
})

export const TRANSICIONES_ESTADO_PEDIDO = Object.freeze({
  [ESTADOS_PEDIDO.PENDIENTE]: Object.freeze([
    ESTADOS_PEDIDO.PAGADO,
    ESTADOS_PEDIDO.CANCELADO,
  ]),
  [ESTADOS_PEDIDO.PAGADO]: Object.freeze([
    ESTADOS_PEDIDO.ENVIADO,
    ESTADOS_PEDIDO.CANCELADO,
  ]),
  [ESTADOS_PEDIDO.ENVIADO]: Object.freeze([ESTADOS_PEDIDO.ENTREGADO]),
  [ESTADOS_PEDIDO.ENTREGADO]: Object.freeze([]),
  [ESTADOS_PEDIDO.CANCELADO]: Object.freeze([]),
})

export const CLASES_ESTADO_PEDIDO = Object.freeze({
  [ESTADOS_PEDIDO.PENDIENTE]: 'estado-badge estado-badge-pendiente',
  [ESTADOS_PEDIDO.PAGADO]: 'estado-badge estado-badge-pagado',
  [ESTADOS_PEDIDO.ENVIADO]: 'estado-badge estado-badge-envio',
  [ESTADOS_PEDIDO.ENTREGADO]: 'estado-badge estado-badge-exito',
  [ESTADOS_PEDIDO.CANCELADO]: 'estado-badge estado-badge-cancelado',
})

export const METODOS_PAGO = Object.freeze({
  TARJETA: 'Tarjeta',
  TRANSFERENCIA: 'Transferencia',
  CONTRA_ENTREGA: 'ContraEntrega',
})

export const OPCIONES_METODO_PAGO = Object.freeze([
  { valor: METODOS_PAGO.TARJETA, etiqueta: 'Tarjeta (simulado, no se pedirán datos)' },
  { valor: METODOS_PAGO.TRANSFERENCIA, etiqueta: 'Transferencia' },
  { valor: METODOS_PAGO.CONTRA_ENTREGA, etiqueta: 'Pago contra entrega' },
])
