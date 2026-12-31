<div align="center">

# ServiClose

**Descubre negocios y servicios cerca de ti**

Una plataforma web para explorar comercios locales, consultar sus datos de contacto y administrar su presencia desde un panel sencillo.

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![React](https://img.shields.io/badge/React-19-61DAFB?logo=react&logoColor=20232A)](https://react.dev/)
[![TypeScript](https://img.shields.io/badge/TypeScript-6-3178C6?logo=typescript&logoColor=white)](https://www.typescriptlang.org/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/sql-server)
[![Demo](https://img.shields.io/badge/Demo-disponible-22c55e)](https://serviclose.abrahamrahe9401.workers.dev)

</div>

## Demo
Por favor se paciente, el servidor tarda en cargar aprox 2 min.
**Aplicación:** [https://serviclose.abrahamrahe9401.workers.dev](https://serviclose.abrahamrahe9401.workers.dev)

**API:** [https://serviclose-api-abraham.azurewebsites.net](https://serviclose-api-abraham.azurewebsites.net)

La aplicación está preparada para una demostración completa:

1. Crea una cuenta desde **Crear una cuenta nueva** o inicia sesión.
2. Explora los negocios disponibles, busca por nombre, descripción o categoría y usa los filtros.
3. Abre el detalle de un negocio para ver su portada y datos de contacto.
4. Si tienes una cuenta con rol `Admin`, entra al panel de administración.
5. Desde el panel puedes crear, editar, activar, desactivar y eliminar negocios y categorías.

> Las cuentas demo y las credenciales administrativas deben proporcionarse por separado; no se incluyen credenciales ni secretos en este repositorio.

## Qué puede hacer

- Registrar usuarios e iniciar sesión con autenticación JWT.
- Crear cuentas con el rol `UsuarioRegistrado`.
- Buscar negocios por nombre, descripción o categoría.
- Filtrar el catálogo por categorías.
- Consultar el detalle de cada negocio.
- Mostrar teléfono, correo electrónico, sitio web e imagen de portada.
- Crear y administrar categorías desde el panel de administración.
- Crear, editar, publicar y desactivar negocios.
- Gestionar categorías asociadas a cada negocio.
- Eliminar registros y reemplazar imágenes de portada.
- Guardar la sesión del usuario en el navegador.

## Estado actual

**Versión funcional para demo.** El catálogo, las cuentas, la autenticación, la interfaz de exploración y el panel administrativo están integrados con la API y SQL Server.

El proyecto continúa siendo un MVP: la geolocalización aún no está integrada.

### Próximas mejoras

- [ ] Ubicación geográfica y detección de negocios cercanos.
- [ ] Búsqueda por distancia.
- [ ] Coordenadas y dirección de cada negocio.
- [ ] Protección más estricta de las operaciones administrativas en la API.

## Tecnologías

| Capa | Tecnología |
| --- | --- |
| Frontend | React 19, TypeScript, Vite |
| Backend | ASP.NET Core 10, C#, ASP.NET Identity |
| Autenticación | JWT Bearer |
| Base de datos | SQL Server, Entity Framework Core |
| Archivos | Cloudflare R2 / API compatible con S3 |
| Documentación API | Swagger / OpenAPI |
| Pruebas | MSTest |

## Arquitectura

```text
ServiClose/
├── Frontend/
│   └── src/
│       ├── components/       # Catálogo, detalle y administración
│       ├── services/         # Comunicación con la API y sesión JWT
│       └── types/            # Modelos usados por React
└── Backend/ServiClose/
    ├── Controllers/          # Endpoints REST
    ├── DTOs/                 # Contratos de entrada y salida
    ├── Entidades/           # Modelo de dominio
    ├── Mappers/             # Conversión entidad/DTO
    ├── Services/            # Reglas de negocio y autenticación
    ├── Data/                # DbContext y persistencia
    ├── Migrations/          # Migraciones de Entity Framework Core
    └── Validaciones/        # Validación de datos e imágenes
```

