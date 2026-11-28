export const entidades = [
  {
    nombre: 'Usuario',
    atributos: ['id', 'nombre', 'correo', 'telefono'],
  },
  {
    nombre: 'Categoria',
    atributos: ['id', 'nombre', 'descripcion'],
  },
  {
    nombre: 'Producto',
    atributos: ['id', 'categoriaId', 'nombre', 'descripcion', 'precio', 'stock'],
  },
  {
    nombre: 'Direccion',
    atributos: ['id', 'usuarioId', 'calle', 'ciudad', 'estado', 'codigoPostal'],
  },
  {
    nombre: 'Carrito',
    atributos: ['id', 'usuarioId', 'estado', 'creadoEn'],
  },
  {
    nombre: 'DetalleCarrito',
    atributos: ['id', 'carritoId', 'productoId', 'cantidad', 'precioUnitario'],
  },
  {
    nombre: 'Pedido',
    atributos: ['id', 'usuarioId', 'direccionId', 'fecha', 'estado', 'total'],
  },
  {
    nombre: 'DetallePedido',
    atributos: ['id', 'pedidoId', 'productoId', 'cantidad', 'precioUnitario'],
  },
]
