-- ============================================================================
-- Script de creación de base de datos y datos de prueba: SIGEBI (SGIbiblioteca)
-- Motor: SQL Server
-- ============================================================================

IF DB_ID(N'SIGEBI') IS NULL
BEGIN
    CREATE DATABASE [SIGEBI];
END
GO

USE [SIGEBI];
GO

-- ----------------------------------------------------------------------------
-- Tabla de historial de migraciones EF Core
-- ----------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.__EFMigrationsHistory', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[__EFMigrationsHistory] (
        [MigrationId]    NVARCHAR(150) NOT NULL,
        [ProductVersion] NVARCHAR(32)  NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY CLUSTERED ([MigrationId] ASC)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[__EFMigrationsHistory] WHERE [MigrationId] = N'20260620195502_CreacionInicial')
BEGIN
    INSERT INTO [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260620195502_CreacionInicial', N'8.0.28');
END
GO

-- ----------------------------------------------------------------------------
-- Tabla: Usuarios
-- ----------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.Usuarios', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Usuarios] (
        [Id]                INT           IDENTITY(1,1) NOT NULL,
        [Nombre]            NVARCHAR(MAX) NOT NULL,
        [Apellido]          NVARCHAR(MAX) NOT NULL,
        [Correo]            NVARCHAR(MAX) NOT NULL,
        [Telefono]          NVARCHAR(MAX) NOT NULL,
        [FechaCreacion]     DATETIME2(7)  NOT NULL,
        [CreadoPor]         NVARCHAR(MAX) NOT NULL,
        [FechaModificacion] DATETIME2(7)  NULL,
        [ModificadoPor]     NVARCHAR(MAX) NULL,
        [Estado]            BIT           NOT NULL,
        [PasswordHash]      NVARCHAR(255) NULL,
        [Rol]               NVARCHAR(50)  NULL,
        CONSTRAINT [PK_Usuarios] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END
GO

-- ----------------------------------------------------------------------------
-- Tabla: Libros
-- ----------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.Libros', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Libros] (
        [Id]                 INT           IDENTITY(1,1) NOT NULL,
        [Titulo]             NVARCHAR(MAX) NOT NULL,
        [Autor]              NVARCHAR(MAX) NOT NULL,
        [ISBN]               NVARCHAR(MAX) NOT NULL,
        [Categoria]          NVARCHAR(MAX) NOT NULL,
        [CantidadTotal]      INT           NOT NULL,
        [CantidadDisponible] INT           NOT NULL,
        [Estado]             NVARCHAR(MAX) NOT NULL,
        [FechaCreacion]      DATETIME2(7)  NOT NULL,
        [CreadoPor]          NVARCHAR(MAX) NOT NULL,
        [FechaModificacion]  DATETIME2(7)  NULL,
        [ModificadoPor]      NVARCHAR(MAX) NULL,
        [ImagenUrl]          NVARCHAR(MAX) NULL,
        CONSTRAINT [PK_Libros] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END
GO

-- ----------------------------------------------------------------------------
-- Tabla: Prestamos
-- ----------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.Prestamos', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Prestamos] (
        [Id]                INT           IDENTITY(1,1) NOT NULL,
        [LibroId]           INT           NOT NULL,
        [UsuarioId]         INT           NOT NULL,
        [FechaPrestamo]     DATETIME2(7)  NOT NULL,
        [FechaLimite]       DATETIME2(7)  NOT NULL,
        [FechaCreacion]     DATETIME2(7)  NOT NULL,
        [CreadoPor]         NVARCHAR(MAX) NOT NULL,
        [FechaModificacion] DATETIME2(7)  NULL,
        [ModificadoPor]     NVARCHAR(MAX) NULL,
        [Estado]            BIT           NOT NULL,
        [EstadoPrestamo]    NVARCHAR(50)  NOT NULL,
        CONSTRAINT [PK_Prestamos] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END
GO

-- ----------------------------------------------------------------------------
-- Tabla: Devoluciones
-- ----------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.Devoluciones', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Devoluciones] (
        [Id]                INT           IDENTITY(1,1) NOT NULL,
        [PrestamoId]        INT           NOT NULL,
        [FechaDevolucion]   DATETIME2(7)  NOT NULL,
        [DevueltoATiempo]   BIT           NOT NULL,
        [Observaciones]     NVARCHAR(MAX) NOT NULL,
        [FechaCreacion]     DATETIME2(7)  NOT NULL,
        [CreadoPor]         NVARCHAR(MAX) NOT NULL,
        [FechaModificacion] DATETIME2(7)  NULL,
        [ModificadoPor]     NVARCHAR(MAX) NULL,
        [Estado]            BIT           NOT NULL,
        CONSTRAINT [PK_Devoluciones] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END
GO

-- ----------------------------------------------------------------------------
-- Tabla: Penalizaciones
-- ----------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.Penalizaciones', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Penalizaciones] (
        [Id]                INT            IDENTITY(1,1) NOT NULL,
        [UsuarioId]         INT            NOT NULL,
        [Motivo]            NVARCHAR(MAX)  NOT NULL,
        [Monto]             DECIMAL(18, 2) NOT NULL,
        [Pagada]            BIT            NOT NULL,
        [FechaCreacion]     DATETIME2(7)   NOT NULL,
        [CreadoPor]         NVARCHAR(MAX)  NOT NULL,
        [FechaModificacion] DATETIME2(7)   NULL,
        [ModificadoPor]     NVARCHAR(MAX)  NULL,
        [Estado]            BIT            NOT NULL,
        CONSTRAINT [PK_Penalizaciones] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END
GO

-- ----------------------------------------------------------------------------
-- Tabla: Notificaciones
-- ----------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.Notificaciones', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Notificaciones] (
        [Id]                INT           IDENTITY(1,1) NOT NULL,
        [UsuarioId]         INT           NOT NULL,
        [Mensaje]           NVARCHAR(MAX) NOT NULL,
        [FechaEnvio]        DATETIME2(7)  NOT NULL,
        [Leido]             BIT           NOT NULL,
        [FechaCreacion]     DATETIME2(7)  NOT NULL,
        [CreadoPor]         NVARCHAR(MAX) NOT NULL,
        [FechaModificacion] DATETIME2(7)  NULL,
        [ModificadoPor]     NVARCHAR(MAX) NULL,
        [Estado]            BIT           NOT NULL,
        CONSTRAINT [PK_Notificaciones] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END
GO

-- ----------------------------------------------------------------------------
-- Tabla: Auditorias
-- ----------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.Auditorias', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Auditorias] (
        [Id]                INT           IDENTITY(1,1) NOT NULL,
        [Accion]            NVARCHAR(MAX) NOT NULL,
        [Entidad]           NVARCHAR(MAX) NOT NULL,
        [EntidadId]         INT           NOT NULL,
        [Detalle]           NVARCHAR(MAX) NOT NULL,
        [RealizadoPor]      NVARCHAR(MAX) NOT NULL,
        [FechaAccion]       DATETIME2(7)  NOT NULL,
        [FechaCreacion]     DATETIME2(7)  NOT NULL,
        [CreadoPor]         NVARCHAR(MAX) NOT NULL,
        [FechaModificacion] DATETIME2(7)  NULL,
        [ModificadoPor]     NVARCHAR(MAX) NULL,
        [Estado]            BIT           NOT NULL,
        CONSTRAINT [PK_Auditorias] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END
GO

-- ----------------------------------------------------------------------------
-- Datos de prueba (usuarios con contraseña: BiblioTest123!)
-- ----------------------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM [dbo].[Usuarios] WHERE [Correo] = N'bibliotecario.test@sigebi.com')
BEGIN
    INSERT INTO [dbo].[Usuarios]
        ([Nombre], [Apellido], [Correo], [Telefono], [FechaCreacion], [CreadoPor], [Estado], [PasswordHash], [Rol])
    VALUES
        (N'Bibliotecario', N'Prueba', N'bibliotecario.test@sigebi.com', N'8095550001', GETDATE(), N'Seed', 1, N'$2a$11$1MKUA6ihspxbEaq.CI2Jmez.NdQ6V5AE6Y8iLsnYiK0bANgtR0CPO', N'Bibliotecario');
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[Usuarios] WHERE [Correo] = N'estudiante.test@sigebi.com')
BEGIN
    INSERT INTO [dbo].[Usuarios]
        ([Nombre], [Apellido], [Correo], [Telefono], [FechaCreacion], [CreadoPor], [Estado], [PasswordHash], [Rol])
    VALUES
        (N'Estudiante', N'Prueba', N'estudiante.test@sigebi.com', N'8095550002', GETDATE(), N'Seed', 1, N'$2a$11$1MKUA6ihspxbEaq.CI2Jmez.NdQ6V5AE6Y8iLsnYiK0bANgtR0CPO', N'Estudiante');
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[Usuarios] WHERE [Correo] = N'docente.test@sigebi.com')
BEGIN
    INSERT INTO [dbo].[Usuarios]
        ([Nombre], [Apellido], [Correo], [Telefono], [FechaCreacion], [CreadoPor], [Estado], [PasswordHash], [Rol])
    VALUES
        (N'Docente', N'Prueba', N'docente.test@sigebi.com', N'8095550003', GETDATE(), N'Seed', 1, N'$2a$11$1MKUA6ihspxbEaq.CI2Jmez.NdQ6V5AE6Y8iLsnYiK0bANgtR0CPO', N'Docente');
END
GO

-- ----------------------------------------------------------------------------
-- Libros iniciales de prueba
-- ----------------------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM [dbo].[Libros])
BEGIN
    INSERT INTO [dbo].[Libros]
        ([Titulo], [Autor], [ISBN], [Categoria], [CantidadTotal], [CantidadDisponible], [Estado], [FechaCreacion], [CreadoPor], [ImagenUrl])
    VALUES
        (N'Cien Años de Soledad', N'Gabriel García Márquez', N'978-3-16-148410-0', N'Novela', 5, 5, N'true', GETDATE(), N'Seed', NULL),
        (N'Don Quijote de la Mancha', N'Miguel de Cervantes', N'978-0-14-044909-9', N'Clásico', 4, 4, N'true', GETDATE(), N'Seed', NULL),
        (N'El Principito', N'Antoine de Saint-Exupéry', N'978-0-15-601219-5', N'Infantil', 6, 6, N'true', GETDATE(), N'Seed', NULL),
        (N'Clean Code', N'Robert C. Martin', N'978-0-13-235088-4', N'Tecnología', 3, 3, N'true', GETDATE(), N'Seed', NULL);
END
GO
