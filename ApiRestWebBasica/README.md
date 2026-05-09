# API REST + WEB básica con Swagger

Este proyecto es un ejemplo simple hecho con ASP.NET Core Web API.

Incluye:

- API REST de productos.
- Swagger habilitado.
- Página web básica en `wwwroot` que consume la API.
- CRUD básico en memoria: listar, buscar, crear, actualizar y eliminar productos.

## Requisitos

Tener instalado el SDK de .NET 8.

## Cómo ejecutarlo

Abre una terminal dentro de la carpeta del proyecto y ejecuta:

```bash
dotnet restore
dotnet run
```

Luego abre:

```text
http://localhost:5000
```

Para Swagger:

```text
http://localhost:5000/swagger
```

## Endpoints principales

```text
GET    /api/productos
GET    /api/productos/{id}
POST   /api/productos
PUT    /api/productos/{id}
DELETE /api/productos/{id}
```

## Ejemplo de JSON para crear un producto

```json
{
  "nombre": "Monitor",
  "precio": 1200,
  "stock": 6,
  "categoria": "Tecnología"
}
```

## Nota

Los datos se guardan en memoria. Eso significa que al cerrar y volver a abrir la aplicación, los productos vuelven a los datos de ejemplo iniciales.

## Despliegue en Render con Docker

Este proyecto incluye un Dockerfile preparado para Render.

Configuración recomendada en Render:

- New > Web Service
- Conectar repositorio de GitHub
- Language: Docker
- Dockerfile Path: Dockerfile
- Branch: main
- Instance Type: Free o el plan que prefieras

El proyecto escucha en el puerto 10000, que es el puerto esperado por Render por defecto.

Rutas después del despliegue:

- Web: https://TU-SERVICIO.onrender.com/
- Swagger: https://TU-SERVICIO.onrender.com/swagger
- API productos: https://TU-SERVICIO.onrender.com/api/productos
