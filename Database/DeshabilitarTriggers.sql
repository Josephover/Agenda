-- =============================================
-- Script para Deshabilitar Triggers Conflictivos
-- Proyecto: Agenda Personal
-- Propósito: Evitar conflictos con EF Core al actualizar FechaModificacion
-- =============================================

USE AgendaPersonalDB;
GO

PRINT '?? Deshabilitando triggers conflictivos...';
GO

-- Deshabilitar trigger de Eventos
IF EXISTS (SELECT * FROM sys.triggers WHERE name = 'trg_Eventos_Update')
BEGIN
    DISABLE TRIGGER trg_Eventos_Update ON Eventos;
    PRINT '? Trigger trg_Eventos_Update deshabilitado';
END
ELSE
BEGIN
    PRINT '? Trigger trg_Eventos_Update no encontrado';
END
GO

-- Deshabilitar trigger de Contactos
IF EXISTS (SELECT * FROM sys.triggers WHERE name = 'trg_Contactos_Update')
BEGIN
    DISABLE TRIGGER trg_Contactos_Update ON Contactos;
    PRINT '? Trigger trg_Contactos_Update deshabilitado';
END
ELSE
BEGIN
    PRINT '? Trigger trg_Contactos_Update no encontrado';
END
GO

-- Verificar estado de los triggers
PRINT '';
PRINT '?? Estado actual de los triggers:';
GO

SELECT 
    name AS TriggerName,
    OBJECT_NAME(parent_id) AS TableName,
    is_disabled,
    CASE 
        WHEN is_disabled = 1 THEN 'Deshabilitado ?'
        ELSE 'Activo'
    END AS Estado
FROM sys.triggers
WHERE name IN ('trg_Eventos_Update', 'trg_Contactos_Update');
GO

PRINT '';
PRINT '? Script completado. Los triggers han sido deshabilitados.';
PRINT '?? La actualización de FechaModificacion ahora se maneja desde Entity Framework.';
GO
