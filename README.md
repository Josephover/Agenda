# ?? Agenda Personal - Sistema MVC con SQL Server

## ?? Descripción del Proyecto

Sistema de gestión de agenda personal desarrollado con arquitectura MVC utilizando C# (.NET 10) y SQL Server. Este proyecto académico implementa un sistema completo de gestión de contactos, eventos/citas, recordatorios y autenticación de usuarios con roles.

---

## ?? Características Principales

### ? Sistema de Autenticación
- Login y registro de usuarios
- Manejo de sesiones
- Sistema de roles (Administrador y Usuario)
- Validación de credenciales

### ?? Gestión de Contactos
- CRUD completo de contactos personales
- Campos: Nombre, Email, Teléfonos, Dirección, Empresa, Cargo, Fecha de Nacimiento, Notas
- Marcar contactos como favoritos
- Búsqueda de contactos por nombre o email
- Vista de detalles completos

### ?? Gestión de Eventos/Citas
- CRUD completo de eventos
- Categorías: Trabajo, Personal, Estudio, Salud
- Estados: Pendiente, Completado, Cancelado
- Prioridades: Alta, Media, Baja
- Campos: Título, Descripción, Fechas, Ubicación, Notas
- Eventos de todo el día
- Filtrado por categoría y estado

### ? Sistema de Recordatorios
- Múltiples recordatorios por evento
- Configuración de tiempo anticipado (15 min, 30 min, 1 hora, 1 día)
- Tipos de notificación (Sistema, Email, SMS)
- Estado de envío (Pendiente, Enviado)

### ?? Dashboard Interactivo
- Estadísticas del usuario (contactos, eventos, pendientes, recordatorios)
- Vista de eventos del día
- Próximos eventos (7 días)
- Accesos rápidos a funcionalidades principales

---

## ??? Arquitectura del Proyecto

### Patrón MVC (Model-View-Controller)

```
Agenda/
??? Controllers/          # Controladores MVC
?   ??? AuthController.cs
?   ??? DashboardController.cs
?   ??? ContactosController.cs
?   ??? EventosController.cs
??? Models/              # Modelos de dominio
?   ??? Rol.cs
?   ??? Usuario.cs
?   ??? Categoria.cs
?   ??? EstadoEvento.cs
?   ??? Contacto.cs
?   ??? Evento.cs
?   ??? Recordatorio.cs
?   ??? EventoContacto.cs
?   ??? ViewModels/      # ViewModels
?       ??? LoginViewModel.cs
?       ??? RegisterViewModel.cs
?       ??? DashboardViewModel.cs
??? Views/               # Vistas Razor
?   ??? Shared/
?   ?   ??? _Layout.cshtml
?   ?   ??? _ValidationScriptsPartial.cshtml
?   ??? Auth/
?   ?   ??? Login.cshtml
?   ?   ??? Register.cshtml
?   ??? Dashboard/
?   ?   ??? Index.cshtml
?   ??? Contactos/
?   ?   ??? Index.cshtml
?   ?   ??? Create.cshtml
?   ?   ??? Edit.cshtml
?   ?   ??? Details.cshtml
?   ?   ??? Delete.cshtml
?   ??? Eventos/
?       ??? Index.cshtml
?       ??? Create.cshtml
?       ??? Edit.cshtml
?       ??? Details.cshtml
?       ??? Delete.cshtml
??? Services/            # Lógica de negocio
?   ??? AuthService.cs
?   ??? ContactoService.cs
?   ??? EventoService.cs
??? Data/                # Contexto de base de datos
?   ??? AgendaDbContext.cs
??? Filters/             # Filtros personalizados
?   ??? AuthorizationFilters.cs
??? Program.cs           # Configuración de la aplicación

Database/
??? CreateDatabase.sql   # Script de creación de BD
```

---

## ??? Base de Datos

### Estructura de Tablas

1. **Roles** - Roles del sistema
2. **Usuarios** - Usuarios con autenticación
3. **Categorias** - Categorías de eventos
4. **EstadosEvento** - Estados de eventos
5. **Contactos** - Contactos personales
6. **Eventos** - Eventos/Citas
7. **Recordatorios** - Recordatorios de eventos
8. **EventosContactos** - Relación muchos a muchos

### Características de la BD
- ? Claves primarias y foráneas
- ? Índices para optimización
- ? Restricciones CHECK
- ? Valores por defecto
- ? Triggers para auditoría
- ? Vistas para consultas complejas
- ? Procedimientos almacenados
- ? Funciones personalizadas

---

## ?? Instalación y Configuración

### Requisitos Previos
- Visual Studio 2022 o superior
- .NET 10 SDK
- SQL Server 2019 o superior (o SQL Server LocalDB)
- SQL Server Management Studio (opcional)

### Pasos de Instalación

1. **Clonar o descargar el proyecto**
   ```bash
   git clone [url-del-repositorio]
   cd Agenda
   ```

2. **Crear la base de datos**
   - Abrir SQL Server Management Studio
   - Conectarse al servidor local
   - Abrir el archivo `Database/CreateDatabase.sql`
   - Ejecutar el script completo (F5)
   - Verificar que la base de datos `AgendaPersonalDB` fue creada

3. **Configurar la cadena de conexión**
   - Abrir `appsettings.json`
   - Modificar la cadena de conexión si es necesario:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=AgendaPersonalDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
     }
   }
   ```

4. **Restaurar paquetes NuGet**
   ```bash
   dotnet restore
   ```

5. **Compilar el proyecto**
   ```bash
   dotnet build
   ```

6. **Ejecutar la aplicación**
   ```bash
   dotnet run
   ```
   O presionar F5 en Visual Studio

7. **Acceder a la aplicación**
   - La aplicación se abrirá en: `https://localhost:[puerto]`
   - Serás redirigido automáticamente a la página de login

---

## ?? Usuarios de Prueba

### Administrador
- **Usuario:** `admin`
- **Contraseña:** `Admin123`
- **Permisos:** Acceso completo al sistema

### Usuario Estándar
- **Usuario:** `usuario`
- **Contraseña:** `User123`
- **Permisos:** Gestión de contactos y eventos propios

---

## ?? Tecnologías Utilizadas

### Backend
- **Framework:** ASP.NET Core MVC (.NET 10)
- **Lenguaje:** C# 12
- **ORM:** Entity Framework Core 9.0
- **Base de Datos:** SQL Server

### Frontend
- **UI Framework:** Bootstrap 5.3
- **Iconos:** Bootstrap Icons 1.10
- **JavaScript:** jQuery 3.6
- **Validación:** jQuery Validation

### Paquetes NuGet
```xml
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="9.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="9.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="9.0.0" />
<PackageReference Include="Microsoft.AspNetCore.Session" Version="2.2.0" />
```

---

## ?? Funcionalidades Detalladas

### 1. Sistema de Autenticación

#### Login
- Validación de credenciales
- Manejo de sesiones con HttpSession
- Mensajes de error personalizados
- Registro de último acceso

#### Registro
- Formulario con validaciones
- Verificación de username y email únicos
- Asignación automática de rol Usuario
- Confirmación de contraseña

### 2. Dashboard

#### Estadísticas
- Total de contactos
- Total de eventos
- Eventos pendientes
- Eventos completados
- Recordatorios pendientes

#### Vista Rápida
- Eventos del día actual
- Próximos 7 días
- Accesos directos a crear contactos/eventos
- Vista de contactos favoritos

### 3. Gestión de Contactos

#### Listado
- Tabla con todos los contactos
- Búsqueda por nombre/email
- Indicador de favoritos
- Acciones rápidas (Ver, Editar, Eliminar)

#### Crear/Editar
- Formulario completo con validaciones
- Campos opcionales y obligatorios
- Opción de marcar como favorito
- Fechas con selector visual

#### Detalles
- Vista completa de información
- Datos de auditoría (creación/modificación)
- Acciones directas (editar/eliminar)

### 4. Gestión de Eventos

#### Listado
- Vista en tarjetas con código de colores
- Filtros por categoría y estado
- Indicadores visuales de prioridad
- Contador de recordatorios

#### Crear/Editar
- Formulario con validación de fechas
- Selección de categoría y estado
- Configuración de múltiples recordatorios
- Opción de evento todo el día

#### Detalles
- Vista completa con información visual
- Listado de recordatorios configurados
- Estado de envío de recordatorios
- Código de colores por categoría

---

## ?? Diseño de Interfaz

### Paleta de Colores
- **Primario:** Gradiente púrpura (#667eea ? #764ba2)
- **Secundario:** Gris (#6c757d)
- **Éxito:** Verde (#28a745)
- **Peligro:** Rojo (#dc3545)
- **Advertencia:** Amarillo (#ffc107)

### Características UI/UX
- ? Diseño responsive (móvil, tablet, desktop)
- ? Animaciones suaves
- ? Iconos intuitivos
- ? Mensajes de confirmación
- ? Navegación clara
- ? Feedback visual

---

## ?? Seguridad

### Implementaciones
- Validación de sesión en cada petición
- Filtros de autorización personalizados
- Anti-Forgery tokens en formularios
- Protección contra CSRF
- Sanitización de inputs
- Validación del lado del servidor

### Mejoras Recomendadas para Producción
- [ ] Implementar hashing de contraseñas (BCrypt)
- [ ] Agregar recuperación de contraseña
- [ ] Implementar autenticación de dos factores
- [ ] Agregar rate limiting
- [ ] Implementar logging de seguridad
- [ ] Usar HTTPS obligatorio

---

## ?? Validaciones Implementadas

### Modelos
- Data Annotations en todas las entidades
- Validaciones de formato (Email, Teléfono)
- Rangos de fechas y longitudes
- Expresiones regulares para campos específicos

### Controladores
- Validación de ModelState
- Verificación de propiedad de recursos
- Validaciones de negocio personalizadas
- Manejo de excepciones

### Base de Datos
- Constraints de integridad referencial
- CHECK constraints
- Unique constraints
- Default values
- Triggers de auditoría

---

## ?? Pruebas Sugeridas

### Pruebas Funcionales
1. Registro e inicio de sesión
2. Creación de contactos con todos los campos
3. Creación de eventos con recordatorios
4. Edición y eliminación de registros
5. Búsqueda y filtrado
6. Navegación entre páginas

### Pruebas de Validación
1. Formularios con datos inválidos
2. Fechas inconsistentes en eventos
3. Duplicación de username/email
4. Acceso sin autenticación
5. Inyección SQL (debe estar protegido)

---

## ?? Notas de Desarrollo

### Patrón Repository (Opcional)
El proyecto usa servicios directamente. Para proyectos más grandes, considere implementar el patrón Repository.

### Manejo de Errores
Se implementa manejo básico de errores con try-catch y TempData. Para producción, implementar logging con Serilog o similar.

### Performance
- Uso de índices en BD
- Carga eager con Include() donde es necesario
- Sesiones en memoria (considerar Redis para producción)

---

## ?? Contribuciones

Este es un proyecto académico. Para mejoras o sugerencias:

1. Fork el proyecto
2. Crea una rama para tu característica (`git checkout -b feature/AmazingFeature`)
3. Commit tus cambios (`git commit -m 'Add some AmazingFeature'`)
4. Push a la rama (`git push origin feature/AmazingFeature`)
5. Abre un Pull Request

---

## ?? Licencia

Este proyecto es de uso académico y educativo.

---

## ????? Autor

**Proyecto Académico - Agenda Personal MVC**

Desarrollado como proyecto final para:
- **Materia:** Desarrollo de Aplicaciones Web
- **Tema:** Arquitectura MVC con C# y SQL Server
- **Año:** 2024

---

## ?? Soporte

Para preguntas o problemas:
- Revisa la documentación del código (comentarios XML)
- Verifica los logs de errores
- Consulta la documentación de .NET 10 y Entity Framework Core

---

## ?? Recursos de Aprendizaje

### Documentación Oficial
- [ASP.NET Core MVC](https://docs.microsoft.com/aspnet/core/mvc)
- [Entity Framework Core](https://docs.microsoft.com/ef/core)
- [SQL Server](https://docs.microsoft.com/sql)

### Conceptos Clave
- Arquitectura MVC
- Entity Framework Core (Code First vs Database First)
- Razor Pages vs MVC
- Inyección de dependencias
- Middleware en ASP.NET Core
- Gestión de sesiones

---

## ? Checklist de Implementación

- [x] Modelo de base de datos relacional
- [x] Script SQL completo con datos de prueba
- [x] Modelos de dominio con validaciones
- [x] DbContext configurado
- [x] Servicios de lógica de negocio
- [x] Controladores MVC completos
- [x] Vistas Razor responsive
- [x] Sistema de autenticación
- [x] Manejo de sesiones
- [x] Gestión de contactos (CRUD)
- [x] Gestión de eventos (CRUD)
- [x] Sistema de recordatorios
- [x] Dashboard con estadísticas
- [x] Filtros y búsquedas
- [x] Validaciones completas
- [x] Manejo de errores
- [x] Diseño responsive
- [x] Documentación

---

## ?? Roadmap Futuro

### Funcionalidades Adicionales
- [ ] Calendario interactivo (FullCalendar)
- [ ] Exportar eventos a PDF/Excel
- [ ] Envío real de notificaciones por email
- [ ] Integración con Google Calendar
- [ ] Subir fotos de contactos
- [ ] Notas y archivos adjuntos
- [ ] Búsqueda avanzada
- [ ] Reportes y gráficas
- [ ] API REST para mobile
- [ ] Sincronización en la nube

---

¡Gracias por revisar este proyecto! ??
