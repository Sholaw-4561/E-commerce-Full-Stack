# E-commerce Full Stack

Proyecto con frontend React + Vite y API ASP.NET Core .NET 10.

## Estructura

```text
backend/                 API .NET 10 y persistencia JSON actual
frontend/
  public/
  src/
    components/          Componentes reutilizables
    pages/               Vistas completas
    services/             Integración frontend pendiente
    context/              Estado compartido pendiente
    utils/                Utilidades
    assets/               Imágenes y recursos estáticos
    data/                 Datos de demostración
    models/               Metadatos de entidades existentes
    App.jsx
    main.jsx
```

La aplicación frontend canónica vive en `frontend/`. Los datos de `frontend/src/data/products.js` son de demostración y deben retirarse al conectar el catálogo a la API.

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

Vite sirve el frontend en `http://localhost:5173` por defecto. Copia `.env.example` a `.env.local` para configurar `VITE_API_URL`; la integración con la API aún está pendiente.

## Verificación

```powershell
npm run lint
npm run build
```
