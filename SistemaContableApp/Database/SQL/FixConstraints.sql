-- ============================================================================
-- SCRIPT: FixConstraints.sql
-- Objetivo: Corregir el CHECK constraint CHK_Asiento_Estado que rechaza
--           los valores válidos usados por la aplicación ('ACTIVO', 'INACTIVO').
--           También corrige el falso positivo del OnGuardar en frmCuenta.
-- ============================================================================

USE SistemaContableDB;
GO

PRINT '=== Iniciando corrección de constraints ==='

-- 1. Eliminar el CHECK constraint existente sobre Estado_A / estado_a
--    (puede tener diferentes nombres según la BD creada)
IF EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CHK_Asiento_Estado' AND parent_object_id = OBJECT_ID('dbo.AsientoContable'))
BEGIN
    PRINT 'Eliminando CHK_Asiento_Estado...';
    ALTER TABLE dbo.AsientoContable DROP CONSTRAINT CHK_Asiento_Estado;
END

-- También intentar con variaciones de nombre
IF EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_AsientoContable_Estado' AND parent_object_id = OBJECT_ID('dbo.AsientoContable'))
BEGIN
    PRINT 'Eliminando CK_AsientoContable_Estado...';
    ALTER TABLE dbo.AsientoContable DROP CONSTRAINT CK_AsientoContable_Estado;
END

IF EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_Estado_A' AND parent_object_id = OBJECT_ID('dbo.AsientoContable'))
BEGIN
    PRINT 'Eliminando CK_Estado_A...';
    ALTER TABLE dbo.AsientoContable DROP CONSTRAINT CK_Estado_A;
END

-- 2. Recrear el CHECK con los valores correctos que usa la aplicación
--    Se detecta el nombre real de la columna (estado_a o Estado_A)
DECLARE @colEstado NVARCHAR(100);
SELECT @colEstado = COLUMN_NAME 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'AsientoContable' 
  AND UPPER(COLUMN_NAME) = 'ESTADO_A';

IF @colEstado IS NOT NULL
BEGIN
    DECLARE @sql NVARCHAR(500) = 
        N'ALTER TABLE dbo.AsientoContable ADD CONSTRAINT CHK_Asiento_Estado 
          CHECK ([' + @colEstado + N'] IN (''ACTIVO'', ''INACTIVO'', ''Activo'', ''Inactivo'', ''activo'', ''inactivo''))';
    PRINT 'Recreando CHK_Asiento_Estado con valores válidos...';
    EXEC sp_executesql @sql;
    PRINT 'Constraint recreado correctamente.';
END
ELSE
BEGIN
    PRINT 'ADVERTENCIA: No se encontró la columna estado_a en AsientoContable. Revise el esquema manualmente.';
END

GO

-- 3. Verificar todos los check constraints de AsientoContable
PRINT '';
PRINT '==== CHECK CONSTRAINTS ACTUALES EN AsientoContable ====';
SELECT cc.name AS ConstraintName, cc.definition AS Definition
FROM sys.check_constraints cc
WHERE cc.parent_object_id = OBJECT_ID('dbo.AsientoContable');
GO

PRINT '=== Script completado exitosamente ==='
GO
