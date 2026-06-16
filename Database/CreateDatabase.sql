-- =============================================
-- Script de Creación de Base de Datos
-- Proyecto: Agenda Personal MVC
-- Desarrollador: Sistema de Gestión Académica
-- Fecha: 2024
-- =============================================

USE master;
GO

-- Eliminar la base de datos si existe
IF EXISTS (SELECT name FROM sys.databases WHERE name = 'AgendaPersonalDB')
BEGIN
    ALTER DATABASE AgendaPersonalDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE AgendaPersonalDB;
END
GO

-- Crear la base de datos
CREATE DATABASE AgendaPersonalDB;
GO

USE AgendaPersonalDB;
GO

-- =============================================
-- TABLA: Roles
-- Descripción: Almacena los roles del sistema (Admin, Usuario)
-- =============================================
CREATE TABLE Roles (
    IdRol INT PRIMARY KEY IDENTITY(1,1),
    NombreRol NVARCHAR(50) NOT NULL UNIQUE,
    Descripcion NVARCHAR(200) NULL,
    FechaCreacion DATETIME DEFAULT GETDATE(),
    Activo BIT DEFAULT 1
);
GO

-- =============================================
-- TABLA: Usuarios
-- Descripción: Almacena los usuarios del sistema
-- =============================================
CREATE TABLE Usuarios (
    IdUsuario INT PRIMARY KEY IDENTITY(1,1),
    NombreCompleto NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    IdRol INT NOT NULL,
    Telefono NVARCHAR(20) NULL,
    FechaRegistro DATETIME DEFAULT GETDATE(),
    UltimoAcceso DATETIME NULL,
    Activo BIT DEFAULT 1,
    CONSTRAINT FK_Usuarios_Roles FOREIGN KEY (IdRol) REFERENCES Roles(IdRol)
);
GO

-- =============================================
-- TABLA: Categorias
-- Descripción: Categorías para clasificar eventos
-- =============================================
CREATE TABLE Categorias (
    IdCategoria INT PRIMARY KEY IDENTITY(1,1),
    NombreCategoria NVARCHAR(50) NOT NULL UNIQUE,
    Descripcion NVARCHAR(200) NULL,
    ColorHex NVARCHAR(7) DEFAULT '#007bff', -- Color para visualización
    Icono NVARCHAR(50) NULL,
    Activo BIT DEFAULT 1
);
GO

-- =============================================
-- TABLA: EstadosEvento
-- Descripción: Estados posibles de un evento
-- =============================================
CREATE TABLE EstadosEvento (
    IdEstado INT PRIMARY KEY IDENTITY(1,1),
    NombreEstado NVARCHAR(50) NOT NULL UNIQUE,
    Descripcion NVARCHAR(200) NULL,
    ColorHex NVARCHAR(7) DEFAULT '#6c757d',
    Activo BIT DEFAULT 1
);
GO

-- =============================================
-- TABLA: Contactos
-- Descripción: Contactos personales del usuario
-- =============================================
CREATE TABLE Contactos (
    IdContacto INT PRIMARY KEY IDENTITY(1,1),
    IdUsuario INT NOT NULL,
    NombreCompleto NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NULL,
    Telefono NVARCHAR(20) NULL,
    TelefonoSecundario NVARCHAR(20) NULL,
    Direccion NVARCHAR(200) NULL,
    Empresa NVARCHAR(100) NULL,
    Cargo NVARCHAR(100) NULL,
    FechaNacimiento DATE NULL,
    Notas NVARCHAR(500) NULL,
    FechaCreacion DATETIME DEFAULT GETDATE(),
    FechaModificacion DATETIME NULL,
    Favorito BIT DEFAULT 0,
    Activo BIT DEFAULT 1,
    CONSTRAINT FK_Contactos_Usuarios FOREIGN KEY (IdUsuario) REFERENCES Usuarios(IdUsuario)
);
GO

-- =============================================
-- TABLA: Eventos
-- Descripción: Eventos/Citas de la agenda
-- =============================================
CREATE TABLE Eventos (
    IdEvento INT PRIMARY KEY IDENTITY(1,1),
    IdUsuario INT NOT NULL,
    IdCategoria INT NOT NULL,
    IdEstado INT NOT NULL,
    Titulo NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(500) NULL,
    FechaInicio DATETIME NOT NULL,
    FechaFin DATETIME NOT NULL,
    Ubicacion NVARCHAR(200) NULL,
    TodoElDia BIT DEFAULT 0,
    Prioridad NVARCHAR(20) DEFAULT 'Media', -- Alta, Media, Baja
    Notas NVARCHAR(1000) NULL,
    FechaCreacion DATETIME DEFAULT GETDATE(),
    FechaModificacion DATETIME NULL,
    Activo BIT DEFAULT 1,
    CONSTRAINT FK_Eventos_Usuarios FOREIGN KEY (IdUsuario) REFERENCES Usuarios(IdUsuario),
    CONSTRAINT FK_Eventos_Categorias FOREIGN KEY (IdCategoria) REFERENCES Categorias(IdCategoria),
    CONSTRAINT FK_Eventos_Estados FOREIGN KEY (IdEstado) REFERENCES EstadosEvento(IdEstado),
    CONSTRAINT CHK_FechaEvento CHECK (FechaFin >= FechaInicio)
);
GO

-- =============================================
-- TABLA: Recordatorios
-- Descripción: Recordatorios asociados a eventos
-- =============================================
CREATE TABLE Recordatorios (
    IdRecordatorio INT PRIMARY KEY IDENTITY(1,1),
    IdEvento INT NOT NULL,
    TiempoAntes INT NOT NULL, -- Minutos antes del evento
    Mensaje NVARCHAR(200) NULL,
    TipoNotificacion NVARCHAR(50) DEFAULT 'Sistema', -- Sistema, Email, SMS
    FechaRecordatorio DATETIME NOT NULL,
    Enviado BIT DEFAULT 0,
    FechaEnvio DATETIME NULL,
    Activo BIT DEFAULT 1,
    CONSTRAINT FK_Recordatorios_Eventos FOREIGN KEY (IdEvento) REFERENCES Eventos(IdEvento) ON DELETE CASCADE
);
GO

-- =============================================
-- TABLA: EventosContactos (Relación Muchos a Muchos)
-- Descripción: Asocia contactos con eventos
-- =============================================
CREATE TABLE EventosContactos (
    IdEventoContacto INT PRIMARY KEY IDENTITY(1,1),
    IdEvento INT NOT NULL,
    IdContacto INT NOT NULL,
    FechaAsociacion DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_EventosContactos_Eventos FOREIGN KEY (IdEvento) REFERENCES Eventos(IdEvento) ON DELETE CASCADE,
    CONSTRAINT FK_EventosContactos_Contactos FOREIGN KEY (IdContacto) REFERENCES Contactos(IdContacto),
    CONSTRAINT UQ_EventoContacto UNIQUE (IdEvento, IdContacto)
);
GO

-- =============================================
-- ÍNDICES PARA MEJORAR RENDIMIENTO
-- =============================================
CREATE INDEX IX_Usuarios_Email ON Usuarios(Email);
CREATE INDEX IX_Usuarios_Username ON Usuarios(Username);
CREATE INDEX IX_Usuarios_IdRol ON Usuarios(IdRol);
CREATE INDEX IX_Contactos_IdUsuario ON Contactos(IdUsuario);
CREATE INDEX IX_Contactos_Favorito ON Contactos(Favorito);
CREATE INDEX IX_Eventos_IdUsuario ON Eventos(IdUsuario);
CREATE INDEX IX_Eventos_FechaInicio ON Eventos(FechaInicio);
CREATE INDEX IX_Eventos_IdCategoria ON Eventos(IdCategoria);
CREATE INDEX IX_Eventos_IdEstado ON Eventos(IdEstado);
CREATE INDEX IX_Recordatorios_IdEvento ON Recordatorios(IdEvento);
CREATE INDEX IX_Recordatorios_FechaRecordatorio ON Recordatorios(FechaRecordatorio);
GO

-- =============================================
-- DATOS INICIALES: Roles
-- =============================================
INSERT INTO Roles (NombreRol, Descripcion) VALUES
('Administrador', 'Usuario con acceso completo al sistema'),
('Usuario', 'Usuario estándar con acceso limitado');
GO

-- =============================================
-- DATOS INICIALES: Estados de Evento
-- =============================================
INSERT INTO EstadosEvento (NombreEstado, Descripcion, ColorHex) VALUES
('Pendiente', 'Evento programado y pendiente de realizar', '#ffc107'),
('Completado', 'Evento completado exitosamente', '#28a745'),
('Cancelado', 'Evento cancelado', '#dc3545');
GO

-- =============================================
-- DATOS INICIALES: Categorías
-- =============================================
INSERT INTO Categorias (NombreCategoria, Descripcion, ColorHex, Icono) VALUES
('Trabajo', 'Eventos relacionados con el trabajo', '#007bff', 'briefcase'),
('Personal', 'Eventos personales', '#6f42c1', 'user'),
('Estudio', 'Eventos académicos y de estudio', '#20c997', 'book'),
('Salud', 'Citas médicas y eventos de salud', '#dc3545', 'heart');
GO

-- =============================================
-- DATOS INICIALES: Usuario Administrador
-- Password: Admin123 (Hash simple para desarrollo - usar bcrypt en producción)
-- =============================================
INSERT INTO Usuarios (NombreCompleto, Email, Username, PasswordHash, IdRol, Telefono) VALUES
('Administrador del Sistema', 'admin@agenda.com', 'admin', 'Admin123', 1, '000-000-0000');
GO

-- =============================================
-- DATOS INICIALES: Usuario de Prueba
-- Password: User123
-- =============================================
INSERT INTO Usuarios (NombreCompleto, Email, Username, PasswordHash, IdRol, Telefono) VALUES
('Usuario de Prueba', 'usuario@agenda.com', 'usuario', 'User123', 2, '111-111-1111');
GO

-- =============================================
-- VISTA: Eventos con Información Completa
-- =============================================
CREATE VIEW vw_EventosCompletos AS
SELECT 
    e.IdEvento,
    e.IdUsuario,
    u.NombreCompleto AS NombreUsuario,
    e.Titulo,
    e.Descripcion,
    e.FechaInicio,
    e.FechaFin,
    e.Ubicacion,
    e.TodoElDia,
    e.Prioridad,
    c.NombreCategoria,
    c.ColorHex AS ColorCategoria,
    es.NombreEstado,
    es.ColorHex AS ColorEstado,
    e.Notas,
    e.FechaCreacion,
    e.Activo
FROM Eventos e
INNER JOIN Usuarios u ON e.IdUsuario = u.IdUsuario
INNER JOIN Categorias c ON e.IdCategoria = c.IdCategoria
INNER JOIN EstadosEvento es ON e.IdEstado = es.IdEstado;
GO

-- =============================================
-- VISTA: Contactos con Conteo de Eventos
-- =============================================
CREATE VIEW vw_ContactosConEventos AS
SELECT 
    c.IdContacto,
    c.IdUsuario,
    c.NombreCompleto,
    c.Email,
    c.Telefono,
    c.Empresa,
    c.Cargo,
    c.Favorito,
    COUNT(ec.IdEvento) AS TotalEventos
FROM Contactos c
LEFT JOIN EventosContactos ec ON c.IdContacto = ec.IdContacto
WHERE c.Activo = 1
GROUP BY c.IdContacto, c.IdUsuario, c.NombreCompleto, c.Email, c.Telefono, c.Empresa, c.Cargo, c.Favorito;
GO

-- =============================================
-- PROCEDIMIENTO ALMACENADO: Obtener Eventos del Día
-- =============================================
CREATE PROCEDURE sp_ObtenerEventosDelDia
    @IdUsuario INT,
    @Fecha DATE
AS
BEGIN
    SELECT * FROM vw_EventosCompletos
    WHERE IdUsuario = @IdUsuario
    AND CAST(FechaInicio AS DATE) = @Fecha
    AND Activo = 1
    ORDER BY FechaInicio;
END
GO

-- =============================================
-- PROCEDIMIENTO ALMACENADO: Obtener Recordatorios Pendientes
-- =============================================
CREATE PROCEDURE sp_ObtenerRecordatoriosPendientes
    @FechaActual DATETIME
AS
BEGIN
    SELECT 
        r.IdRecordatorio,
        r.IdEvento,
        e.Titulo,
        e.IdUsuario,
        u.Email,
        r.Mensaje,
        r.FechaRecordatorio,
        r.TipoNotificacion
    FROM Recordatorios r
    INNER JOIN Eventos e ON r.IdEvento = e.IdEvento
    INNER JOIN Usuarios u ON e.IdUsuario = u.IdUsuario
    WHERE r.FechaRecordatorio <= @FechaActual
    AND r.Enviado = 0
    AND r.Activo = 1
    AND e.Activo = 1;
END
GO

-- =============================================
-- PROCEDIMIENTO ALMACENADO: Estadísticas del Usuario
-- =============================================
CREATE PROCEDURE sp_ObtenerEstadisticasUsuario
    @IdUsuario INT
AS
BEGIN
    SELECT 
        (SELECT COUNT(*) FROM Contactos WHERE IdUsuario = @IdUsuario AND Activo = 1) AS TotalContactos,
        (SELECT COUNT(*) FROM Eventos WHERE IdUsuario = @IdUsuario AND Activo = 1) AS TotalEventos,
        (SELECT COUNT(*) FROM Eventos WHERE IdUsuario = @IdUsuario AND IdEstado = 1 AND Activo = 1) AS EventosPendientes,
        (SELECT COUNT(*) FROM Eventos WHERE IdUsuario = @IdUsuario AND IdEstado = 2 AND Activo = 1) AS EventosCompletados,
        (SELECT COUNT(*) FROM Eventos e 
         INNER JOIN Recordatorios r ON e.IdEvento = r.IdEvento 
         WHERE e.IdUsuario = @IdUsuario AND r.Enviado = 0 AND r.Activo = 1) AS RecordatoriosPendientes;
END
GO

-- =============================================
-- FUNCIÓN: Calcular Edad desde Fecha de Nacimiento
-- =============================================
CREATE FUNCTION fn_CalcularEdad (@FechaNacimiento DATE)
RETURNS INT
AS
BEGIN
    RETURN DATEDIFF(YEAR, @FechaNacimiento, GETDATE()) - 
           CASE 
               WHEN MONTH(@FechaNacimiento) > MONTH(GETDATE()) OR 
                    (MONTH(@FechaNacimiento) = MONTH(GETDATE()) AND DAY(@FechaNacimiento) > DAY(GETDATE()))
               THEN 1 
               ELSE 0 
           END;
END
GO

-- =============================================
-- TRIGGER: Actualizar FechaModificacion en Eventos
-- =============================================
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
GO

-- =============================================
-- TRIGGER: Actualizar FechaModificacion en Contactos
-- =============================================
CREATE TRIGGER trg_Contactos_Update
ON Contactos
AFTER UPDATE
AS
BEGIN
    UPDATE Contactos
    SET FechaModificacion = GETDATE()
    FROM Contactos c
    INNER JOIN inserted i ON c.IdContacto = i.IdContacto;
END
GO

-- =============================================
-- SCRIPT COMPLETADO
-- =============================================
PRINT '? Base de datos AgendaPersonalDB creada exitosamente';
PRINT '? Tablas creadas: Roles, Usuarios, Categorias, EstadosEvento, Contactos, Eventos, Recordatorios, EventosContactos';
PRINT '? Índices creados para optimización';
PRINT '? Datos iniciales insertados';
PRINT '? Vistas, procedimientos almacenados y triggers creados';
PRINT '? Usuario Admin: admin / Admin123';
PRINT '? Usuario Prueba: usuario / User123';
GO
