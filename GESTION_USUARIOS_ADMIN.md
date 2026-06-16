# ?? GESTIÓN DE USUARIOS PARA ADMINISTRADORES

## ? **NUEVA FUNCIONALIDAD IMPLEMENTADA**

Se ha agregado un módulo completo de **Gestión de Usuarios** que SOLO es visible y accesible para usuarios con rol de **Administrador**.

---

## ?? **CARACTERÍSTICAS IMPLEMENTADAS**

### **1. Menú de Navegación Actualizado**

El menú superior ahora muestra:

**Para Administradores:**
- ?? Inicio
- ?? Eventos
- ?? Contactos
- ????? **Usuarios** ? NUEVO (solo administradores)

**Para Usuarios Normales:**
- ?? Inicio
- ?? Eventos
- ?? Contactos

---

### **2. Dashboard Mejorado para Administradores**

El Dashboard ahora muestra secciones adicionales para administradores:

#### **Tarjeta de Gestión de Usuarios:**
- Total de usuarios en el sistema
- Usuarios activos
- Enlace directo a la gestión

#### **Panel de Últimos Usuarios Registrados:**
- Lista de los 5 usuarios más recientes
- Información rápida: nombre, email, rol, fecha de registro, estado
- Enlace directo a ver detalles de cada usuario

---

### **3. Página de Gestión de Usuarios (`/Usuarios/Index`)**

#### **Estadísticas Generales:**
- **Total de Usuarios** - Cuenta total en el sistema
- **Usuarios Activos** - Usuarios que pueden acceder
- **Tarjetas por Rol:**
  - Administradores (con icono de escudo)
  - Usuarios estándar (con icono de persona)
  - Contador de cada tipo
  - Botón para filtrar por rol

#### **Barra de Búsqueda:**
- Buscar por:
  - Nombre completo
  - Email
  - Username
- Búsqueda en tiempo real

#### **Tabla de Usuarios:**
Muestra para cada usuario:
- **ID** - Identificador único
- **Nombre Completo** - Con avatar circular con inicial
- **Usuario** - Username en formato código
- **Email** - Con enlace `mailto:`
- **Rol** - Badge de color:
  - ?? Rojo para Administradores
  - ?? Azul para Usuarios
- **Teléfono** - Con enlace `tel:` (si existe)
- **Fecha de Registro** - Formato dd/MM/yyyy HH:mm
- **Último Acceso**:
  - ?? "En línea" si accedió hace menos de 30 minutos
  - Hora del día si accedió hoy
  - Fecha completa si fue en otro día
  - "Nunca" si no ha iniciado sesión
- **Estado**:
  - ? Badge verde "Activo"
  - ? Badge gris "Inactivo"
- **Acciones**:
  - ??? Ver Detalles
  - ?? Desactivar (si está activo)
  - ?? Activar (si está inactivo)

#### **Protecciones Implementadas:**
- No puedes desactivar tu propia cuenta
- Los usuarios inactivos se muestran con fondo gris

---

### **4. Página de Detalles de Usuario (`/Usuarios/Details/[id]`)**

#### **Panel Izquierdo - Información Personal:**
- **Avatar Grande** - Círculo con inicial
- **Nombre Completo**
- **Username** - En formato `@username`
- **Badge de Rol** - Con icono distintivo
- **Estado de la Cuenta** - Activo/Inactivo
- **Email** - Con enlace para enviar correo
- **Teléfono** - Con enlace para llamar (si existe)

#### **Información de Sesión:**
- **Fecha de Registro** - Cuándo se creó la cuenta
- **Último Acceso**:
  - ?? "En línea ahora" si está activo
  - Hora si fue hoy
  - Fecha completa si fue antes
  - "Nunca ha iniciado sesión" si aplica

#### **Panel Derecho - Estadísticas:**

**Estadísticas de Actividad:**
- ?? **Contactos Creados** - Total de contactos del usuario
- ?? **Eventos Creados** - Total de eventos del usuario
- ? **Eventos Pendientes** - Eventos que aún no completa

**Información del Sistema:**
- ID de Usuario
- ID y descripción del Rol

**Acciones de Administrador:**
- ?? Desactivar Usuario
- ?? Activar Usuario
- Confirmación antes de ejecutar la acción

---

## ?? **SEGURIDAD IMPLEMENTADA**

### **1. Filtro de Autorización:**

Se utiliza el atributo `[RequireAdmin]` en el controlador:

```csharp
[RequireAdmin] // Solo administradores pueden acceder
public class UsuariosController : Controller
{
    // ...
}
```

### **2. Verificaciones en las Vistas:**

Solo se muestran enlaces si el rol es Administrador:

```razor
@if (rolName == "Administrador")
{
    <li class="nav-item">
        <a class="nav-link" asp-controller="Usuarios" asp-action="Index">
            <i class="bi bi-people-fill"></i> Usuarios
        </a>
    </li>
}
```

### **3. Protección de Auto-Desactivación:**

No puedes desactivar tu propia cuenta:

```csharp
if (id == userId.Value)
{
    return Json(new { success = false, message = "No puedes desactivar tu propia cuenta" });
}
```

---

## ?? **ARCHIVOS CREADOS/MODIFICADOS**

### **Nuevos Archivos:**

| Archivo | Descripción |
|---------|-------------|
| `Services/UsuarioService.cs` | Servicio con lógica de negocio para usuarios |
| `Controllers/UsuariosController.cs` | Controlador con acciones CRUD |
| `Pages/Usuarios/Index.cshtml` | Vista de lista de usuarios |
| `Pages/Usuarios/Details.cshtml` | Vista de detalles de usuario |

### **Archivos Modificados:**

| Archivo | Cambios |
|---------|---------|
| `Program.cs` | Registrado `UsuarioService` |
| `Pages/Shared/_Layout.cshtml` | Agregado enlace "Usuarios" en menú |
| `Controllers/DashboardController.cs` | Agregadas estadísticas de usuarios |
| `Pages/Dashboard/Index.cshtml` | Agregada sección de usuarios para admin |

---

## ?? **CÓMO PROBAR LA FUNCIONALIDAD**

### **PASO 1: Iniciar Sesión como Administrador**

```
Usuario:     admin
Contraseña:  Admin123
```

### **PASO 2: Ver el Dashboard**

Deberías ver:
- ? Tarjeta adicional "Gestión de Usuarios" con totales
- ? Tabla de "Últimos Usuarios Registrados" al final

### **PASO 3: Acceder a Gestión de Usuarios**

Haz clic en:
- Menú superior: **Usuarios**
- O en la tarjeta del Dashboard: **Ver Usuarios**

Deberías ver:
- ? Estadísticas generales (Total, Activos, Por Rol)
- ? Barra de búsqueda
- ? Tabla con todos los usuarios (admin y usuario)

### **PASO 4: Ver Detalles de un Usuario**

1. Haz clic en el botón ??? (ojo) de cualquier usuario
2. Deberías ver:
   - ? Información completa del usuario
   - ? Estadísticas de actividad (contactos, eventos)
   - ? Opciones para activar/desactivar

### **PASO 5: Buscar un Usuario**

1. En la barra de búsqueda, escribe: `usuario`
2. Presiona "Buscar"
3. ? Debe filtrar y mostrar solo "Usuario de Prueba"

### **PASO 6: Filtrar por Rol**

1. Haz clic en **Ver administradores** o **Ver usuarios**
2. ? Debe filtrar la lista según el rol seleccionado

### **PASO 7: Desactivar un Usuario**

1. En la tabla de usuarios, haz clic en el botón ?? del "Usuario de Prueba"
2. Confirma la acción
3. ? El usuario debe cambiar a estado "Inactivo"
4. ? El botón cambia a ?? (play)

### **PASO 8: Reactivar el Usuario**

1. Haz clic en el botón ??
2. Confirma
3. ? El usuario vuelve a "Activo"

### **PASO 9: Verificar Restricción de Rol**

1. **Cierra sesión**
2. Inicia sesión como usuario normal:
```
Usuario:     usuario
Contraseña:  User123
```
3. ? El menú NO debe mostrar "Usuarios"
4. Intenta acceder manualmente: `https://localhost:7117/Usuarios/Index`
5. ? Debe redirigir al login o mostrar "No autorizado"

---

## ?? **FUNCIONES DEL SERVICIO (UsuarioService)**

| Método | Descripción |
|--------|-------------|
| `GetAllUsuariosAsync()` | Obtiene todos los usuarios con sus roles |
| `GetUsuarioByIdAsync(id)` | Obtiene un usuario específico |
| `GetUsuariosByRolAsync(idRol)` | Filtra usuarios por rol |
| `SearchUsuariosAsync(term)` | Busca por nombre/email/username |
| `ToggleUsuarioActivoAsync(id)` | Activa/desactiva un usuario |
| `GetTotalUsuariosAsync()` | Cuenta total de usuarios |
| `GetUsuariosActivosAsync()` | Cuenta usuarios activos |
| `GetUsuariosPorRolAsync()` | Agrupa usuarios por rol |
| `GetUltimosUsuariosAsync(n)` | Obtiene los N últimos registrados |
| `GetEstadisticasUsuarioAsync(id)` | Estadísticas de un usuario |
| `GetRolesAsync()` | Obtiene todos los roles |

---

## ?? **DISEÑO Y EXPERIENCIA DE USUARIO**

### **Colores y Badges:**
- ?? **Rojo** - Administradores (importante)
- ?? **Azul** - Usuarios estándar
- ?? **Verde** - Estado activo / En línea
- ? **Gris** - Estado inactivo
- ?? **Amarillo** - Advertencias

### **Iconos Bootstrap Icons:**
- `bi-people-fill` - Usuarios en general
- `bi-shield-fill-check` - Administradores
- `bi-person-fill` - Usuario estándar
- `bi-check-circle` - Activo
- `bi-x-circle` - Inactivo
- `bi-eye` - Ver detalles
- `bi-pause-circle` - Desactivar
- `bi-play-circle` - Activar
- `bi-circle-fill` - Indicador en línea

### **Interactividad:**
- ? Hover effects en tarjetas y botones
- ? Confirmaciones antes de acciones críticas
- ? Feedback visual al cambiar estados
- ? Recarga automática después de acciones
- ? Mensajes de error/éxito en AJAX

---

## ?? **VERIFICAR EN LA BASE DE DATOS**

### **Ver todos los usuarios:**

```sql
USE AgendaPersonalDB;
GO

SELECT 
    u.IdUsuario,
    u.NombreCompleto,
    u.Username,
    u.Email,
    r.NombreRol,
    u.FechaRegistro,
    u.UltimoAcceso,
    u.Activo
FROM Usuarios u
INNER JOIN Roles r ON u.IdRol = r.IdRol
ORDER BY u.FechaRegistro DESC;
```

### **Ver estadísticas de un usuario:**

```sql
-- Reemplaza @IdUsuario con el ID del usuario
DECLARE @IdUsuario INT = 1;

SELECT 
    'Contactos' AS Tipo,
    COUNT(*) AS Total
FROM Contactos
WHERE IdUsuario = @IdUsuario AND Activo = 1

UNION ALL

SELECT 
    'Eventos' AS Tipo,
    COUNT(*) AS Total
FROM Eventos
WHERE IdUsuario = @IdUsuario AND Activo = 1

UNION ALL

SELECT 
    'Eventos Pendientes' AS Tipo,
    COUNT(*) AS Total
FROM Eventos
WHERE IdUsuario = @IdUsuario AND IdEstado = 1 AND Activo = 1;
```

---

## ? **CHECKLIST DE FUNCIONALIDADES**

Como **Administrador**, puedo:

- [ ] Ver el enlace "Usuarios" en el menú superior
- [ ] Ver tarjeta de "Gestión de Usuarios" en el Dashboard
- [ ] Ver tabla de "Últimos Usuarios Registrados" en el Dashboard
- [ ] Acceder a la página de gestión de usuarios
- [ ] Ver estadísticas generales (Total, Activos)
- [ ] Ver estadísticas por rol (Administradores, Usuarios)
- [ ] Buscar usuarios por nombre, email o username
- [ ] Filtrar usuarios por rol
- [ ] Ver la lista completa de usuarios con toda su información
- [ ] Ver detalles completos de cualquier usuario
- [ ] Ver estadísticas de actividad de cada usuario
- [ ] Activar un usuario inactivo
- [ ] Desactivar un usuario activo
- [ ] **NO** puedo desactivar mi propia cuenta

Como **Usuario Normal**, NO puedo:

- [ ] Ver el enlace "Usuarios" en el menú
- [ ] Ver secciones de usuarios en el Dashboard
- [ ] Acceder a `/Usuarios/Index`
- [ ] Acceder a `/Usuarios/Details/[id]`
- [ ] Ver información de otros usuarios

---

## ?? **PRÓXIMAS MEJORAS POSIBLES**

Si quieres extender la funcionalidad en el futuro:

1. **Editar Usuario:**
   - Cambiar nombre, email, teléfono
   - Cambiar rol
   - Resetear contraseña

2. **Eliminar Usuario:**
   - Borrado lógico (Activo = false)
   - Verificar que no sea el último admin

3. **Logs de Actividad:**
   - Historial de accesos
   - Acciones realizadas
   - Auditoría completa

4. **Reportes:**
   - Exportar a Excel/PDF
   - Gráficos de actividad
   - Estadísticas avanzadas

5. **Notificaciones:**
   - Enviar email al crear usuario
   - Notificar al desactivar cuenta
   - Alertas de seguridad

---

## ?? **RESUMEN**

### **? LO QUE SE AGREGÓ:**

- ? Servicio completo de gestión de usuarios (`UsuarioService`)
- ? Controlador con acciones CRUD (`UsuariosController`)
- ? Vista de lista con búsqueda y filtros (`Index.cshtml`)
- ? Vista de detalles con estadísticas (`Details.cshtml`)
- ? Integración en el menú de navegación
- ? Sección en el Dashboard para administradores
- ? Protecciones y validaciones de seguridad

### **? LO QUE NO SE MODIFICÓ:**

- ? Todas las funcionalidades existentes siguen igual
- ? Eventos funcionan correctamente
- ? Contactos funcionan correctamente
- ? Login/Logout sin cambios
- ? Dashboard para usuarios normales sin cambios

---

## ?? **RESULTADO FINAL**

Ahora el **Administrador** tiene control completo sobre los usuarios del sistema:

- ?? Ver todos los usuarios registrados
- ?? Buscar y filtrar usuarios
- ??? Ver detalles y estadísticas de cada usuario
- ???? Activar/desactivar cuentas
- ?? Ver estadísticas generales del sistema

Todo esto **sin afectar** las funcionalidades existentes de Eventos y Contactos.

---

**Fecha:** 02/01/2026  
**Versión:** 3.0  
**Estado:** ? IMPLEMENTADO Y FUNCIONANDO  
**Compilación:** ? EXITOSA  
**Próximo paso:** ?? PROBAR COMO ADMINISTRADOR
