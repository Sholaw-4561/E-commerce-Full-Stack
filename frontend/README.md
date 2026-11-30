# TECH PRIME - Frontend

Frontend React + Vite para el e-commerce. Consume la API usando `VITE_API_URL`.

## Iniciar en desarrollo

Desde la raíz del repositorio:

```powershell
cd frontend
npm install
npm run dev
```

Vite inicia en `http://localhost:5173`. Configura `VITE_API_URL` en `.env.local`; el ejemplo está en `.env.example`.

## Estructura

- `src/components/`: componentes reutilizables y formularios.
- `src/context/`: sesión y carrito compartidos.
- `src/hooks/`: carga reutilizable de direcciones.
- `src/pages/`: catálogo, autenticación y flujos del cliente.
- `src/pages/admin/`: resumen, productos, categorías y pedidos administrativos.
- `src/services/`: cliente HTTP, servicios y adaptadores del contrato.
- `src/utils/`: formato de moneda/fecha y constantes del dominio.
- `src/assets/`: recursos gráficos.

## Validar

```powershell
npm run lint
npm run build
```

Las rutas de administración requieren una sesión con rol `Administrador`. Las formas exactas de algunas respuestas y el soporte para incluir registros inactivos están señalados con TODO en los servicios/adaptadores hasta confirmar el contrato con el backend.
