# ?? GUÍA DE USO PASO A PASO - Agenda Personal

## ?? ANTES DE COMENZAR

### Requisitos Verificados
- ? Visual Studio 2022 o superior instalado
- ? .NET 10 SDK instalado
- ? SQL Server o SQL Server LocalDB instalado
- ? Proyecto compilado sin errores

---

## 1?? CREAR LA BASE DE DATOS

### Opción A: Usando SQL Server Management Studio (SSMS)

1. Abre **SQL Server Management Studio (SSMS)**
2. Conéctate a tu servidor local:
   - Nombre del servidor: `(localdb)\mssqllocaldb` o `localhost`
   - Autenticación: Windows Authentication
3. Haz clic en **Archivo ? Abrir ? Archivo**
4. Navega hasta: `C:\Users\PC\source\repos\Agenda\Database\CreateDatabase.sql`
5. Presiona **F5** o haz clic en **Ejecutar**
6. Espera a que termine (verás mensajes de éxito)
7. Refresca el árbol de bases de datos
8. Deberías ver **AgendaPersonalDB**

### Opción B: Desde Visual Studio

1. En Visual Studio, ve a **Ver ? Explorador de SQL Server**
2. Conéctate a **(localdb)\mssqllocaldb**
3. Haz clic derecho en **Databases ? Nueva consulta**
4. Copia y pega el contenido de `Database\CreateDatabase.sql`
5. Haz clic en **Ejecutar** (icono de play verde)

### ? Verificación
Ejecuta esta consulta para verificar:
```sql
USE AgendaPersonalDB;
SELECT COUNT(*) FROM Usuarios; -- Debe devolver 2 (admin y usuario)
SELECT COUNT(*) FROM Categorias; -- Debe devolver 4
SELECT COUNT(*) FROM EstadosEvento; -- Debe devolver 3
```

---

## 2?? VERIFICAR CADENA DE CONEXIÓN

1. Abre: `Agenda\appsettings.json`
2. Verifica la cadena de conexión:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=AgendaPersonalDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
```

### Si usas SQL Server (no LocalDB), cámbiala a:
```json
"DefaultConnection": "Server=localhost;Database=AgendaPersonalDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

### Si usas autenticación SQL Server:
```json
"DefaultConnection": "Server=localhost;Database=AgendaPersonalDB;User Id=tu_usuario;Password=tu_password;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

---

## 3?? EJECUTAR LA APLICACIÓN

### Desde Visual Studio

1. Abre el proyecto en **Visual Studio 2022**
2. Asegúrate de que el proyecto **Agenda** esté seleccionado como proyecto de inicio
3. Presiona **F5** o haz clic en el botón **? Agenda**
4. El navegador se abrirá automáticamente

### Desde Terminal/CMD

```bash
cd C:\Users\PC\source\repos\Agenda\Agenda
dotnet run
```

Luego abre el navegador en: `https://localhost:5001` (el puerto puede variar)

---

## 4?? PRIMER USO - LOGIN

Al abrir la aplicación, verás la página de **Login**.

### Usuarios Precargados:

#### ????? Administrador
- **Usuario:** `admin`
- **Contraseña:** `Admin123`
- **Permisos:** Acceso total

#### ?? Usuario Normal
- **Usuario:** `usuario`
- **Contraseña:** `User123`
- **Permisos:** Acceso estándar

### Iniciar Sesión:
1. Ingresa el usuario y contraseña
2. (Opcional) Marca "Recordarme"
3. Haz clic en **Iniciar Sesión**
4. Serás redirigido al Dashboard

---

## 5?? REGISTRAR UN NUEVO USUARIO

Si prefieres crear tu propia cuenta:

1. En la página de Login, haz clic en **Registrarse**
2. Completa el formulario:
   - **Nombre Completo:** Tu nombre
   - **Correo Electrónico:** email@ejemplo.com
   - **Teléfono:** (opcional) 123-456-7890
   - **Nombre de Usuario:** mínimo 4 caracteres, único
   - **Contraseña:** mínimo 6 caracteres
   - **Confirmar Contraseña:** debe coincidir
3. Haz clic en **Crear Cuenta**
4. Serás redirigido al Login
5. Inicia sesión con tus nuevas credenciales

---

## 6?? EXPLORAR EL DASHBOARD

Una vez dentro, verás el **Panel de Control** con:

### Estadísticas
- **Total Contactos:** 0 (al inicio)
- **Total Eventos:** 0 (al inicio)
- **Pendientes:** Eventos no completados
- **Recordatorios:** Recordatorios sin enviar

### Secciones
- **Eventos de Hoy:** Lista de eventos programados para hoy
- **Próximos Eventos (7 días):** Eventos de la próxima semana
- **Acciones Rápidas:** Botones para crear eventos, contactos, ver favoritos

---

## 7?? CREAR TU PRIMER CONTACTO

### Paso a Paso:

1. **Desde el Dashboard:**
   - Haz clic en "Nuevo Contacto" en las acciones rápidas
   
   **O desde el menú:**
   - Haz clic en **Contactos** en la barra de navegación
   - Haz clic en **Nuevo Contacto** (botón verde)

2. **Completa el formulario:**
   - **Nombre Completo:** (Obligatorio) Ej: Juan Pérez García
   - **Email:** (Opcional) juan.perez@empresa.com
   - **Teléfono:** (Opcional) 555-1234
   - **Teléfono Secundario:** (Opcional) 555-5678
   - **Fecha de Nacimiento:** (Opcional) Selecciona del calendario
   - **Dirección:** (Opcional) Calle Principal 123
   - **Empresa:** (Opcional) Empresa ABC
   - **Cargo:** (Opcional) Gerente de Ventas
   - **Notas:** (Opcional) Información adicional
   - **? Marcar como favorito:** Checkbox opcional

3. **Guardar:**
   - Haz clic en **Guardar Contacto**
   - Verás un mensaje de éxito
   - Serás redirigido a la lista de contactos

### Operaciones con Contactos:

- **Ver Detalles:** Haz clic en el icono de ojo ???
- **Editar:** Haz clic en el icono de lápiz ??
- **Eliminar:** Haz clic en el icono de papelera ??? (requiere confirmación)
- **Buscar:** Usa el cuadro de búsqueda en la parte superior
- **Ver Favoritos:** Ve al menú ? Contactos ? Favoritos

---

## 8?? CREAR TU PRIMER EVENTO

### Paso a Paso:

1. **Desde el Dashboard:**
   - Haz clic en "Nuevo Evento" en las acciones rápidas
   
   **O desde el menú:**
   - Haz clic en **Eventos** en la barra de navegación
   - Haz clic en **Nuevo Evento** (botón verde)

2. **Completa el formulario:**

   **Información Básica:**
   - **Título:** (Obligatorio) Ej: Reunión con cliente
   - **Prioridad:** (Obligatorio) Alta / Media / Baja
   - **Descripción:** (Opcional) Discutir propuesta de proyecto

   **Clasificación:**
   - **Categoría:** (Obligatorio) Selecciona: Trabajo, Personal, Estudio, Salud
   - **Estado:** (Obligatorio) Pendiente / Completado / Cancelado

   **Fechas y Horarios:**
   - **Fecha de Inicio:** (Obligatorio) Selecciona fecha y hora
   - **Fecha de Fin:** (Obligatorio) Debe ser posterior a la fecha de inicio
   - **? Todo el día:** Marca si es un evento de día completo

   **Ubicación:**
   - **Ubicación:** (Opcional) Ej: Oficina Central, Sala de Juntas

   **Notas:**
   - **Notas Adicionales:** (Opcional) Información extra

   **Recordatorios:**
   - Marca los checkboxes de los recordatorios que deseas:
     - ? 15 minutos antes
     - ? 30 minutos antes
     - ? 1 hora antes
     - ? 1 día antes

3. **Guardar:**
   - Haz clic en **Guardar Evento**
   - Verás un mensaje de éxito
   - Serás redirigido a la lista de eventos

### Ejemplo Completo de Evento:

```
Título: Presentación de Proyecto Final
Prioridad: Alta
Descripción: Presentar el sistema de Agenda Personal ante los profesores
Categoría: Estudio
Estado: Pendiente
Fecha Inicio: 15/01/2024 10:00
Fecha Fin: 15/01/2024 12:00
Ubicación: Aula 305, Universidad
Notas: Llevar laptop y presentación en USB de respaldo
Recordatorios: ? 1 día antes, ? 1 hora antes
```

### Operaciones con Eventos:

- **Ver Detalles:** Haz clic en "Ver" en la tarjeta del evento
- **Editar:** Haz clic en "Editar" (icono de lápiz)
- **Eliminar:** Haz clic en "Eliminar" (icono de papelera)
- **Filtrar por Categoría:** Usa el selector de categorías
- **Filtrar por Estado:** Usa el selector de estados
- **Ver Pendientes:** Haz clic en "Ver Pendientes" (acceso rápido)

---

## 9?? GESTIÓN DE RECORDATORIOS

Los recordatorios se crean automáticamente al crear un evento:

### Cómo Funcionan:

1. Al crear un evento, seleccionas los tiempos de anticipación
2. El sistema calcula la fecha/hora del recordatorio automáticamente
3. Los recordatorios aparecen en:
   - Vista de detalles del evento
   - Estadísticas del dashboard

### Estados de Recordatorios:

- **? Pendiente:** Aún no se ha enviado (amarillo)
- **? Enviado:** Ya fue procesado (verde)

### Ver Recordatorios:

1. Ve a la vista de **Detalles** de un evento
2. Desplázate hasta la sección **Recordatorios Configurados**
3. Verás la lista con:
   - Fecha y hora del recordatorio
   - Tiempo de anticipación
   - Estado (Pendiente/Enviado)

---

## ?? FUNCIONALIDADES AVANZADAS

### Filtros en Eventos

**Filtrar por Categoría:**
1. Ve a **Eventos**
2. Usa el selector "Filtrar por Categoría"
3. Selecciona: Trabajo, Personal, Estudio o Salud
4. La lista se actualizará automáticamente

**Filtrar por Estado:**
1. Ve a **Eventos**
2. Usa el selector "Filtrar por Estado"
3. Selecciona: Pendiente, Completado o Cancelado
4. La lista se actualizará automáticamente

### Búsqueda de Contactos

1. Ve a **Contactos**
2. En el cuadro de búsqueda, escribe:
   - Parte del nombre del contacto
   - Parte del email
3. Haz clic en **Buscar**
4. Los resultados se mostrarán filtrados

### Contactos Favoritos

1. Al crear/editar un contacto, marca **"Marcar como favorito"**
2. Para ver todos los favoritos:
   - Ve a **Dashboard** ? **Acciones Rápidas** ? **Contactos Favoritos**
   - O usa el enlace directo en el menú

### Cambiar Estado de Evento

1. Ve a **Eventos** ? **Editar** un evento
2. Cambia el **Estado** a:
   - **Pendiente:** Evento aún no realizado
   - **Completado:** Evento finalizado exitosamente
   - **Cancelado:** Evento cancelado
3. Guarda los cambios

---

## 1??1?? VISUALIZACIÓN DE COLORES

El sistema usa códigos de color para facilitar la identificación:

### Categorías de Eventos:
- ?? **Trabajo:** Azul (#007bff)
- ?? **Personal:** Púrpura (#6f42c1)
- ?? **Estudio:** Verde (#20c997)
- ?? **Salud:** Rojo (#dc3545)

### Estados de Eventos:
- ?? **Pendiente:** Amarillo (#ffc107)
- ?? **Completado:** Verde (#28a745)
- ?? **Cancelado:** Rojo (#dc3545)

### Prioridades:
- ?? **Alta:** Badge rojo con icono de alerta
- ?? **Media:** Badge amarillo
- ? **Baja:** Sin badge especial

---

## 1??2?? NAVEGACIÓN

### Barra de Navegación Principal:

- **?? Inicio:** Regresa al Dashboard
- **?? Eventos:** Gestión de eventos
- **?? Contactos:** Gestión de contactos
- **?? [Tu Nombre]:** Menú desplegable con:
  - Mi Perfil (en desarrollo)
  - Configuración (en desarrollo)
  - Rol: Usuario/Administrador
  - Cerrar Sesión

### Breadcrumbs (Migas de pan):

En cada página verás el título y la descripción:
- **Dashboard:** "Panel de Control - Bienvenido, [Nombre]"
- **Contactos:** "Mis Contactos - Gestiona tu lista de contactos"
- **Eventos:** "Mis Eventos - Administra tus eventos y citas"

---

## 1??3?? CERRAR SESIÓN

Para cerrar sesión de forma segura:

1. Haz clic en tu nombre en la esquina superior derecha
2. Selecciona **Cerrar Sesión**
3. Serás redirigido al Login
4. Tu sesión se limpiará completamente

---

## 1??4?? SOLUCIÓN DE PROBLEMAS COMUNES

### Error: "No se puede conectar a la base de datos"

**Solución:**
1. Verifica que SQL Server esté corriendo:
   - Abre **Servicios de Windows** (services.msc)
   - Busca "SQL Server (MSSQLLOCALDB)"
   - Estado debe ser "En ejecución"
2. Verifica la cadena de conexión en `appsettings.json`
3. Asegúrate de haber ejecutado el script de BD

### Error: "La base de datos 'AgendaPersonalDB' no existe"

**Solución:**
1. Ejecuta el script `Database\CreateDatabase.sql` nuevamente
2. Verifica en SSMS que la BD fue creada
3. Refresca las conexiones en Visual Studio

### Error: "Usuario o contraseña incorrectos"

**Solución:**
1. Verifica que estés usando las credenciales correctas:
   - admin / Admin123
   - usuario / User123
2. Asegúrate de no tener espacios al inicio/final
3. Las contraseñas son case-sensitive (distinguen mayúsculas/minúsculas)

### Error: "La sesión expiró"

**Solución:**
1. La sesión dura 30 minutos de inactividad
2. Simplemente vuelve a iniciar sesión
3. Para sesiones más largas, edita `Program.cs` línea 20:
   ```csharp
   options.IdleTimeout = TimeSpan.FromMinutes(60); // 1 hora
   ```

### La aplicación no compila

**Solución:**
1. Limpia la solución: **Build ? Clean Solution**
2. Restaura los paquetes NuGet: **Tools ? NuGet Package Manager ? Restore**
3. Reconstruye: **Build ? Rebuild Solution**

---

## 1??5?? TIPS Y MEJORES PRÁCTICAS

### Para Usuarios

? **DO (Hacer):**
- Usa nombres descriptivos para eventos
- Configura recordatorios para eventos importantes
- Marca contactos frecuentes como favoritos
- Actualiza el estado de eventos cuando los completes
- Usa las categorías para organizar mejor tus eventos

? **DON'T (No hacer):**
- No uses contraseñas débiles en cuentas reales
- No elimines contactos con datos importantes sin verificar
- No crees eventos con fechas de fin anteriores al inicio

### Para Desarrollo

? **Recomendaciones:**
- Revisa los comentarios XML en el código
- Usa el README.md para referencia de arquitectura
- Consulta el script SQL para entender la estructura de BD
- Los servicios están documentados con ejemplos de uso

---

## 1??6?? DATOS DE PRUEBA ADICIONALES

Si quieres agregar más datos de prueba para experimentar:

### Crear Contactos Rápidamente:

1. Juan Pérez - Gerente de Ventas - Empresa ABC
2. María García - Doctora - Hospital Central
3. Carlos López - Profesor - Universidad Nacional
4. Ana Martínez - Contador - Firma Contable

### Crear Eventos Variados:

**Trabajo:**
- Reunión de equipo (semanal)
- Presentación de ventas
- Capacitación corporativa

**Personal:**
- Cumpleaños de familiar
- Cena con amigos
- Viaje de fin de semana

**Estudio:**
- Examen final
- Entrega de proyecto
- Clase de inglés

**Salud:**
- Cita médica general
- Laboratorio clínico
- Terapia física

---

## 1??7?? RESUMEN RÁPIDO

### Inicio Rápido (5 minutos):

1. ? Ejecutar script SQL en SSMS
2. ? Abrir proyecto en Visual Studio
3. ? Presionar F5
4. ? Login con admin / Admin123
5. ? Crear 2-3 contactos
6. ? Crear 2-3 eventos
7. ? Explorar el dashboard

---

## 1??8?? ATAJOS DE TECLADO

En Visual Studio:
- **F5:** Ejecutar con depuración
- **Ctrl + F5:** Ejecutar sin depuración
- **Ctrl + Shift + B:** Compilar solución

En la aplicación:
- **Tab:** Navegar entre campos de formulario
- **Enter:** Enviar formulario (cuando está en el botón)
- **Esc:** Cancelar modal/diálogo

---

## 1??9?? RECURSOS ADICIONALES

### Archivos Importantes:

- **README.md:** Documentación completa del proyecto
- **Database/CreateDatabase.sql:** Script de base de datos
- **appsettings.json:** Configuración de conexión
- **Program.cs:** Configuración de la aplicación

### Carpetas Clave:

- **Controllers/:** Lógica de controladores MVC
- **Models/:** Modelos de datos y ViewModels
- **Views/:** Vistas Razor (.cshtml)
- **Services/:** Servicios de lógica de negocio
- **Data/:** Contexto de base de datos

---

## 2??0?? SOPORTE

### Para Problemas:

1. Revisa esta guía completa
2. Consulta el README.md
3. Revisa los comentarios en el código
4. Verifica los logs de error en Visual Studio (Output Window)

### Para Preguntas Académicas:

- Revisa la documentación de ASP.NET Core MVC
- Consulta los tutoriales oficiales de Microsoft
- Explora el código fuente (está bien comentado)

---

¡Feliz codificación! ???????

**Última actualización:** 2024
**Versión de la guía:** 1.0
