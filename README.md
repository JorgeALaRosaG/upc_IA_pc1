# ProductApp - ASP.NET Core MVC Application

Aplicación web ASP.NET Core MVC con Clean Architecture para gestión de productos.

## 🏗️ Estructura del Proyecto

```
ProductApp/
├── src/
│   ├── Domain/           # Capa de Dominio
│   │   ├── Entities/    # Entidades del negocio
│   │   └── Interfaces/  # Interfaces de repositorios
│   ├── Application/     # Capa de Aplicación
│   │   ├── DTOs/        # Objetos de Transferencia de Datos
│   │   ├── Interfaces/  # Interfaces de servicios
│   │   └── Services/    # Implementación de servicios
│   ├── Infrastructure/  # Capa de Infraestructura
│   │   ├── Data/        # Contexto de Entity Framework
│   │   └── Repositories/# Implementación de repositorios
│   └── Presentation/    # Capa de Presentación (MVC)
│       ├── Controllers/ # Controladores
│       ├── Views/       # Vistas Razor
│       └── wwwroot/    # Archivos estáticos
└── ProductApp.sln       # Solución Visual Studio
```

## 🚀 Instrucciones de Ejecución

### Prerrequisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server](https://www.microsoft.com/es-es/sql-server/sql-server-downloads) (Express o superior)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) o [VS Code](https://code.visualstudio.com/)

### Paso 1: Restaurar Paquetes

```bash
dotnet restore
```

### Paso 2: Configurar Base de Datos

1. Asegúrate de tener SQL Server ejecutándose
2. Actualiza la cadena de conexión en `src/Presentation/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=TU_SERVIDOR;Database=ProductAppDB;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

### Paso 3: Crear la Base de Datos

Ejecuta las migraciones de Entity Framework Core:

```bash
cd src/Presentation
dotnet ef database update
```

O crea la base de datos manualmente ejecutando el script SQL generado.

### Paso 4: Ejecutar la Aplicación

```bash
cd src/Presentation
dotnet run
```

La aplicación estará disponible en: `http://localhost:5000`

## 📦 Funcionalidades

- ✅ Listar todos los productos
- ✅ Ver detalles de un producto
- ✅ Crear nuevo producto
- ✅ Editar producto existente
- ✅ Eliminar producto (soft delete)
- ✅ Validación de datos
- ✅ Manejo de errores global

## 🛠️ Tecnologías Utilizadas

- .NET 8
- ASP.NET Core MVC
- Entity Framework Core 8
- SQL Server
- Bootstrap 5
- Clean Architecture

## 📁 Estructura de Capas

| Capa | Responsabilidad |
|------|-----------------|
| **Domain** | Entidades y reglas de negocio |
| **Application** | Lógica de aplicación y servicios |
| **Infrastructure** | Acceso a datos y repositorios |
| **Presentation** | Interfaz de usuario MVC |

## 🔧 Comandos Útiles

```bash
# Restaurar paquetes
dotnet restore

# Compilar el proyecto
dotnet build

# Ejecutar migraciones
dotnet ef database update

# Crear nueva migración
dotnet ef migrations add InitialCreate

# Eliminar base de datos
dotnet ef database drop
```

## 📝 Notas

- La aplicación usa **soft delete** (eliminación lógica) - los productos no se eliminan físicamente de la base de datos
- Por defecto, solo muestra productos activos (filtro global en EF Core)
- La conexión a SQL Server usa autenticación de Windows

---

¡Gracias por usar ProductApp! 🚀