# API de Gestión de Recetas de Cocina

Esta es una API REST desarrollada con .NET 9.0 para gestionar recetas de cocina, ingredientes y pasos de preparación.

## Características

- ? CRUD completo para Recetas, Ingredientes y Pasos de Preparación
- ? Entity Framework Core con SQL Server
- ? Autenticación y autorización con ASP.NET Core Identity
- ? Data seeding modular con 3 recetas de ejemplo
- ? Validaciones de modelo
- ? Documentación con Swagger UI

## Estructura de la Base de Datos

### Entidades

1. **Recetas**
   - Id (PK)
   - Nombre (requerido, 3-100 caracteres)
   - Descripción
   - Tiempo estimado de preparación (minutos)

2. **Ingredientes**
   - Id (PK)
   - Nombre (requerido, 3-50 caracteres)
   - Cantidad
   - Unidad de medida
   - RecetaId (FK)

3. **Pasos de Preparación**
   - Id (PK)
   - Descripción (requerido, 10-1000 caracteres)
   - Orden
   - RecetaId (FK)

## Datos de Ejemplo

La aplicación incluye 3 recetas pre-cargadas:

1. **Ensalada César** (20 min)
   - Lechuga romana, Pollo a la parrilla, Aderezo César
   - 3 pasos de preparación

2. **Pasta Carbonara** (30 min)
   - Pasta espagueti, Crema de leche, Huevo, Queso parmesano
   - 3 pasos de preparación

3. **Sopa de Tomate** (40 min)
   - Tomates frescos, Albahaca
   - 3 pasos de preparación

## Endpoints de la API

### Autenticación
- `POST /api/Auth/register` - Registrar nuevo usuario
- `POST /api/Auth/login` - Iniciar sesión
- `POST /api/Auth/logout` - Cerrar sesión

### Recetas
- `GET /api/Recetas` - Obtener todas las recetas
- `GET /api/Recetas/{id}` - Obtener receta por ID
- `POST /api/Recetas` - Crear nueva receta
- `PUT /api/Recetas/{id}` - Actualizar receta
- `DELETE /api/Recetas/{id}` - Eliminar receta

### Ingredientes
- `GET /api/Ingredientes` - Obtener todos los ingredientes
- `GET /api/Ingredientes/{id}` - Obtener ingrediente por ID
- `GET /api/Ingredientes/ByReceta/{recetaId}` - Obtener ingredientes por receta
- `POST /api/Ingredientes` - Crear nuevo ingrediente
- `PUT /api/Ingredientes/{id}` - Actualizar ingrediente
- `DELETE /api/Ingredientes/{id}` - Eliminar ingrediente

### Pasos de Preparación
- `GET /api/PasosPreparacion` - Obtener todos los pasos
- `GET /api/PasosPreparacion/{id}` - Obtener paso por ID
- `GET /api/PasosPreparacion/ByReceta/{recetaId}` - Obtener pasos por receta
- `POST /api/PasosPreparacion` - Crear nuevo paso
- `PUT /api/PasosPreparacion/{id}` - Actualizar paso
- `DELETE /api/PasosPreparacion/{id}` - Eliminar paso

## Instalación y Configuración

### Prerrequisitos
- .NET 9.0 SDK
- SQL Server LocalDB o SQL Server

### Pasos para ejecutar

1. Clonar el repositorio
2. Restaurar paquetes NuGet:
   ```bash
   dotnet restore
   ```

3. Configurar la cadena de conexión en `appsettings.json` si es necesario

4. Aplicar migraciones (si no se aplicaron automáticamente):
   ```bash
   dotnet ef database update
   ```

5. Ejecutar la aplicación:
   ```bash
   dotnet run
   ```

6. Navegar a `https://localhost:{puerto}/swagger` para ver la documentación de la API

## Configuración de Base de Datos

La aplicación está configurada para usar SQL Server LocalDB por defecto. La cadena de conexión se encuentra en `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=RecetasCocinaDB;Trusted_Connection=true;MultipleActiveResultSets=true"
  }
}
```

## Autenticación

La API utiliza ASP.NET Core Identity para la autenticación. Los usuarios deben registrarse primero y luego iniciar sesión para acceder a los endpoints protegidos.

### Ejemplo de registro:
```json
{
  "email": "usuario@ejemplo.com",
  "password": "Password123"
}
```

## Tecnologías Utilizadas

- .NET 9.0
- ASP.NET Core Web API
- Entity Framework Core 9.0
- SQL Server
- ASP.NET Core Identity
- Swagger UI

## Estructura del Proyecto

```
Recetas_Cocina_API/
??? Controllers/          # Controladores de la API
??? Data/                # Contexto de base de datos (RecetasDbContext)
??? DTOs/                # Objetos de transferencia de datos
??? Models/              # Modelos de entidades
??? Seeders/             # Data seeders organizados por entidad
??? Migrations/          # Migraciones de EF Core
??? Program.cs           # Configuración de la aplicación
??? appsettings.json     # Configuración de la aplicación
```

## Data Seeding Modular

Los datos de prueba están organizados en seeders separados:

- `RecetasSeeder.cs` - Datos de las recetas
- `IngredientesSeeder.cs` - Datos de los ingredientes
- `PasosPreparacionSeeder.cs` - Datos de los pasos de preparación

Esta estructura modular facilita el mantenimiento y la escalabilidad del proyecto.

## Próximas Mejoras

- [ ] Implementar JWT tokens para autenticación stateless
- [ ] Agregar autorización basada en roles
- [ ] Implementar caching
- [ ] Agregar logging avanzado
- [ ] Implementar paginación en los endpoints GET
- [ ] Agregar filtros y búsqueda avanzada
- [ ] Implementar Azure deployment
- [ ] Configurar SSRS para reportes