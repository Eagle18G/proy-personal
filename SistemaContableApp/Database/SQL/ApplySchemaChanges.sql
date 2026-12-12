-- Script: ApplySchemaChanges.sql
-- Objetivo: Alinear el esquema de la BD con los modelos C# y el diagrama proporcionado.
-- RECOMENDACIÓN: Hacer backup de la base de datos antes de ejecutar este script.

USE SistemaContableDB;
GO

PRINT '=== START: ApplySchemaChanges ===';

-- 1) Normalizar columnas de AsientoContable (renombrar mayúsculas a minúsculas si existen)
-- Renombrar columnas en AsientoContable solo si el nombre actual existe y el nombre objetivo NO existe
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.AsientoContable') AND name = 'Estado_A')
BEGIN
    IF EXISTS (
        SELECT 1 FROM sys.foreign_key_columns fkc
        JOIN sys.columns c ON fkc.parent_object_id = c.object_id AND fkc.parent_column_id = c.column_id
        WHERE c.object_id = OBJECT_ID('dbo.AsientoContable') AND c.name = 'Estado_A'
    )
    BEGIN
        PRINT 'ADVERTENCIA: [AsientoContable].[Estado_A] participa en una FK. NO se renombrará automáticamente para evitar romper relaciones.';
    END
    ELSE IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.AsientoContable') AND name = 'estado_a')
    BEGIN
        PRINT 'Renombrando [AsientoContable].[Estado_A] -> [estado_a]';
        EXEC sp_rename 'dbo.AsientoContable.Estado_A', 'estado_a', 'COLUMN';
    END
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.AsientoContable') AND name = 'TipoAsiento')
BEGIN
    IF EXISTS (
        SELECT 1 FROM sys.foreign_key_columns fkc
        JOIN sys.columns c ON fkc.parent_object_id = c.object_id AND fkc.parent_column_id = c.column_id
        WHERE c.object_id = OBJECT_ID('dbo.AsientoContable') AND c.name = 'TipoAsiento'
    )
    BEGIN
        PRINT 'ADVERTENCIA: [AsientoContable].[TipoAsiento] participa en una FK. NO se renombrará automáticamente.';
    END
    ELSE IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.AsientoContable') AND name = 'tipoasiento')
    BEGIN
        PRINT 'Renombrando [AsientoContable].[TipoAsiento] -> [tipoasiento]';
        EXEC sp_rename 'dbo.AsientoContable.TipoAsiento', 'tipoasiento', 'COLUMN';
    END
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.AsientoContable') AND name = 'Monto')
BEGIN
    IF EXISTS (
        SELECT 1 FROM sys.foreign_key_columns fkc
        JOIN sys.columns c ON fkc.parent_object_id = c.object_id AND fkc.parent_column_id = c.column_id
        WHERE c.object_id = OBJECT_ID('dbo.AsientoContable') AND c.name = 'Monto'
    )
    BEGIN
        PRINT 'ADVERTENCIA: [AsientoContable].[Monto] participa en una FK. NO se renombrará automáticamente.';
    END
    ELSE IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.AsientoContable') AND name = 'monto')
    BEGIN
        PRINT 'Renombrando [AsientoContable].[Monto] -> [monto]';
        EXEC sp_rename 'dbo.AsientoContable.Monto', 'monto', 'COLUMN';
    END
END

-- 2) Periodo: crear/renombrar columnas hacia: fecha_inicio, fecha_cierre, cerrado (BIT), nombre
-- Renombrar si existen variantes antiguas
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='Periodo' AND COLUMN_NAME='fecha_ini')
BEGIN
    IF EXISTS (
        SELECT 1 FROM sys.foreign_key_columns fkc
        JOIN sys.columns c ON fkc.parent_object_id = c.object_id AND fkc.parent_column_id = c.column_id
        JOIN sys.tables t ON c.object_id = t.object_id
        WHERE t.name = 'Periodo' AND c.name = 'fecha_ini'
    )
    BEGIN
        PRINT 'ADVERTENCIA: [Periodo].[fecha_ini] participa en una FK. NO se renombrará automáticamente.';
    END
    ELSE
    BEGIN
        PRINT 'Renombrando [Periodo].[fecha_ini] -> [fecha_inicio]';
        EXEC sp_rename '[dbo.Periodo].[fecha_ini]', 'fecha_inicio', 'COLUMN';
    END
END

IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='Periodo' AND COLUMN_NAME='fecha_fin')
BEGIN
    IF EXISTS (
        SELECT 1 FROM sys.foreign_key_columns fkc
        JOIN sys.columns c ON fkc.parent_object_id = c.object_id AND fkc.parent_column_id = c.column_id
        JOIN sys.tables t ON c.object_id = t.object_id
        WHERE t.name = 'Periodo' AND c.name = 'fecha_fin'
    )
    BEGIN
        PRINT 'ADVERTENCIA: [Periodo].[fecha_fin] participa en una FK. NO se renombrará automáticamente.';
    END
    ELSE
    BEGIN
        PRINT 'Renombrando [Periodo].[fecha_fin] -> [fecha_cierre]';
        EXEC sp_rename '[dbo.Periodo].[fecha_fin]', 'fecha_cierre', 'COLUMN';
    END
END

-- Añadir columna cerrado (BIT) si no existe (no eliminamos la columna textual 'estado')
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='Periodo' AND COLUMN_NAME='cerrado')
BEGIN
    PRINT 'Añadiendo columna [Periodo].[cerrado] BIT NULL';
    ALTER TABLE dbo.Periodo ADD cerrado BIT NULL;
    -- Intento seguro de mapear valores de 'estado' a 'cerrado' cuando es posible
    IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='Periodo' AND COLUMN_NAME='estado')
    BEGIN
        PRINT 'Intentando mapear [Periodo].[estado] -> [Periodo].[cerrado] (dynamic SQL)';
        DECLARE @sqlPeriodo NVARCHAR(MAX) = N'
            UPDATE dbo.Periodo
            SET cerrado = CASE
                WHEN LOWER(ISNULL(estado,'')) IN (''cerrado'',''c'',''1'',''true'') THEN 1
                WHEN LOWER(ISNULL(estado,'')) IN (''abierto'',''a'',''0'',''false'') THEN 0
                ELSE NULL END
            WHERE estado IS NOT NULL;';
        EXEC sp_executesql @sqlPeriodo;
    END
END

-- Añadir columna nombre si no existe
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='Periodo' AND COLUMN_NAME='nombre')
BEGIN
    PRINT 'Añadiendo columna [Periodo].[nombre] NVARCHAR(200) NULL';
    ALTER TABLE dbo.Periodo ADD nombre NVARCHAR(200) NULL;
END

-- 3) Gestion: renombrar fecha_fin -> fecha_cierre y añadir cerrado (BIT)
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='Gestion' AND COLUMN_NAME='fecha_fin')
BEGIN
    IF EXISTS (
        SELECT 1 FROM sys.foreign_key_columns fkc
        JOIN sys.columns c ON fkc.parent_object_id = c.object_id AND fkc.parent_column_id = c.column_id
        JOIN sys.tables t ON c.object_id = t.object_id
        WHERE t.name = 'Gestion' AND c.name = 'fecha_fin'
    )
    BEGIN
        PRINT 'ADVERTENCIA: [Gestion].[fecha_fin] participa en una FK. NO se renombrará automáticamente.';
    END
    ELSE
    BEGIN
        PRINT 'Renombrando [Gestion].[fecha_fin] -> [fecha_cierre]';
        EXEC sp_rename '[dbo.Gestion].[fecha_fin]', 'fecha_cierre', 'COLUMN';
    END
END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='Gestion' AND COLUMN_NAME='cerrado')
BEGIN
    PRINT 'Añadiendo columna [Gestion].[cerrado] BIT NULL';
    ALTER TABLE dbo.Gestion ADD cerrado BIT NULL;
    IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='Gestion' AND COLUMN_NAME='estado')
    BEGIN
        PRINT 'Intentando mapear [Gestion].[estado] -> [Gestion].[cerrado] (dynamic SQL)';
        DECLARE @sqlGestion NVARCHAR(MAX) = N'
            UPDATE dbo.Gestion
            SET cerrado = CASE
                WHEN LOWER(ISNULL(estado,'')) IN (''cerrado'',''c'',''1'',''true'') THEN 1
                WHEN LOWER(ISNULL(estado,'')) IN (''abierto'',''a'',''0'',''false'') THEN 0
                ELSE NULL END
            WHERE estado IS NOT NULL;';
        EXEC sp_executesql @sqlGestion;
    END
END

-- 4) Cuenta: añadir columnas opcionales esperadas por la app si faltan (tipoMovimiento, Nivel, id_cuenta_padre)
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='Cuenta' AND COLUMN_NAME='tipoMovimiento')
BEGIN
    PRINT 'Añadiendo [Cuenta].[tipoMovimiento] NVARCHAR(100) NULL';
    ALTER TABLE dbo.Cuenta ADD tipoMovimiento NVARCHAR(100) NULL;
END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='Cuenta' AND COLUMN_NAME='Nivel')
BEGIN
    PRINT 'Añadiendo [Cuenta].[Nivel] INT NULL';
    ALTER TABLE dbo.Cuenta ADD Nivel INT NULL;
END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='Cuenta' AND COLUMN_NAME='id_cuenta_padre')
BEGIN
    PRINT 'Añadiendo [Cuenta].[id_cuenta_padre] INT NULL';
    ALTER TABLE dbo.Cuenta ADD id_cuenta_padre INT NULL;
END

-- 5) BalanceApertura: crear tabla si no existe (según diagrama: id_balance, id_periodo, id_cuenta, debe, haber)
    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME='BalanceApertura')
    BEGIN
    PRINT 'Creando tabla [BalanceApertura]';
    CREATE TABLE dbo.BalanceApertura (
        id_balance INT IDENTITY(1,1) PRIMARY KEY,
        id_periodo INT NULL,
        id_cuenta INT NULL,
        debe DECIMAL(18,2) NULL,
        haber DECIMAL(18,2) NULL
    );
    -- Añadir FK si las tablas referenciadas y columnas existen
    IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='Periodo' AND COLUMN_NAME='id_periodo')
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS rc JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS tc ON rc.CONSTRAINT_NAME = tc.CONSTRAINT_NAME WHERE tc.TABLE_NAME = 'BalanceApertura' AND rc.CONSTRAINT_NAME = 'FK_BalanceApertura_Periodo')
        BEGIN
            BEGIN TRY
                ALTER TABLE dbo.BalanceApertura ADD CONSTRAINT FK_BalanceApertura_Periodo FOREIGN KEY (id_periodo) REFERENCES dbo.Periodo(id_periodo);
            END TRY
            BEGIN CATCH
                PRINT 'No se pudo crear FK_BalanceApertura_Periodo (revisar manifiestos).';
            END CATCH
        END
    END
    IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='Cuenta' AND COLUMN_NAME='id_cuenta')
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS rc JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS tc ON rc.CONSTRAINT_NAME = tc.CONSTRAINT_NAME WHERE tc.TABLE_NAME = 'BalanceApertura' AND rc.CONSTRAINT_NAME = 'FK_BalanceApertura_Cuenta')
        BEGIN
            BEGIN TRY
                ALTER TABLE dbo.BalanceApertura ADD CONSTRAINT FK_BalanceApertura_Cuenta FOREIGN KEY (id_cuenta) REFERENCES dbo.Cuenta(id_cuenta);
            END TRY
            BEGIN CATCH
                PRINT 'No se pudo crear FK_BalanceApertura_Cuenta (revisar manifiestos).';
            END CATCH
        END
    END
END

-- 6) DetalleAsiento: comprobar columnas mínimas y crearlas si faltan
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='DetalleAsiento' AND COLUMN_NAME='id_detalle')
BEGIN
    PRINT 'ATENCIÓN: Tabla DetalleAsiento no contiene columna id_detalle esperada. Revise manualmente.';
END

-- 7) Vistas LibroDiario / LibroMayor: NOTE (no modificamos vistas automáticamente)
PRINT 'NOTE: Verifique que las vistas LibroDiario y LibroMayor devuelvan columnas con nombres esperados por los modelos (Id, Fecha, AsientoId, Cuenta, Descripcion, Debe, Haber, etc.).';

PRINT '=== END: ApplySchemaChanges ===';
GO
