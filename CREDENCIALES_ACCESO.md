# ?? CREDENCIALES DE ACCESO - AGENDA PERSONAL

## ?? USUARIOS PRECONFIGURADOS

### ????? Usuario Administrador
```
Usuario:     admin
Contraseña:  Admin123
Rol:         Administrador
Email:       admin@agenda.com
Permisos:    Acceso completo al sistema
```

### ?? Usuario Estándar
```
Usuario:     usuario
Contraseña:  User123
Rol:         Usuario
Email:       usuario@agenda.com
Permisos:    Acceso estándar (gestión de contactos y eventos propios)
```

---

## ?? ACCESO AL SISTEMA

### **URL de Acceso:**
```
https://localhost:7117/
```

### **Flujo de Acceso:**

1. **Página de Inicio (`/`)**
   - Si NO estás autenticado ? Redirige a `/Auth/Login`
   - Si YA estás autenticado ? Redirige a `/Dashboard/Index`

2. **Página de Login (`/Auth/Login`)**
   - Formulario de inicio de sesión
   - Campos: Usuario y Contraseña
   - Opción "Recordarme"
   - Enlace para registrarse

3. **Dashboard (`/Dashboard/Index`)**
   - Panel de control principal
   - Estadísticas del usuario
   - Eventos de hoy
   - Próximos eventos (7 días)
   - Acciones rápidas

---

## ?? PASOS PARA INICIAR SESIÓN

### Como Administrador:

1. Abre el navegador en: `https://localhost:7117/`
2. Serás redirigido automáticamente al Login
3. Ingresa las credenciales:
   - **Usuario:** `admin`
   - **Contraseña:** `Admin123`
4. Marca "Recordarme" (opcional)
5. Haz clic en **Iniciar Sesión**
6. Serás redirigido al Dashboard

### Como Usuario Normal:

1. Abre el navegador en: `https://localhost:7117/`
2. Serás redirigido automáticamente al Login
3. Ingresa las credenciales:
   - **Usuario:** `usuario`
   - **Contraseña:** `User123`
4. Marca "Recordarme" (opcional)
5. Haz clic en **Iniciar Sesión**
6. Serás redirigido al Dashboard

---

## ?? CAMBIOS REALIZADOS

### **Problema Anterior:**
- Al acceder a `https://localhost:7117/` se mostraba la página de bienvenida por defecto
- No redirigía automáticamente al login

### **Solución Aplicada:**

1. ? **Actualizado `Program.cs`:**
   - Configurado redirección inteligente en la ruta raíz `/`
   - Si no hay sesión ? redirige a `/Auth/Login`
   - Si hay sesión activa ? redirige a `/Dashboard/Index`

2. ? **Eliminados archivos innecesarios:**
   - `Pages/Index.cshtml` (página de bienvenida por defecto)
   - `Pages/Index.cshtml.cs`
   - `Pages/Privacy.cshtml`
   - `Pages/Privacy.cshtml.cs`

3. ? **Resultado:**
   - Acceso directo al sistema de Agenda Personal
   - Redirección automática según estado de autenticación

---

## ?? FUNCIONALIDADES POR ROL

### ????? Administrador (admin / Admin123)

**Tiene acceso a:**
- ? Dashboard completo con estadísticas
- ? Gestión de contactos (CRUD completo)
- ? Gestión de eventos (CRUD completo)
- ? Recordatorios
- ? Categorías y estados
- ? Ver todos los contactos y eventos
- ? Funcionalidades avanzadas (si se implementan)

**Permisos especiales:**
- Acceso total al sistema
- Puede ver información de todos los usuarios (si se implementa)
- Panel de administración (si se implementa)

### ?? Usuario (usuario / User123)

**Tiene acceso a:**
- ? Dashboard personal con estadísticas
- ? Gestión de sus propios contactos
- ? Gestión de sus propios eventos
- ? Recordatorios
- ? Categorías y estados
- ? Contactos favoritos

**Restricciones:**
- Solo puede ver y gestionar sus propios datos
- No tiene acceso a información de otros usuarios
- No tiene panel de administración

---

## ?? DATOS DE PRUEBA EN LA BASE DE DATOS

Los usuarios están en la tabla `Usuarios`:

```sql
-- Ver usuarios existentes
SELECT 
    IdUsuario,
    NombreCompleto,
    Username,
    Email,
    r.NombreRol,
    FechaRegistro,
    Activo
FROM Usuarios u
INNER JOIN Roles r ON u.IdRol = r.IdRol;

-- Resultado esperado:
-- IdUsuario | NombreCompleto              | Username | Email               | NombreRol      | Activo
-- 1         | Administrador del Sistema   | admin    | admin@agenda.com    | Administrador  | 1
-- 2         | Usuario de Prueba           | usuario  | usuario@agenda.com  | Usuario        | 1
```

---

## ?? SEGURIDAD

### ?? ADVERTENCIA DE DESARROLLO

Las contraseñas están almacenadas en **texto plano** para propósitos de desarrollo y demostración académica.

**Para producción, se debe:**
- ? Usar **BCrypt** o **Argon2** para hashear contraseñas
- ? Agregar **salt** a cada contraseña
- ? Implementar **recuperación de contraseña**
- ? Agregar **autenticación de dos factores (2FA)**
- ? Implementar **lockout** después de intentos fallidos
- ? Usar **HTTPS** obligatorio
- ? Agregar **logging de intentos de acceso**

### ?? Mejoras de Seguridad Recomendadas

```csharp
// Ejemplo de implementación con BCrypt (para producción)
using BCrypt.Net;

// Al registrar usuario:
string hashedPassword = BCrypt.HashPassword(password);

// Al verificar login:
bool isValidPassword = BCrypt.Verify(password, hashedPasswordFromDb);
```

---

## ?? PROBAR EL SISTEMA

### Test 1: Login como Admin

```
1. Ir a: https://localhost:7117/
2. Usuario: admin
3. Contraseña: Admin123
4. ? Debe redirigir al Dashboard
5. ? Debe mostrar: "Bienvenido, Administrador del Sistema - Administrador"
```

### Test 2: Login como Usuario

```
1. Ir a: https://localhost:7117/
2. Usuario: usuario
3. Contraseña: User123
4. ? Debe redirigir al Dashboard
5. ? Debe mostrar: "Bienvenido, Usuario de Prueba - Usuario"
```

### Test 3: Logout y Re-login

```
1. Hacer clic en el nombre de usuario (esquina superior derecha)
2. Seleccionar "Cerrar Sesión"
3. ? Debe redirigir al Login
4. Volver a iniciar sesión
5. ? Debe funcionar correctamente
```

### Test 4: Acceso Directo al Dashboard

```
1. Cerrar sesión
2. Intentar acceder directamente a: https://localhost:7117/Dashboard/Index
3. ? Debe redirigir al Login (protección de sesión)
```

---

## ?? NAVEGACIÓN DEL SISTEMA

### Después de Iniciar Sesión:

**Menú Principal:**
- ?? **Inicio** ? `/Dashboard/Index`
- ?? **Eventos** ? `/Eventos/Index`
- ?? **Contactos** ? `/Contactos/Index`
- ?? **[Tu Nombre]** ? Menú desplegable
  - Mi Perfil (en desarrollo)
  - Configuración (en desarrollo)
  - Rol: [Tu Rol]
  - Cerrar Sesión

**Dashboard - Acciones Rápidas:**
- ? **Nuevo Evento** ? `/Eventos/Create`
- ? **Nuevo Contacto** ? `/Contactos/Create`
- ? **Contactos Favoritos** ? `/Contactos/Favoritos`

---

## ?? CREAR NUEVOS USUARIOS

Si deseas crear nuevos usuarios de prueba:

### Opción 1: Desde la Interfaz

1. En la página de Login, haz clic en **Registrarse**
2. Completa el formulario:
   - Nombre Completo
   - Email (único)
   - Usuario (único, mínimo 4 caracteres)
   - Contraseña (mínimo 6 caracteres)
   - Confirmar Contraseña
3. Haz clic en **Crear Cuenta**
4. Inicia sesión con las nuevas credenciales

### Opción 2: Directamente en SQL

```sql
USE AgendaPersonalDB;
GO

-- Insertar nuevo usuario
INSERT INTO Usuarios (NombreCompleto, Email, Username, PasswordHash, IdRol, Telefono)
VALUES ('Juan Pérez', 'juan@ejemplo.com', 'juan', 'Juan123', 2, '555-1234');

-- IdRol = 1 para Administrador
-- IdRol = 2 para Usuario estándar
```

---

## ?? VERIFICAR SESIÓN ACTIVA

Para verificar si hay una sesión activa en la base de datos:

```sql
USE AgendaPersonalDB;
GO

-- Ver último acceso de usuarios
SELECT 
    Username,
    NombreCompleto,
    UltimoAcceso,
    CASE 
        WHEN UltimoAcceso > DATEADD(MINUTE, -30, GETDATE()) THEN 'Activa'
        ELSE 'Inactiva'
    END AS EstadoSesion
FROM Usuarios
WHERE Activo = 1
ORDER BY UltimoAcceso DESC;
```

---

## ?? SOPORTE

Si tienes problemas para iniciar sesión:

1. **Verifica la base de datos:**
```sql
USE AgendaPersonalDB;
SELECT * FROM Usuarios WHERE Username = 'admin';
```

2. **Verifica la conexión:**
   - Revisa `appsettings.json`
   - Verifica que SQL Server esté corriendo

3. **Limpia las cookies:**
   - Ctrl + Shift + Delete
   - Elimina cookies de localhost

4. **Reinicia la aplicación:**
   - Detén Visual Studio (Shift + F5)
   - Vuelve a ejecutar (F5)

---

## ?? RESUMEN

### Credenciales de Acceso:

| Rol | Usuario | Contraseña | Email |
|-----|---------|------------|-------|
| ????? Admin | `admin` | `Admin123` | admin@agenda.com |
| ?? Usuario | `usuario` | `User123` | usuario@agenda.com |

### URLs Importantes:

| Página | URL |
|--------|-----|
| ?? Inicio | https://localhost:7117/ |
| ?? Login | https://localhost:7117/Auth/Login |
| ?? Registro | https://localhost:7117/Auth/Register |
| ?? Dashboard | https://localhost:7117/Dashboard/Index |
| ?? Eventos | https://localhost:7117/Eventos/Index |
| ?? Contactos | https://localhost:7117/Contactos/Index |

---

**¡Disfruta tu Agenda Personal!** ??

---

**Última actualización:** 02/01/2026  
**Versión:** 2.0  
**Estado:** ? LISTO PARA USAR
