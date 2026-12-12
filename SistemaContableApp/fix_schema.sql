USE SistemaContableDB;
SET NOCOUNT ON;

PRINT '=== Actualizando tabla Usuario ===';
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Usuario') AND name = 'nombre_u')
    EXEC sp_rename 'dbo.Usuario.nombre_u','username','COLUMN';
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Usuario') AND name = 'correo')
    EXEC sp_rename 'dbo.Usuario.correo','email','COLUMN';
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Usuario') AND name = 'estado')
BEGIN
    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Usuario') AND name = 'activo')
        ALTER TABLE dbo.Usuario ADD activo BIT NOT NULL CONSTRAINT DF_Usuario_Activo DEFAULT (1);
END;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Usuario') AND name = 'nombre')
    ALTER TABLE dbo.Usuario ADD nombre VARCHAR(100) NULL;
GO
UPDATE dbo.Usuario
SET activo = CASE WHEN LOWER(ISNULL(estado,'')) IN ('activo','1','true','t','si','sí') THEN 1 ELSE 0 END
WHERE COL_LENGTH('dbo.Usuario','activo') IS NOT NULL;
GO

PRINT '=== Actualizando tabla Cuenta ===';
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Cuenta') AND name = 'codigo')
    EXEC sp_rename 'dbo.Cuenta.codigo','codigo_cuenta','COLUMN';
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Cuenta') AND name = 'nombre')
    EXEC sp_rename 'dbo.Cuenta.nombre','nombre_cuenta','COLUMN';
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Cuenta') AND name = 'tipo_cuenta')
    EXEC sp_rename 'dbo.Cuenta.tipo_cuenta','tipo','COLUMN';
GO

PRINT '=== Actualizando tabla Gestion ===';
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Gestion') AND name = 'fecha_fin')
    EXEC sp_rename 'dbo.Gestion.fecha_fin','fecha_cierre','COLUMN';
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Gestion') AND name = 'estado')
BEGIN
    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Gestion') AND name = 'cerrado')
        ALTER TABLE dbo.Gestion ADD cerrado BIT NOT NULL CONSTRAINT DF_Gestion_Cerrado DEFAULT (0);
END;
GO
UPDATE dbo.Gestion
SET cerrado = CASE WHEN LOWER(ISNULL(estado,'')) IN ('cerrado','1','true','t','si','sí') THEN 1 ELSE 0 END
WHERE COL_LENGTH('dbo.Gestion','cerrado') IS NOT NULL;
GO

PRINT '=== Actualizando tabla Periodo ===';
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Periodo') AND name = 'fecha_ini')
    EXEC sp_rename 'dbo.Periodo.fecha_ini','fecha_inicio','COLUMN';
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Periodo') AND name = 'fecha_fin')
    EXEC sp_rename 'dbo.Periodo.fecha_fin','fecha_cierre','COLUMN';
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Periodo') AND name = 'nombre_mes')
    EXEC sp_rename 'dbo.Periodo.nombre_mes','nombre','COLUMN';
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Periodo') AND name = 'estado')
BEGIN
    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Periodo') AND name = 'cerrado')
        ALTER TABLE dbo.Periodo ADD cerrado BIT NOT NULL CONSTRAINT DF_Periodo_Cerrado DEFAULT (0);
END;
GO
UPDATE dbo.Periodo
SET cerrado = CASE WHEN LOWER(ISNULL(estado,'')) IN ('cerrado','1','true','t','si','sí') THEN 1 ELSE 0 END
WHERE COL_LENGTH('dbo.Periodo','cerrado') IS NOT NULL;
GO

PRINT '=== Actualizando tabla AsientoContable ===';
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.AsientoContable') AND name = 'EstadoA')
    EXEC sp_rename 'dbo.AsientoContable.EstadoA','estado_a','COLUMN';
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.AsientoContable') AND name = 'Monto')
    ALTER TABLE dbo.AsientoContable ALTER COLUMN Monto DECIMAL(18,2) NOT NULL;
GO

PRINT '=== Actualizando tabla DetalleAsiento ===';
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.DetalleAsiento') AND name = 'debe')
    ALTER TABLE dbo.DetalleAsiento ALTER COLUMN debe DECIMAL(18,2) NOT NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.DetalleAsiento') AND name = 'haber')
    ALTER TABLE dbo.DetalleAsiento ALTER COLUMN haber DECIMAL(18,2) NOT NULL;
GO
