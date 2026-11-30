# E-commerce Full Stack

Proyecto con frontend React + Vite y API ASP.NET Core .NET 10.

## Estructura

```text
backend/                 API .NET 10, EF Core y SQL Server
frontend/
  public/
  src/
    components/          Componentes reutilizables y formularios
    context/              Sesión y carrito compartidos
    hooks/                Hooks reutilizables
    pages/                Catálogo y flujos del cliente
      admin/              Panel de administración
    services/             Cliente HTTP, servicios y adaptadores
    utils/                Formatos y constantes del dominio
    assets/               Recursos gráficos
    App.jsx
    main.jsx
```

La aplicación frontend canónica vive en `frontend/` y consume la API mediante `VITE_API_URL`. El catálogo no usa una lista fija de productos.

## Ejecutar el backend

Desde la raíz del repositorio:

```powershell
cd backend
dotnet run --launch-profile http
```

El perfil HTTP usa `http://localhost:5085`. El perfil HTTPS usa `https://localhost:7120` y también expone HTTP en `http://localhost:5085`.

## Ejecutar el frontend

Desde la raíz del repositorio:

```powershell
cd frontend
npm install
npm run dev
```

Vite sirve el frontend en `http://localhost:5173` por defecto. Copia `.env.example` a `.env.local` para configurar `VITE_API_URL`. Algunos detalles del contrato de respuestas y del listado administrativo de registros inactivos están marcados con TODO en el frontend para confirmarlos con el backend.

## Seguridad del backend

Configura `Jwt:SigningKey` mediante User Secrets o la variable de entorno
`Jwt__SigningKey`; debe contener al menos 32 bytes. `Jwt:Issuer`,
`Jwt:Audience` y `Jwt:AccessTokenMinutes` tienen valores de desarrollo en
`appsettings.Development.json`.

El CORS local permite Vite en el puerto 5173. En el entorno publicado configura
los orígenes permitidos mediante `Cors__AllowedOrigins__0` y los índices
siguientes. No se permite ningún origen por defecto en producción.

El administrador inicial se crea solo cuando se configuran conjuntamente
`AdminSeed:Email` y `AdminSeed:Password` (o `AdminSeed__Email` y
`AdminSeed__Password`). Usa una contraseña de 16 a 64 caracteres. El seed no
aplica migraciones automáticamente; la base de datos debe estar migrada antes
de iniciar el backend.

Las herramientas `dotnet ef` usan una fábrica de diseño que carga la conexión
SQL sin arrancar la API ni requerir configuración JWT. Para iniciar la API sí
debe estar configurada la clave JWT.

## Verificación

```powershell
npm run lint
npm run build
```
