-- ============================================================
-- TaskManagerDB - Script DDL
-- Crea la base de datos y la tabla principal Tareas
-- ============================================================

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'TaskManagerDB')
BEGIN
    CREATE DATABASE TaskManagerDB;
END
GO

USE TaskManagerDB;
GO

-- Tabla: Tareas
-- Estado:   0=Pendiente | 1=EnProgreso | 2=Completada
-- Prioridad: 0=Baja     | 1=Media      | 2=Alta

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Tareas')
BEGIN
    CREATE TABLE Tareas (
        Id                   INT IDENTITY(1,1) PRIMARY KEY,
        Titulo               NVARCHAR(200)    NOT NULL,
        Descripcion          NVARCHAR(MAX)    NULL,
        Estado               INT              NOT NULL DEFAULT 0,
        Prioridad            INT              NOT NULL DEFAULT 1,
        FechaCreacion        DATETIME         NOT NULL DEFAULT GETUTCDATE(),
        FechaEstimadaCierre  DATETIME         NULL,
        Responsable          NVARCHAR(100)    NOT NULL,
        Activa               BIT              NOT NULL DEFAULT 1,

        CONSTRAINT CK_Tareas_Estado    CHECK (Estado    IN (0, 1, 2)),
        CONSTRAINT CK_Tareas_Prioridad CHECK (Prioridad IN (0, 1, 2))
    );
END
GO
