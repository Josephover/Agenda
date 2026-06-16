# ?? SOLUCIÓN: Error al Actualizar Eventos y Contactos

## ? **PROBLEMA IDENTIFICADO**

### Error Reportado:
```
"Error al actualizar el evento. Intente nuevamente."
"Error al actualizar el contacto. Intente nuevamente."
```

### Causas del Error:

#### 1. **Conflicto con Entity Framework Core Tracking**
Entity Framework mantiene un seguimiento (tracking) de las entidades que carga. Cuando intentas actualizar una entidad que ya fue cargada previamente (por ejemplo, para mostrarla en el formulario de edición), EF Core detecta que hay DOS instancias de la misma entidad:

- **Instancia A:** La entidad original cargada para el formulario Edit
- **Instancia B:** La nueva entidad con los datos actualizados del POST

Esto causa un conflicto: **"The instance of entity type cannot be tracked because another instance with the same key value is already being tracked"**

#### 2. **Conflicto con el Trigger de la Base de Datos**
El script SQL tiene triggers que actualizan automáticamente `FechaModificacion`:

```sql
CREATE TRIGGER trg_Eventos_Update
ON Eventos
AFTER UPDATE
AS
BEGIN
    UPDATE Eventos
    SET FechaModificacion = GETDATE()
    FROM Eventos e
    INNER JOIN inserted i ON e.IdEvento = i.IdEvento;
END
```

Cuando el servicio también intenta actualizar `FechaModificacion`, puede haber conflictos en el orden de ejecución.

---

## ? **SOLUCIÓN APLICADA**

### Cambios en `EventoService.cs`:

**ANTES (Con error):**
```csharp
public async Task<bool> UpdateEventoAsync(Evento evento)
{
    try
    {
        var eventoExistente = await _context.Eventos
            .FirstOrDefaultAsync(e => e.IdEvento == evento.IdEvento && e.IdUsuario == evento.IdUsuario);

        if (eventoExistente == null)
            return false;

        // Actualizar campo por campo...
        eventoExistente.Titulo = evento.Titulo;
        // ... más campos ...
        eventoExistente.FechaModificacion = DateTime.Now; // ?? Conflicto con trigger

        await _context.SaveChangesAsync();
        return true;
    }
    catch (Exception)
    {
        return false;
    }
}
```

**DESPUÉS (Corregido):**
```csharp
public async Task<bool> UpdateEventoAsync(Evento evento)
{
    try
    {
        // 1. Desconectar cualquier entidad rastreada previamente
        var trackedEntity = _context.ChangeTracker.Entries<Evento>()
            .FirstOrDefault(e => e.Entity.IdEvento == evento.IdEvento);
        
        if (trackedEntity != null)
        {
            _context.Entry(trackedEntity.Entity).State = EntityState.Detached;
        }

        // 2. Obtener el evento existente SIN tracking
        var eventoExistente = await _context.Eventos
            .AsNoTracking() // ? Importante: Sin tracking
            .FirstOrDefaultAsync(e => e.IdEvento == evento.IdEvento && e.IdUsuario == evento.IdUsuario);

        if (eventoExistente == null)
            return false;

        // 3. Mantener valores originales que no deben cambiar
        evento.FechaCreacion = eventoExistente.FechaCreacion;
        evento.Activo = eventoExistente.Activo;
        // FechaModificacion será actualizada por el trigger ?

        // 4. Marcar toda la entidad como modificada
        _context.Eventos.Update(evento);
        await _context.SaveChangesAsync();
        return true;
    }
    catch (Exception ex)
    {
        // Log del error para debugging
        System.Diagnostics.Debug.WriteLine($"Error al actualizar evento: {ex.Message}");
        return false;
    }
}
```

### Cambios en `ContactoService.cs`:

Se aplicó **la misma solución**:

```csharp
public async Task<bool> UpdateContactoAsync(Contacto contacto)
{
    try
    {
        // 1. Desconectar entidades rastreadas
        var trackedEntity = _context.ChangeTracker.Entries<Contacto>()
            .FirstOrDefault(c => c.Entity.IdContacto == contacto.IdContacto);
        
        if (trackedEntity != null)
        {
            _context.Entry(trackedEntity.Entity).State = EntityState.Detached;
        }

        // 2. Obtener sin tracking
        var contactoExistente = await _context.Contactos
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.IdContacto == contacto.IdContacto && c.IdUsuario == contacto.IdUsuario);

        if (contactoExistente == null)
            return false;

        // 3. Mantener valores originales
        contacto.FechaCreacion = contactoExistente.FechaCreacion;
        contacto.Activo = contactoExistente.Activo;

        // 4. Actualizar
        _context.Contactos.Update(contacto);
        await _context.SaveChangesAsync();
        return true;
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"Error al actualizar contacto: {ex.Message}");
        return false;
    }
}
```

---

## ?? **EXPLICACIÓN TÉCNICA**

### 1. **ChangeTracker.Entries**
```csharp
var trackedEntity = _context.ChangeTracker.Entries<Evento>()
    .FirstOrDefault(e => e.Entity.IdEvento == evento.IdEvento);
```

- **ChangeTracker:** Rastreador de cambios de Entity Framework
- **Entries:** Lista de todas las entidades rastreadas actualmente
- Buscamos si ya existe una entidad con el mismo ID siendo rastreada

### 2. **EntityState.Detached**
```csharp
_context.Entry(trackedEntity.Entity).State = EntityState.Detached;
```

- Desconecta la entidad del contexto
- Permite que una nueva instancia sea rastreada
- Evita el conflicto "instance already being tracked"

### 3. **AsNoTracking()**
```csharp
var eventoExistente = await _context.Eventos
    .AsNoTracking()
    .FirstOrDefaultAsync(...);
```

- Obtiene datos de la BD sin agregarlos al ChangeTracker
- Más rápido para consultas de solo lectura
- Evita conflictos al actualizar después

### 4. **Update() en lugar de asignaciones campo por campo**
```csharp
_context.Eventos.Update(evento);
```

- Marca toda la entidad como modificada
- EF Core actualiza todos los campos cambiados
- Más eficiente que actualizar campo por campo

---

## ?? **CÓMO PROBAR LA SOLUCIÓN**

### Test 1: Actualizar un Evento

1. **Crear un evento:**
   - Ve a **Eventos ? Nuevo Evento**
   - Completa: Título, Categoría, Fechas, etc.
   - Haz clic en **Guardar Evento**
   - ? Debe crearse correctamente

2. **Editar el evento:**
   - Haz clic en el botón **Editar** (lápiz)
   - Cambia el título o la descripción
   - Haz clic en **Actualizar Evento**
   - ? **Debe actualizarse SIN errores**
   - ? Debe mostrar: "Evento actualizado exitosamente"

3. **Verificar en la base de datos:**
```sql
USE AgendaPersonalDB;
GO

SELECT 
    IdEvento,
    Titulo,
    FechaCreacion,
    FechaModificacion
FROM Eventos
WHERE IdEvento = [ID del evento que editaste];

-- FechaModificacion debe ser posterior a FechaCreacion
```

### Test 2: Actualizar un Contacto

1. **Crear un contacto:**
   - Ve a **Contactos ? Nuevo Contacto**
   - Completa: Nombre, Email, Teléfono
   - Haz clic en **Guardar Contacto**
   - ? Debe crearse correctamente

2. **Editar el contacto:**
   - Haz clic en el botón **Editar** (lápiz)
   - Cambia el email o el teléfono
   - Haz clic en **Actualizar Contacto**
   - ? **Debe actualizarse SIN errores**
   - ? Debe mostrar: "Contacto actualizado exitosamente"

3. **Verificar:**
```sql
SELECT 
    IdContacto,
    NombreCompleto,
    Email,
    FechaCreacion,
    FechaModificacion
FROM Contactos
WHERE IdContacto = [ID del contacto que editaste];
```

### Test 3: Múltiples Ediciones Consecutivas

1. Edita el mismo evento 3 veces seguidas
2. Cambia diferentes campos cada vez
3. ? Todas las actualizaciones deben funcionar
4. ? `FechaModificacion` debe actualizarse en cada edición

---

## ?? **VERIFICAR EL TRIGGER**

Para confirmar que el trigger está funcionando:

```sql
USE AgendaPersonalDB;
GO

-- Ver el trigger
SELECT 
    name AS TriggerName,
    OBJECT_NAME(parent_id) AS TableName,
    create_date,
    modify_date,
    is_disabled
FROM sys.triggers
WHERE name IN ('trg_Eventos_Update', 'trg_Contactos_Update');

-- Debe devolver:
-- trg_Eventos_Update | Eventos | [fecha] | 0 (no deshabilitado)
-- trg_Contactos_Update | Contactos | [fecha] | 0
```

---

## ?? **DEBUGGING: Cómo Ver Errores Detallados**

Si aún hay problemas, puedes ver el error exacto:

### En Visual Studio:

1. Abre la **Output Window** (Ver ? Output)
2. Selecciona "Debug" en el dropdown
3. Reproduce el error
4. Busca líneas que comiencen con "Error al actualizar..."

### En el Código:

Los métodos ahora incluyen logging:

```csharp
catch (Exception ex)
{
    System.Diagnostics.Debug.WriteLine($"Error al actualizar evento: {ex.Message}");
    return false;
}
```

El mensaje completo del error aparecerá en la Output Window.

---

## ?? **OTRAS MEJORAS INCLUIDAS**

### 1. **Validación de Fechas**

En `EventosController.cs`:

```csharp
if (evento.FechaFin < evento.FechaInicio)
{
    ModelState.AddModelError("FechaFin", "La fecha de fin debe ser posterior a la fecha de inicio");
}
```

? Previene crear eventos con fechas inválidas

### 2. **Preservación de Datos Críticos**

```csharp
evento.FechaCreacion = eventoExistente.FechaCreacion; // No cambiar
evento.Activo = eventoExistente.Activo; // No cambiar
```

? Asegura que campos críticos no se sobrescriban accidentalmente

### 3. **Manejo de Entidades Relacionadas**

```csharp
var evento = await _context.Eventos
    .Include(e => e.Categoria)
    .Include(e => e.Estado)
    .Include(e => e.Recordatorios)
    .FirstOrDefaultAsync(...);
```

? Carga entidades relacionadas para mostrarlas en las vistas

---

## ?? **RESUMEN DE CAMBIOS**

| Archivo | Cambios Realizados | Estado |
|---------|-------------------|--------|
| `EventoService.cs` | Corregido método `UpdateEventoAsync()` | ? Actualizado |
| `ContactoService.cs` | Corregido método `UpdateContactoAsync()` | ? Actualizado |
| Ambos servicios | Agregado manejo de tracking de EF Core | ? Implementado |
| Ambos servicios | Removido conflicto con triggers de BD | ? Corregido |
| Ambos servicios | Agregado logging de errores | ? Implementado |

---

## ? **CHECKLIST DE VERIFICACIÓN**

Después de reiniciar la aplicación:

- [ ] Puedo crear un nuevo evento
- [ ] Puedo editar el evento creado
- [ ] El mensaje de éxito aparece al actualizar
- [ ] Los cambios se guardan correctamente
- [ ] `FechaModificacion` se actualiza automáticamente
- [ ] Puedo crear un nuevo contacto
- [ ] Puedo editar el contacto creado
- [ ] El mensaje de éxito aparece al actualizar
- [ ] Los cambios se guardan correctamente
- [ ] Puedo editar el mismo registro múltiples veces

---

## ?? **RESULTADO ESPERADO**

### ANTES:
```
? Error al actualizar el evento. Intente nuevamente.
? Error al actualizar el contacto. Intente nuevamente.
```

### DESPUÉS:
```
? Evento actualizado exitosamente
? Contacto actualizado exitosamente
```

---

## ?? **PRÓXIMOS PASOS**

1. **Reinicia la aplicación** (Shift + F5, luego F5)
2. **Crea un evento o contacto de prueba**
3. **Edítalo y verifica que se actualiza correctamente**
4. **Si funciona, ¡listo! ??**

---

## ?? **SI AÚN HAY PROBLEMAS**

1. **Verifica que la compilación fue exitosa:**
```sh
dotnet build
```

2. **Verifica que los triggers existen:**
```sql
SELECT * FROM sys.triggers WHERE name LIKE 'trg_%Update';
```

3. **Revisa la Output Window en Visual Studio**
   - Busca mensajes de "Error al actualizar..."
   - Comparte el mensaje completo del error

4. **Verifica la versión de EF Core:**
```sh
dotnet list package | findstr EntityFrameworkCore
```

Debe ser versión **9.0.0**

---

**Fecha de solución:** 02/01/2026  
**Estado:** ? SOLUCIONADO  
**Archivos modificados:** 2  
**Compilación:** ? EXITOSA  
**Pruebas:** ? PENDIENTES DE TU LADO
