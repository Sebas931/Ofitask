-- ============================================================
-- TaskManagerDB - Vista y Stored Procedure de resumen
-- ============================================================

USE TaskManagerDB;
GO

-- ── Vista: resumen por estado y prioridad ────────────────────────
CREATE OR ALTER VIEW vw_TareaResumen AS
SELECT
    COUNT(*)                                                        AS TotalTareas,
    SUM(CASE WHEN Estado = 0 THEN 1 ELSE 0 END)                   AS Pendiente,
    SUM(CASE WHEN Estado = 1 THEN 1 ELSE 0 END)                   AS EnProgreso,
    SUM(CASE WHEN Estado = 2 THEN 1 ELSE 0 END)                   AS Completada,
    SUM(CASE WHEN Prioridad = 0 THEN 1 ELSE 0 END)                AS PrioridadBaja,
    SUM(CASE WHEN Prioridad = 1 THEN 1 ELSE 0 END)                AS PrioridadMedia,
    SUM(CASE WHEN Prioridad = 2 THEN 1 ELSE 0 END)                AS PrioridadAlta
FROM Tareas
WHERE Activa = 1;
GO

-- ── Stored Procedure: detalle del resumen ────────────────────────
CREATE OR ALTER PROCEDURE sp_ObtenerResumen
AS
BEGIN
    SET NOCOUNT ON;

    -- Totales generales
    SELECT COUNT(*) AS TotalTareas FROM Tareas WHERE Activa = 1;

    -- Agrupado por Estado
    SELECT
        CASE Estado
            WHEN 0 THEN 'Pendiente'
            WHEN 1 THEN 'EnProgreso'
            WHEN 2 THEN 'Completada'
        END AS Estado,
        COUNT(*) AS Total
    FROM Tareas
    WHERE Activa = 1
    GROUP BY Estado;

    -- Agrupado por Prioridad
    SELECT
        CASE Prioridad
            WHEN 0 THEN 'Baja'
            WHEN 1 THEN 'Media'
            WHEN 2 THEN 'Alta'
        END AS Prioridad,
        COUNT(*) AS Total
    FROM Tareas
    WHERE Activa = 1
    GROUP BY Prioridad;
END
GO

-- Verificación
SELECT * FROM vw_TareaResumen;
GO
