# TECH PRIME - Frontend

Interfaz de tienda construida con React y Vite. Esta carpeta contiene el proyecto frontend que se ejecuta en `localhost:5173`.

## Iniciar en desarrollo

```powershell
cd E-commer
npm install
npm run dev
```

## Contenido

- Catálogo de demostración en `Data/products.js`, con imágenes en `img/`.
- `Services/productService.js` es el punto de entrada para cargar productos.
- Filtro por categoría y carrito temporal en el estado de React.
- Registro, inicio de sesión y dirección son demostraciones locales; no se guardan en un servidor.

## Integración con el backend

Reemplaza la implementación de `getProducts()` en `Services/productService.js` por la petición HTTP al endpoint de catálogo. La interfaz consume cada producto con esta forma:

- `id`: identificador estable
- `nombre`, `descripcion`, `categoria`
- `precio`: número en MXN
- `stock`: unidades disponibles
- `imagen`: URL o ruta pública de la imagen

Los datos actuales usan imágenes locales importadas desde `img/`. Para producción, el backend puede devolver una URL pública en `imagen`. El carrito, las cuentas y las direcciones todavía viven en memoria y deberán conectarse a sus endpoints para persistirlos.

## Validación

```powershell
npm run lint
npm run build
```
