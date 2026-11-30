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
