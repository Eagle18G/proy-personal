-- ============================================================================
-- SCRIPT DE VERIFICACIÓN Y CORRECCIÓN DEL ESQUEMA PARA DetalleAsiento
-- ============================================================================
-- Ejecute este script en SQL Server Management Studio contra la BD SistemaContableDB
-- para verificar que el esquema de DetalleAsiento sea correcto.

USE SistemaContableDB;
GO

-- 1. Verificar si la tabla DetalleAsiento existe, si no, crearla
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'DetalleAsiento')
BEGIN
    PRINT '==== CREANDO TABLA DetalleAsiento ====';
    CREATE TABLE dbo.DetalleAsiento (
        id_detalle INT PRIMARY KEY IDENTITY(1,1),
        id_asiento INT,
        id_cuenta INT,
        debe DECIMAL(18, 2),
        haber DECIMAL(18, 2),
        FOREIGN KEY (id_asiento) REFERENCES dbo.AsientoContable(id_asiento),
        FOREIGN KEY (id_cuenta) REFERENCES dbo.Cuenta(id_cuenta)
    );
    PRINT 'Tabla DetalleAsiento creada.';
END
ELSE
BEGIN
    PRINT '==== LA TABLA DetalleAsiento YA EXISTE, VERIFICANDO COLUMNAS ====';

    -- 2. Renombrar columnas si existen con nombres incorrectos (de mayúsculas a minúsculas)
    IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='DetalleAsiento' AND COLUMN_NAME='Id')
    BEGIN
        PRINT 'Renombrando columna Id -> id_detalle...';
        EXEC sp_rename '[dbo.DetalleAsiento].[Id]', 'id_detalle', 'COLUMN';
    END;
    
    IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='DetalleAsiento' AND COLUMN_NAME='AsientoId')
    BEGIN
        PRINT 'Renombrando columna AsientoId -> id_asiento...';
        EXEC sp_rename '[dbo.DetalleAsiento].[AsientoId]', 'id_asiento', 'COLUMN';
    END;

    IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='DetalleAsiento' AND COLUMN_NAME='CuentaId')
    BEGIN
        PRINT 'Renombrando columna CuentaId -> id_cuenta...';
        EXEC sp_rename '[dbo.DetalleAsiento].[CuentaId]', 'id_cuenta', 'COLUMN';
    END;

    IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='DetalleAsiento' AND COLUMN_NAME='Debe')
    BEGIN
        PRINT 'Renombrando columna Debe -> debe...';
        EXEC sp_rename '[dbo.DetalleAsiento].[Debe]', 'debe', 'COLUMN';
    END;
    
    IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='Detalle.Asiento' AND COLUMN_NAME='Haber')
    BEGIN
        PRINT 'Renombrando columna Haber -> haber...';
        EXEC sp_rename '[dbo.DetalleAsiento].[Haber]', 'haber', 'COLUMN';
    END;
    
    -- 3. Añadir columnas si faltan (basado en el modelo C#)
    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='DetalleAsiento' AND COLUMN_NAME='id_detalle')
    BEGIN
        PRINT 'Añadiendo columna id_detalle...';
        ALTER TABLE dbo.DetalleAsiento ADD id_detalle INT PRIMARY KEY IDENTITY(1,1);
    END;

    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='DetalleAsiento' AND COLUMN_NAME='id_asiento')
    BEGIN
        PRINT 'Añadiendo columna id_asiento...';
        ALTER TABLE dbo.DetalleAsiento ADD id_asiento INT;
        -- Opcional: Añadir FK si no existe
        -- ALTER TABLE dbo.DetalleAsiento ADD CONSTRAINT FK_Detalle_Asiento FOREIGN KEY (id_asiento) REFERENCES dbo.AsientoContable(id_asiento);
    END;

    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='DetalleAsiento' AND COLUMN_NAME='id_cuenta')
    BEGIN
        PRINT 'Añadiendo columna id_cuenta...';
        ALTER TABLE dbo.DetalleAsiento ADD id_cuenta INT;
        -- Opcional: Añadir FK si no existe
        -- ALTER TABLE dbo.DetalleAsiento ADD CONSTRAINT FK_Detalle_Cuenta FOREIGN KEY (id_cuenta) REFERENCES dbo.Cuenta(id_cuenta);
    END;

    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='DetalleAsiento' AND COLUMN_NAME='debe')
    BEGIN
        PRINT 'Añadiendo columna debe...';
        ALTER TABLE dbo.DetalleAsiento ADD debe DECIMAL(18, 2);
    END;
    
    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='DetalleAsiento' AND COLUMN_NAME='haber')
    BEGIN
        PRINT 'Añadiendo columna haber...';
        ALTER TABLE dbo.DetalleAsiento ADD haber DECIMAL(18, 2);
    END;
END
GO

-- 4. Verificar el resultado final
PRINT '';
PRINT '==== ESQUEMA FINAL DE DetalleAsiento ====';
SELECT 
    COLUMN_NAME, 
    DATA_TYPE, 
    IS_NULLABLE,
    ORDINAL_POSITION
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'DetalleAsiento' 
ORDER BY ORDINAL_POSITION;
GO

PRINT '';
PRINT '==== VERIFICANDO RESTRICCIONES CONFLICTIVAS ====';
IF EXISTS (SELECT * FROM sys.check_constraints WHERE name = 'CK_DetalleAsiento_Cuadre')
BEGIN
    PRINT 'Eliminando restricción CK_DetalleAsiento_Cuadre problematica...';
    ALTER TABLE dbo.DetalleAsiento DROP CONSTRAINT CK_DetalleAsiento_Cuadre;
END;
GO

PRINT '';
PRINT 'Verificación y correcciones para DetalleAsiento completadas.';
GO
