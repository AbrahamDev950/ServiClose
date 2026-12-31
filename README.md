<div align="center">

# ServiClose

**Descubre negocios y servicios cerca de ti**

Una plataforma para conectar personas con negocios locales. ServiClose centraliza información útil sobre comercios cercanos y permite gestionar su catálogo desde una API moderna.

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![React](https://img.shields.io/badge/React-19-61DAFB?logo=react&logoColor=20232A)](https://react.dev/)
[![TypeScript](https://img.shields.io/badge/TypeScript-6-3178C6?logo=typescript&logoColor=white)](https://www.typescriptlang.org/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/sql-server)

</div>

---

## Acerca del proyecto

**ServiClose** está diseñado para ayudar a los usuarios a encontrar servicios y negocios locales de forma rápida. Los establecimientos son registrados y administrados por el propietario del proyecto, con información de contacto, descripción, categoría, estado e imagen de portada.

El objetivo principal es ofrecer una experiencia cercana, sencilla y adaptable para distintos tipos de comercios.

> El repositorio está en desarrollo activo. La interfaz web y la detección de negocios cercanos al usuario continuarán evolucionando.



### Próximas mejoras

- [ ] Identificación de negocios cercanos mediante ubicación geográfica.
- [ ] Búsqueda por nombre, categoría y distancia.
- [ ] Dirección y coordenadas geográficas de cada negocio.
- [ ] Filtros por horario, disponibilidad y ubicación.

## Tecnologías

| Capa | Tecnología |
| --- | --- |
| Frontend | React 19, TypeScript, Vite |
| Backend | ASP.NET Core 10, C# |
| Base de datos | SQL Server, Entity Framework Core |
| Archivos | Cloudflare R2 / AWS S3-compatible API |
| Pruebas | MSTest |




## Arquitectura

```text
ServiClose/
├── Frontend/                  # Aplicación web React
│   ├── src/
│   ├── public/
│   └── package.json
└── Backend/ServiClose/
    └── ServiClose/
        ├── Controllers/       # Endpoints REST
        ├── DTOs/              # Contratos de entrada y salida
        ├── Entidades/         # Modelo de dominio
        ├── Mappers/           # Conversión entidad/DTO
        ├── Services/          # Reglas de negocio
        ├── Data/              # DbContext y persistencia
        ├── Migrations/        # Migraciones de EF Core
        └── Validaciones/      # Validación de datos e imágenes
```


## Estado del proyecto

ServiClose se encuentra en desarrollo. Actualmente cuenta con una API para administrar negocios y categorías, persistencia con SQL Server y carga de imágenes. La interfaz principal y las funciones de geolocalización están pendientes de integración.

