-- =============================================
-- Script para Migración de Contraseñas a Hash
-- Proyecto: Agenda Personal
-- Propósito: NO es necesario ejecutar este script
-- =============================================

USE AgendaPersonalDB;
GO

PRINT '?? INFORMACIÓN IMPORTANTE SOBRE CONTRASEÑAS';
PRINT '============================================';
PRINT '';
PRINT '? Las contraseñas actuales (en texto plano) seguirán funcionando.';
PRINT '';
PRINT '?? MIGRACIÓN AUTOMÁTICA:';
PRINT '   - Cuando un usuario inicie sesión, su contraseña se convertirá';
PRINT '     automáticamente a formato hash PBKDF2.';
PRINT '   - No necesitas ejecutar ningún script manualmente.';
PRINT '   - El sistema detecta automáticamente si una contraseña está en';
PRINT '     texto plano y la actualiza al hacer login.';
PRINT '';
PRINT '?? SEGURIDAD:';
PRINT '   - Algoritmo: PBKDF2 con SHA-256';
PRINT '   - Iteraciones: 100,000 (recomendado por OWASP)';
PRINT '   - Salt: 128 bits aleatorio por contraseña';
PRINT '   - Hash: 256 bits';
PRINT '';
PRINT '?? USUARIOS DE PRUEBA ACTUALES:';
PRINT '   - admin / Admin123';
PRINT '   - usuario / User123';
PRINT '';
PRINT '? Estas contraseñas seguirán funcionando y se convertirán a hash';
PRINT '   automáticamente en el primer inicio de sesión.';
PRINT '';
PRINT '?? ESTADO ACTUAL DE LAS CONTRASEÑAS:';
GO

SELECT 
    Username,
    CASE 
        WHEN LEN(PasswordHash) < 50 THEN 'Texto Plano (se migrará automáticamente)'
        WHEN PasswordHash LIKE '%[.]%[.]%' THEN 'Hash PBKDF2 (seguro)'
        ELSE 'Formato desconocido'
    END AS EstadoPassword,
    LEN(PasswordHash) AS LongitudHash,
    FechaRegistro,
    UltimoAcceso
FROM Usuarios
WHERE Activo = 1
ORDER BY IdUsuario;
GO

PRINT '';
PRINT '============================================';
PRINT '? No se requiere ninguna acción adicional';
PRINT '============================================';
GO

-- =============================================
-- SCRIPT OPCIONAL: Hashear Contraseñas Manualmente
-- =============================================
-- NOTA: Este script NO es necesario porque la aplicación
-- hace la migración automáticamente al iniciar sesión.
--
-- Si deseas hashear las contraseñas manualmente DESDE C#:
-- 1. Ejecuta la aplicación
-- 2. Ve a: /Usuarios/MigrarPasswords (si creas ese endpoint)
-- 3. O simplemente espera a que los usuarios inicien sesión
-- =============================================

-- Ver formato de hash de ejemplo:
PRINT '';
PRINT '?? FORMATO DE HASH PBKDF2:';
PRINT '   iterations.salt.hash';
PRINT '   Ejemplo: 100000.base64salt.base64hash';
PRINT '';
GO
