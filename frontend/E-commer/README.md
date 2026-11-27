# TECH PRIME - Frontend

Interfaz de tienda construida con React y Vite. Esta carpeta contiene el proyecto frontend que se ejecuta en `localhost:5173`.

## Iniciar en desarrollo

```powershell
cd frontend\E-commer
npm install
npm run dev
```

## Contenido

- Catálogo de productos de demostración en `Data/products.js`.
- Filtro por categoría y carrito temporal en el estado de React.
- Header existente, conservado sin cambios.
- Campos iniciales para las entidades en `src/models/entities.js`.

## Entidades previstas para el backend

- **Usuario:** `id`, `nombre`, `correo`, `telefono`
- **Categoria:** `id`, `nombre`, `descripcion`
- **Producto:** `id`, `categoriaId`, `nombre`, `descripcion`, `precio`, `stock`
- **Direccion:** `id`, `usuarioId`, `calle`, `ciudad`, `estado`, `codigoPostal`
- **Carrito:** `id`, `usuarioId`, `estado`, `creadoEn`
- **DetalleCarrito:** `id`, `carritoId`, `productoId`, `cantidad`, `precioUnitario`
- **Pedido:** `id`, `usuarioId`, `direccionId`, `fecha`, `estado`, `total`
- **DetallePedido:** `id`, `pedidoId`, `productoId`, `cantidad`, `precioUnitario`

Las entidades son una guía inicial, no implementan persistencia ni operaciones CRUD. La interfaz queda lista para conectar los servicios y endpoints cuando se agregue el backend.

## Validar

```powershell
npm run lint
npm run build
```
