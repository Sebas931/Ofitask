-- ============================================================
-- TaskManagerDB - Script DML (Seed)
-- Datos iniciales de prueba
-- ============================================================

USE TaskManagerDB;
GO

IF NOT EXISTS (SELECT 1 FROM Tareas)
BEGIN
    INSERT INTO Tareas (Titulo, Descripcion, Estado, Prioridad, FechaCreacion, FechaEstimadaCierre, Responsable, Activa)
    VALUES
    ('Configurar entorno de desarrollo',
     'Instalar y configurar Docker, .NET 8 y Node.js en los equipos del equipo.',
     2, 2, DATEADD(DAY, -10, GETUTCDATE()), DATEADD(DAY, -8, GETUTCDATE()), 'Carlos Mendoza', 1),

    ('Diseñar modelo de base de datos',
     'Definir tablas, relaciones y restricciones del modelo de datos inicial.',
     2, 2, DATEADD(DAY, -8, GETUTCDATE()), DATEADD(DAY, -6, GETUTCDATE()), 'Ana Gómez', 1),

    ('Implementar API REST - CRUD de tareas',
     'Desarrollar los endpoints de creación, lectura, actualización y cambio de estado.',
     1, 2, DATEADD(DAY, -5, GETUTCDATE()), DATEADD(DAY, 2, GETUTCDATE()), 'Carlos Mendoza', 1),

    ('Crear componente listado de tareas en Angular',
     'Desarrollar el componente que muestra la tabla de tareas con filtros por estado.',
     1, 1, DATEADD(DAY, -3, GETUTCDATE()), DATEADD(DAY, 3, GETUTCDATE()), 'Laura Torres', 1),

    ('Implementar formulario de creación/edición',
     'Formulario reactivo con validaciones para crear y editar tareas.',
     0, 1, DATEADD(DAY, -1, GETUTCDATE()), DATEADD(DAY, 5, GETUTCDATE()), 'Laura Torres', 1),

    ('Configurar CORS en la API',
     'Habilitar CORS para permitir llamadas desde el frontend Angular en desarrollo.',
     2, 0, DATEADD(DAY, -4, GETUTCDATE()), DATEADD(DAY, -3, GETUTCDATE()), 'Carlos Mendoza', 1),

    ('Agregar Swagger a la API',
     'Integrar Swashbuckle para documentación interactiva de los endpoints.',
     1, 0, DATEADD(DAY, -2, GETUTCDATE()), DATEADD(DAY, 1, GETUTCDATE()), 'Carlos Mendoza', 1),

    ('Crear dashboard de métricas',
     'Desarrollar vista de resumen con conteo de tareas por estado y prioridad.',
     0, 1, GETUTCDATE(), DATEADD(DAY, 7, GETUTCDATE()), 'Ana Gómez', 1),

    ('Escribir README del proyecto',
     'Documentar instrucciones de ejecución, decisiones técnicas y uso de IA.',
     0, 0, GETUTCDATE(), DATEADD(DAY, 8, GETUTCDATE()), 'Ana Gómez', 1),

    ('Preparar demo funcional',
     'Grabar video de demostración de máximo 5 minutos mostrando el flujo completo.',
     0, 2, GETUTCDATE(), DATEADD(DAY, 9, GETUTCDATE()), 'Laura Torres', 1);
END
GO
