-- ============================================================================
-- SCRIPT: OpenPeriod.sql
-- Objetivo: Verificar y abrir los períodos cerrados para permitir registrar asientos.
-- ============================================================================

USE SistemaContableDB;
GO

PRINT '=== Estado actual de Períodos y Gestiones ===';

-- Ver estado actual de todos los periodos
SELECT 
    p.id_periodo,
    p.nombre,
    p.fecha_inicio,
    p.fecha_cierre,
    p.cerrado,
    g.anio AS anio_gestion,
    g.cerrado AS gestion_cerrada
FROM dbo.Periodo p
LEFT JOIN dbo.Gestion g ON p.id_gestion = g.id_gestion
ORDER BY p.fecha_inicio DESC;
GO

-- Abrir TODOS los períodos del año actual
PRINT '=== Abriendo períodos del año actual ===';
UPDATE dbo.Periodo 
SET cerrado = 0
WHERE cerrado = 1 
  AND YEAR(fecha_inicio) = YEAR(GETDATE());

PRINT CONCAT('Períodos abiertos: ', @@ROWCOUNT);
GO

-- Abrir también las gestiones cerradas del año actual
PRINT '=== Abriendo gestiones del año actual ===';
UPDATE dbo.Gestion 
SET cerrado = 0
WHERE cerrado = 1 
  AND anio = YEAR(GETDATE());

PRINT CONCAT('Gestiones abiertas: ', @@ROWCOUNT);
GO

-- Verificar el resultado final
PRINT '=== Estado final ===';
SELECT 
    p.id_periodo,
    p.nombre,
    p.fecha_inicio,
    p.fecha_cierre,
    CASE WHEN p.cerrado = 0 OR p.cerrado IS NULL THEN '✅ ABIERTO' ELSE '🔒 CERRADO' END AS estado_periodo,
    g.anio,
    CASE WHEN g.cerrado = 0 OR g.cerrado IS NULL THEN '✅ ABIERTO' ELSE '🔒 CERRADO' END AS estado_gestion
FROM dbo.Periodo p
LEFT JOIN dbo.Gestion g ON p.id_gestion = g.id_gestion
ORDER BY p.fecha_inicio DESC;
GO

PRINT '=== Script completado ===';
GO
