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

## Base de datos y usuarios iniciales

Desde `backend`, configura `ConnectionStrings:DefaultConnection` mediante
User Secrets, sin guardar la cadena en el repositorio, y aplica las migraciones:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<cadena SQL Server>"
dotnet tool restore
dotnet ef database update
```

El seed crea, si falta el correo, cuatro administradores (`moises@tienda.local`,
`alvaro@tienda.local`, `andre@tienda.local`, `angel@tienda.local`) y el cliente
`jair@tienda.local`. Configura cada contraseña mediante User Secrets o las
variables `Seed__Moises__Password`, `Seed__Alvaro__Password`,
`Seed__Andre__Password`, `Seed__Angel__Password` y `Seed__Jair__Password`.
Si falta una contraseña se omite esa cuenta; las cuentas existentes no se
modifican. `AdminSeed:Email` y `AdminSeed:Password` siguen disponibles como
alternativa compatible.

En producción configura fuera de la imagen `ConnectionStrings__DefaultConnection`,
`Jwt__SigningKey`, `Cors__AllowedOrigins__0` y las variables
`Seed__*__Password` necesarias. Nunca incluyas sus valores en la imagen o el
repositorio. El Dockerfile usa el directorio `backend` como contexto y permite
configurar el puerto mediante `ASPNETCORE_URLS`:

```powershell
docker build -t tienda-backend .\backend
```

Las contraseñas `PruebaLocal-123` y similares de los scripts son ficticias y
exclusivas para pruebas locales, no credenciales de despliegue.

Para preparar un catálogo de tecnología, ejecuta manualmente
`backend\pruebas\catalogo-demo.sql` en SSMS contra `TiendaDB`. El script no
modifica registros existentes; sus imágenes de Picsum son ilustrativas y
dependen de un servicio externo. En los pedidos se muestra la URL actual del
producto, no una copia histórica de la imagen.

La suite `backend\pruebas\fase6.ps1` necesita PowerShell 7 y una API de desarrollo
apuntando a una base aislada. Los casos administrativos se omiten si no se
configuran `TEST_ADMIN_EMAIL` y `TEST_ADMIN_PASSWORD`; la suite crea datos que
permanecen en esa base. Sin administrador, pasa `-ProductoPruebaId` con el ID
de un producto activo con stock en la base aislada para probar el flujo de compra
y el aislamiento de renglones y pedidos.

Las herramientas `dotnet ef` usan una fábrica de diseño que carga la conexión
SQL sin arrancar la API ni requerir configuración JWT. Para iniciar la API sí
debe estar configurada la clave JWT.

La migración `ConcurrenciaStock` exige que ningún producto tenga stock negativo;
revisa y corrige esos datos antes de aplicarla. El CHECK no los corrige.

Para verificar la fase 7, inicia la API contra una **base aislada de pruebas**
ya migrada y configura `ADMIN_SEED_EMAIL` y `ADMIN_SEED_PASSWORD` con las
credenciales del administrador de esa base. El script crea datos que permanecen
en ella; `SqlServer` y `Database` deben identificar la misma base que usa la API.
Requiere `sqlcmd`, autenticación integrada de Windows y la herramienta local
`dotnet ef` restaurada:

```powershell
.\backend\pruebas\fase7.ps1 -SqlServer '.\SQLEXPRESS' -Database 'NombreBaseDePruebas' -ConfirmarBaseDePruebas
```

Las solicitudes paralelas incluyen dos checkouts del mismo carrito; se sincronizan antes de enviarse y se comprueba que
sus intervalos HTTP se solapen; esto no garantiza que las sentencias SQL
coincidan exactamente. En PowerShell anterior a 7 se utilizan procesos `Start-Job`.

## Verificación

```powershell
npm run lint
npm run build
```
