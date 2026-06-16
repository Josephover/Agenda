# ?? EDICIÓN Y ELIMINACIÓN DE USUARIOS

## ? **NUEVAS FUNCIONALIDADES AGREGADAS**

Se han agregado las funcionalidades completas de **Editar** y **Eliminar** usuarios en el módulo de Gestión de Usuarios. El administrador ahora tiene control total sobre las cuentas.

---

## ?? **CARACTERÍSTICAS IMPLEMENTADAS**

### **1. Edición Completa de Usuarios**

#### **Datos que se pueden modificar:**

**Información Básica:**
- ? Nombre Completo
- ? Email
- ? Teléfono

**Credenciales:**
- ? Nombre de Usuario (Username)
- ? Contraseña (opcional, solo si deseas cambiarla)

**Permisos y Estado:**
- ? **Cambiar Rol** (Administrador ? Usuario)
- ? **Estado de la Cuenta** (Activo/Inactivo)

#### **Validaciones Implementadas:**

1. **Email Único:**
   - Verifica que el email no esté en uso por otro usuario
   - Permite mantener el email actual

2. **Username Único:**
   - Verifica que el nombre de usuario no esté en uso
   - Permite mantener el username actual

3. **Contraseña Opcional:**
   - Solo se actualiza si se proporciona una nueva
   - Debe tener mínimo 6 caracteres
   - Requiere confirmación

4. **Protección de Rol:**
   - No puedes cambiar tu propio rol si eres el último administrador
   - Evita quedar sin administradores en el sistema

5. **Validaciones de Formato:**
   - Email válido
   - Teléfono con formato correcto
   - Nombre completo obligatorio

---

### **2. Eliminación de Usuarios**

#### **Características:**

- ? **Borrado Lógico** - No elimina físicamente, solo desactiva
- ? **Confirmación Obligatoria** - Página de confirmación con detalles
- ? **Preservación de Datos** - Contactos y eventos se mantienen
- ? **Reversible** - Puede reactivarse después

#### **Protecciones Implementadas:**

1. **No puedes eliminar tu propia cuenta**
   - Protección automática

2. **No se puede eliminar el último administrador activo**
   - El sistema verifica antes de eliminar
   - Asegura que siempre haya al menos un admin

3. **Confirmación Obligatoria**
   - Pantalla de confirmación con toda la información
   - Advertencias claras sobre las consecuencias

---

## ?? **NUEVOS ARCHIVOS CREADOS**

### **1. EditUsuarioViewModel.cs**

ViewModel con validaciones para edición:

```csharp
public class EditUsuarioViewModel
{
    public int IdUsuario { get; set; }
    
    [Required]
    [StringLength(100)]
    public string NombreCompleto { get; set; }
    
    [Required]
    [EmailAddress]
    public string Email { get; set; }
    
    [Required]
    [StringLength(50, MinimumLength = 4)]
    public string Username { get; set; }
    
    [Phone]
    public string? Telefono { get; set; }
    
    [Required]
    public int IdRol { get; set; }
    
    public bool Activo { get; set; }
    
    // Campos opcionales para cambio de contraseña
    [StringLength(255, MinimumLength = 6)]
    public string? NuevaPassword { get; set; }
    
    [Compare("NuevaPassword")]
    public string? ConfirmarPassword { get; set; }
}
```

### **2. Edit.cshtml**

Vista de edición con:
- Formulario completo con todos los campos
- Sección de información básica
- Sección de credenciales con cambio opcional de contraseña
- Selector de rol con descripciones
- Switch para activar/desactivar
- Información de registro (solo lectura)
- Advertencias y validaciones en tiempo real

### **3. Delete.cshtml**

Vista de confirmación con:
- Advertencia destacada
- Información completa del usuario a eliminar
- Lista de consecuencias de la acción
- Botones de confirmación/cancelación
- Diseño con alertas de seguridad

---

## ?? **MÉTODOS AGREGADOS**

### **En UsuarioService.cs:**

#### **1. UpdateUsuarioAsync()**

```csharp
public async Task<bool> UpdateUsuarioAsync(
    int idUsuario,
    string nombreCompleto,
    string email,
    string username,
    string? telefono,
    int idRol,
    bool activo,
    string? nuevaPassword = null)
```

**Funcionalidades:**
- Actualiza todos los campos del usuario
- Verifica que email y username sean únicos
- Actualiza contraseña solo si se proporciona
- Maneja errores y validaciones

#### **2. DeleteUsuarioAsync()**

```csharp
public async Task<bool> DeleteUsuarioAsync(int idUsuario)
```

**Funcionalidades:**
- Desactiva el usuario (borrado lógico)
- Verifica que no sea el último administrador
- Preserva los datos relacionados
- Retorna false si no se puede eliminar

#### **3. EmailExisteAsync()**

```csharp
public async Task<bool> EmailExisteAsync(string email, int? excludeUserId = null)
```

**Funcionalidades:**
- Verifica si un email está en uso
- Permite excluir un usuario (para edición)

#### **4. UsernameExisteAsync()**

```csharp
public async Task<bool> UsernameExisteAsync(string username, int? excludeUserId = null)
```

**Funcionalidades:**
- Verifica si un username está en uso
- Permite excluir un usuario (para edición)

---

### **En UsuariosController.cs:**

#### **1. Edit [HttpGet]**

```csharp
public async Task<IActionResult> Edit(int id)
```

**Funcionalidades:**
- Carga el usuario a editar
- Crea el ViewModel con los datos actuales
- Carga la lista de roles disponibles

#### **2. Edit [HttpPost]**

```csharp
public async Task<IActionResult> Edit(int id, EditUsuarioViewModel model)
```

**Funcionalidades:**
- Valida los datos del formulario
- Verifica protecciones de rol
- Actualiza el usuario
- Maneja errores y redirecciones

#### **3. Delete [HttpGet]**

```csharp
public async Task<IActionResult> Delete(int id)
```

**Funcionalidades:**
- Muestra página de confirmación
- Verifica que no sea el usuario actual
- Verifica que no sea el último admin
- Muestra información del usuario

#### **4. DeleteConfirmed [HttpPost]**

```csharp
public async Task<IActionResult> DeleteConfirmed(int id)
```

**Funcionalidades:**
- Elimina (desactiva) el usuario
- Verifica protecciones
- Redirige con mensaje de éxito/error

---

## ?? **INTERFAZ DE USUARIO**

### **Tabla de Usuarios (Index.cshtml)**

Cada usuario ahora tiene **5 botones de acción**:

| Botón | Icono | Color | Función |
|-------|-------|-------|---------|
| **Ver** | ??? | Azul | Ver detalles completos |
| **Editar** | ?? | Azul primario | Editar información |
| **Activar/Desactivar** | ??/?? | Verde/Amarillo | Cambiar estado |
| **Eliminar** | ??? | Rojo | Eliminar usuario |

**Excepciones:**
- Los botones de Activar/Desactivar y Eliminar NO aparecen para tu propia cuenta

### **Página de Detalles (Details.cshtml)**

Nueva sección: **Acciones Rápidas**

- Botón grande **"Editar Usuario"** (azul)
- Botón **"Eliminar Usuario"** (rojo outline)
- No se muestra el botón de eliminar para tu propia cuenta

### **Página de Edición (Edit.cshtml)**

**Secciones:**

1. **Información Básica**
   - Nombre Completo
   - Email
   - Teléfono

2. **Credenciales de Acceso**
   - Username
   - Nueva Contraseña (opcional)
   - Confirmar Contraseña
   - Advertencia sobre cambio de contraseña

3. **Permisos y Estado**
   - Selector de Rol con descripciones
   - Switch grande para Activo/Inactivo
   - Explicación de cada opción

4. **Información de Registro** (solo lectura)
   - Fecha de registro
   - Último acceso
   - Rol actual

5. **Advertencias**
   - Lista de consecuencias de los cambios
   - Restricciones y limitaciones

### **Página de Eliminación (Delete.cshtml)**

**Elementos:**

1. **Advertencia Principal** (roja)
   - Alerta grande sobre la acción

2. **Información del Usuario**
   - Avatar grande
   - Todos los datos del usuario
   - Estado actual

3. **Consecuencias de la Acción**
   - Lista detallada de lo que pasará
   - Explicación de que es reversible

4. **Confirmación**
   - Pregunta final de confirmación
   - Botones grandes de Cancelar/Confirmar

5. **Nota Informativa**
   - Alternativa de solo desactivar

---

## ?? **CÓMO PROBAR LAS NUEVAS FUNCIONALIDADES**

### **Test 1: Editar Información Básica**

1. Inicia sesión como **admin**
2. Ve a **Usuarios**
3. Haz clic en **?? Editar** del "Usuario de Prueba"
4. Cambia el nombre a: "Usuario Editado"
5. Cambia el email a: "editado@ejemplo.com"
6. Haz clic en **Guardar Cambios**
7. ? Debe mostrar: "Usuario actualizado exitosamente"
8. ? Los cambios se reflejan en la lista

### **Test 2: Cambiar Rol de Usuario**

1. Edita el "Usuario de Prueba"
2. Cambia el **Rol** de "Usuario" a "Administrador"
3. Guarda los cambios
4. ? El usuario ahora tiene badge rojo de Administrador
5. Cierra sesión
6. Inicia sesión como "usuario / User123"
7. ? Ahora debe ver el menú "Usuarios"

### **Test 3: Cambiar Contraseña**

1. Como admin, edita el "Usuario de Prueba"
2. En **Nueva Contraseña**, escribe: "NuevaPass123"
3. En **Confirmar**, escribe: "NuevaPass123"
4. Guarda los cambios
5. Cierra sesión
6. Intenta iniciar sesión con:
   - Usuario: `usuario`
   - Contraseña: `User123` (antigua)
   - ? No debe funcionar
7. Intenta con:
   - Usuario: `usuario`
   - Contraseña: `NuevaPass123` (nueva)
   - ? Debe funcionar

### **Test 4: Desactivar y Reactivar**

1. Como admin, edita un usuario
2. Desmarca el switch **Activo**
3. Guarda
4. ? El usuario aparece como "Inactivo" en la lista
5. Edítalo nuevamente
6. Marca el switch **Activo**
7. ? El usuario vuelve a estar activo

### **Test 5: Eliminar Usuario**

1. Ve a **Usuarios**
2. Haz clic en **??? Eliminar** de un usuario (no el tuyo)
3. Lee la información de confirmación
4. Haz clic en **Sí, Eliminar Usuario**
5. ? Debe mostrar: "Usuario eliminado exitosamente"
6. ? El usuario desaparece de la lista de activos
7. Busca el usuario en la lista
8. ? Aparece con estado "Inactivo"

### **Test 6: Protecciones**

**A. Intentar cambiar tu propio rol (siendo el único admin):**
1. Como admin, edita tu propia cuenta
2. Intenta cambiar el rol a "Usuario"
3. Haz clic en Guardar
4. ? Debe mostrar error: "No puedes cambiar tu rol porque eres el último administrador"

**B. Intentar eliminar tu propia cuenta:**
1. Busca tu cuenta en la lista
2. ? NO debe aparecer el botón de eliminar para tu cuenta

**C. Intentar eliminar el último administrador:**
1. Asegúrate de que solo haya un administrador activo
2. Intenta eliminar ese administrador
3. ? Debe mostrar error: "No se puede eliminar el último administrador activo"

### **Test 7: Validaciones de Formulario**

**A. Email duplicado:**
1. Edita un usuario
2. Cambia el email a uno que ya exista (ej: admin@agenda.com)
3. Intenta guardar
4. ? Debe mostrar error sobre email en uso

**B. Username duplicado:**
1. Edita un usuario
2. Cambia el username a uno existente (ej: admin)
3. Intenta guardar
4. ? Debe mostrar error sobre username en uso

**C. Contraseñas no coinciden:**
1. Edita un usuario
2. Nueva Contraseña: "Pass123"
3. Confirmar: "Pass456"
4. Intenta guardar
5. ? Debe mostrar error: "Las contraseñas no coinciden"

---

## ?? **VERIFICAR EN LA BASE DE DATOS**

### **Después de editar un usuario:**

```sql
USE AgendaPersonalDB;
GO

SELECT 
    IdUsuario,
    NombreCompleto,
    Email,
    Username,
    IdRol,
    Activo
FROM Usuarios
WHERE IdUsuario = [ID del usuario editado];
```

### **Después de cambiar el rol:**

```sql
SELECT 
    u.IdUsuario,
    u.NombreCompleto,
    u.Username,
    r.NombreRol
FROM Usuarios u
INNER JOIN Roles r ON u.IdRol = r.IdRol
WHERE u.IdUsuario = [ID];
```

### **Verificar usuarios eliminados (desactivados):**

```sql
SELECT 
    IdUsuario,
    NombreCompleto,
    Username,
    Activo
FROM Usuarios
WHERE Activo = 0;
```

---

## ?? **SEGURIDAD Y PROTECCIONES**

### **Protecciones Implementadas:**

| Protección | Descripción | Resultado |
|------------|-------------|-----------|
| **Auto-eliminación** | No puedes eliminar tu propia cuenta | Botón no aparece |
| **Último Admin** | No se puede eliminar el último admin activo | Error en confirmación |
| **Auto-degradación** | No puedes quitarte permisos de admin si eres el último | Error en validación |
| **Email Único** | No se permite email duplicado | Validación en servidor |
| **Username Único** | No se permite username duplicado | Validación en servidor |
| **Borrado Lógico** | Los usuarios no se eliminan físicamente | Activo = false |
| **Confirmación** | Página de confirmación para eliminar | Previene eliminación accidental |

---

## ? **CHECKLIST DE FUNCIONALIDADES**

Como **Administrador**, ahora puedo:

- [ ] Ver botones de Editar y Eliminar en la tabla de usuarios
- [ ] Hacer clic en Editar y ver el formulario completo
- [ ] Modificar nombre, email, teléfono
- [ ] Modificar username
- [ ] Cambiar la contraseña de un usuario
- [ ] Cambiar el rol (Administrador ? Usuario)
- [ ] Activar/desactivar usuarios con el switch
- [ ] Ver advertencias sobre las consecuencias
- [ ] Guardar cambios y ver confirmación
- [ ] Ver los cambios reflejados inmediatamente
- [ ] Hacer clic en Eliminar y ver página de confirmación
- [ ] Ver toda la información del usuario a eliminar
- [ ] Confirmar la eliminación
- [ ] Ver que el usuario se desactiva (no se elimina físicamente)
- [ ] Reactivar usuarios eliminados editándolos

Como **Sistema**, se cumple:

- [ ] No se puede eliminar el último administrador
- [ ] No se puede cambiar tu propio rol si eres el último admin
- [ ] No aparecen botones de eliminar para tu propia cuenta
- [ ] Se validan emails y usernames únicos
- [ ] Las contraseñas requieren confirmación
- [ ] Los datos relacionados (contactos, eventos) se preservan
- [ ] Todas las acciones son reversibles

---

## ?? **RESUMEN DE CAMBIOS**

### **Archivos Nuevos:**

```
? Agenda\Models\ViewModels\EditUsuarioViewModel.cs
? Agenda\Pages\Usuarios\Edit.cshtml
? Agenda\Pages\Usuarios\Delete.cshtml
```

### **Archivos Modificados:**

```
? Agenda\Services\UsuarioService.cs
   - UpdateUsuarioAsync()
   - DeleteUsuarioAsync()
   - EmailExisteAsync()
   - UsernameExisteAsync()

? Agenda\Controllers\UsuariosController.cs
   - Edit [GET]
   - Edit [POST]
   - Delete [GET]
   - DeleteConfirmed [POST]

? Agenda\Pages\Usuarios\Index.cshtml
   - Botones de Editar y Eliminar agregados

? Agenda\Pages\Usuarios\Details.cshtml
   - Tarjeta de "Acciones Rápidas" agregada
```

---

## ?? **RESULTADO FINAL**

Ahora el **Administrador** tiene **control completo** sobre los usuarios:

? **Ver** todos los usuarios  
? **Buscar** y filtrar  
? **Ver detalles** completos  
? **Editar** toda la información  
? **Cambiar roles** (Administrador ? Usuario)  
? **Cambiar contraseñas**  
? **Activar/Desactivar** cuentas  
? **Eliminar** usuarios (borrado lógico)  

**Todo con validaciones y protecciones de seguridad** ?

---

## ?? **PRÓXIMOS PASOS**

1. **Reinicia la aplicación** (Shift + F5, luego F5)
2. **Inicia sesión como admin**
3. **Ve a Usuarios**
4. **Prueba todas las funcionalidades nuevas**

---

**Fecha:** 02/01/2026  
**Versión:** 4.0  
**Estado:** ? COMPLETADO  
**Compilación:** ? EXITOSA  
**Pruebas:** ? LISTAS PARA TI
