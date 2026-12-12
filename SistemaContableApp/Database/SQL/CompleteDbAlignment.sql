USE SistemaContableDB;
SET NOCOUNT ON;

-- ===== Alinear tablas y columnas principales =====
IF COL_LENGTH('dbo.Usuario','nombre_u') IS NOT NULL
    EXEC sp_rename 'dbo.Usuario.nombre_u','username','COLUMN';
IF COL_LENGTH('dbo.Usuario','correo') IS NOT NULL
    EXEC sp_rename 'dbo.Usuario.correo','email','COLUMN';

IF COL_LENGTH('dbo.Usuario','telefono') IS NOT NULL
    ALTER TABLE dbo.Usuario DROP COLUMN telefono;
IF COL_LENGTH('dbo.Usuario','rol') IS NOT NULL
    ALTER TABLE dbo.Usuario DROP COLUMN rol;
IF COL_LENGTH('dbo.Usuario','estado') IS NOT NULL
BEGIN
    DECLARE @dfNameUsuario nvarchar(128);
    SELECT @dfNameUsuario = QUOTENAME(d.name)
    FROM sys.default_constraints d
    JOIN sys.columns c ON d.parent_object_id = c.object_id AND d.parent_column_id = c.column_id
    WHERE OBJECT_NAME(c.object_id) = 'Usuario' AND c.name = 'estado';
    IF @dfNameUsuario IS NOT NULL
        EXEC('ALTER TABLE dbo.Usuario DROP CONSTRAINT ' + @dfNameUsuario);
    ALTER TABLE dbo.Usuario DROP COLUMN estado;
END;

IF COL_LENGTH('dbo.Usuario','nombre') IS NULL
    ALTER TABLE dbo.Usuario ADD nombre VARCHAR(100) NULL;
IF COL_LENGTH('dbo.Usuario','username') IS NULL
    ALTER TABLE dbo.Usuario ADD username VARCHAR(100) NOT NULL DEFAULT ('');
IF COL_LENGTH('dbo.Usuario','email') IS NULL
    ALTER TABLE dbo.Usuario ADD email VARCHAR(100) NULL;
IF COL_LENGTH('dbo.Usuario','activo') IS NULL
    ALTER TABLE dbo.Usuario ADD activo BIT NOT NULL DEFAULT (1);

-- Asegurar tipos de datos de Usuario visibles
IF COL_LENGTH('dbo.Usuario','nombre') IS NOT NULL
    EXEC('ALTER TABLE dbo.Usuario ALTER COLUMN nombre VARCHAR(100) NULL');
IF COL_LENGTH('dbo.Usuario','email') IS NOT NULL
    EXEC('ALTER TABLE dbo.Usuario ALTER COLUMN email VARCHAR(100) NULL');

-- Normalizar Gestión y Periodo
IF COL_LENGTH('dbo.Gestion','estado') IS NOT NULL
BEGIN
    DECLARE @dfNameGestion nvarchar(128);
    SELECT @dfNameGestion = QUOTENAME(d.name)
    FROM sys.default_constraints d
    JOIN sys.columns c ON d.parent_object_id = c.object_id AND d.parent_column_id = c.column_id
    WHERE OBJECT_NAME(c.object_id) = 'Gestion' AND c.name = 'estado';
    IF @dfNameGestion IS NOT NULL
        EXEC('ALTER TABLE dbo.Gestion DROP CONSTRAINT ' + @dfNameGestion);
    ALTER TABLE dbo.Gestion DROP COLUMN estado;
END;
IF COL_LENGTH('dbo.Periodo','estado') IS NOT NULL
BEGIN
    DECLARE @dfNamePeriodo nvarchar(128);
    SELECT @dfNamePeriodo = QUOTENAME(d.name)
    FROM sys.default_constraints d
    JOIN sys.columns c ON d.parent_object_id = c.object_id AND d.parent_column_id = c.column_id
    WHERE OBJECT_NAME(c.object_id) = 'Periodo' AND c.name = 'estado';
    IF @dfNamePeriodo IS NOT NULL
        EXEC('ALTER TABLE dbo.Periodo DROP CONSTRAINT ' + @dfNamePeriodo);
    ALTER TABLE dbo.Periodo DROP COLUMN estado;
END;

-- Alinear AsientoContable
IF COL_LENGTH('dbo.AsientoContable','EstadoA') IS NOT NULL
    EXEC sp_rename 'dbo.AsientoContable.EstadoA','estado_a','COLUMN';

IF COL_LENGTH('dbo.AsientoContable','descripcion') IS NOT NULL
    EXEC('ALTER TABLE dbo.AsientoContable ALTER COLUMN descripcion VARCHAR(255) NULL');
IF COL_LENGTH('dbo.AsientoContable','fecha') IS NOT NULL
    EXEC('ALTER TABLE dbo.AsientoContable ALTER COLUMN fecha SMALLDATETIME NOT NULL');
IF COL_LENGTH('dbo.AsientoContable','Monto') IS NOT NULL
    EXEC('ALTER TABLE dbo.AsientoContable ALTER COLUMN Monto DECIMAL(18,2) NOT NULL');
IF COL_LENGTH('dbo.AsientoContable','estado_a') IS NOT NULL
BEGIN
    UPDATE dbo.AsientoContable SET estado_a = 'ACTIVO' WHERE estado_a IS NULL;
    EXEC('ALTER TABLE dbo.AsientoContable ALTER COLUMN estado_a VARCHAR(20) NOT NULL');
END;

-- Alinear DetalleAsiento
IF COL_LENGTH('dbo.DetalleAsiento','debe') IS NOT NULL
    EXEC('ALTER TABLE dbo.DetalleAsiento ALTER COLUMN debe DECIMAL(18,2) NOT NULL');
IF COL_LENGTH('dbo.DetalleAsiento','haber') IS NOT NULL
    EXEC('ALTER TABLE dbo.DetalleAsiento ALTER COLUMN haber DECIMAL(18,2) NOT NULL');

-- ===== BalanceApertura =====
IF OBJECT_ID('dbo.BalanceApertura','U') IS NULL
BEGIN
    CREATE TABLE dbo.BalanceApertura (
        id_balance INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        id_periodo INT NOT NULL,
        id_cuenta INT NOT NULL,
        debe DECIMAL(18,2) NOT NULL DEFAULT (0),
        haber DECIMAL(18,2) NOT NULL DEFAULT (0)
    );
    ALTER TABLE dbo.BalanceApertura ADD CONSTRAINT FK_BalanceApertura_Periodo FOREIGN KEY (id_periodo) REFERENCES dbo.Periodo(id_periodo);
    ALTER TABLE dbo.BalanceApertura ADD CONSTRAINT FK_BalanceApertura_Cuenta FOREIGN KEY (id_cuenta) REFERENCES dbo.Cuenta(id_cuenta);
END;

-- ===== Vistas contables =====
IF OBJECT_ID('dbo.LibroDiario','V') IS NOT NULL
    DROP VIEW dbo.LibroDiario;
GO
CREATE VIEW dbo.LibroDiario AS
SELECT 
    A.id_asiento AS Id,
    A.fecha AS Fecha,
    A.id_asiento AS AsientoId,
    C.codigo_cuenta + ' - ' + C.nombre_cuenta AS Cuenta,
    A.descripcion AS Descripcion,
    D.debe AS Debe,
    D.haber AS Haber,
    U.nombre AS Usuario,
    P.nombre AS NombrePeriodo,
    G.anio AS GestionAnio
FROM dbo.AsientoContable A
INNER JOIN dbo.DetalleAsiento D ON A.id_asiento = D.id_asiento
INNER JOIN dbo.Cuenta C ON D.id_cuenta = C.id_cuenta
LEFT JOIN dbo.Usuario U ON A.id_usuario = U.id_usuario
LEFT JOIN dbo.Periodo P ON A.id_periodo = P.id_periodo
LEFT JOIN dbo.Gestion G ON P.id_gestion = G.id_gestion
WHERE A.estado_a != 'ANULADO';
GO

IF OBJECT_ID('dbo.LibroMayor','V') IS NOT NULL
    DROP VIEW dbo.LibroMayor;
GO
CREATE VIEW dbo.LibroMayor AS
SELECT 
    C.id_cuenta AS Id,
    C.id_cuenta AS CuentaId,
    C.nombre_cuenta AS CuentaNombre,
    C.codigo_cuenta AS CodigoCuenta,
    A.fecha AS Fecha,
    A.id_asiento AS AsientoId,
    A.descripcion AS Descripcion,
    D.debe AS Debe,
    D.haber AS Haber,
    P.id_periodo AS PeriodoId,
    G.id_gestion AS GestionId,
    G.anio AS GestionAnio
FROM dbo.Cuenta C
INNER JOIN dbo.DetalleAsiento D ON C.id_cuenta = D.id_cuenta
INNER JOIN dbo.AsientoContable A ON D.id_asiento = A.id_asiento
INNER JOIN dbo.Periodo P ON A.id_periodo = P.id_periodo
INNER JOIN dbo.Gestion G ON P.id_gestion = G.id_gestion
WHERE A.estado_a = 'ACTIVO';
GO

-- ===== Procedimientos almacenados =====
IF OBJECT_ID('sp_InsertarAsiento','P') IS NOT NULL
    DROP PROCEDURE sp_InsertarAsiento;
GO
CREATE PROCEDURE sp_InsertarAsiento
    @fecha SMALLDATETIME,
    @descripcion VARCHAR(255),
    @tipoAsiento VARCHAR(20),
    @id_periodo INT,
    @id_usuario INT,
    @id_generado INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.AsientoContable (fecha, descripcion, estado_a, TipoAsiento, Monto, id_periodo, id_usuario)
    VALUES (@fecha, @descripcion, 'ABIERTO', @tipoAsiento, 0, @id_periodo, @id_usuario);
    SET @id_generado = SCOPE_IDENTITY();
END;
GO

IF OBJECT_ID('sp_InsertarDetalleAsiento','P') IS NOT NULL
    DROP PROCEDURE sp_InsertarDetalleAsiento;
GO
CREATE PROCEDURE sp_InsertarDetalleAsiento
    @debe DECIMAL(18,2),
    @haber DECIMAL(18,2),
    @id_asiento INT,
    @id_cuenta INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @estado VARCHAR(20);
    SELECT @estado = estado_a FROM dbo.AsientoContable WHERE id_asiento = @id_asiento;
    IF @estado != 'ABIERTO'
    BEGIN
        RAISERROR('No se pueden agregar detalles a un asiento que no esté ABIERTO.', 16, 1);
        RETURN;
    END;
    INSERT INTO dbo.DetalleAsiento (debe, haber, id_asiento, id_cuenta)
    VALUES (@debe, @haber, @id_asiento, @id_cuenta);
END;
GO

IF OBJECT_ID('sp_CerrarAsiento','P') IS NOT NULL
    DROP PROCEDURE sp_CerrarAsiento;
GO
CREATE PROCEDURE sp_CerrarAsiento
    @id_asiento INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @TotalDebe DECIMAL(18,2);
    DECLARE @TotalHaber DECIMAL(18,2);
    SELECT @TotalDebe = SUM(debe), @TotalHaber = SUM(haber)
    FROM dbo.DetalleAsiento
    WHERE id_asiento = @id_asiento;
    IF ISNULL(@TotalDebe, 0) != ISNULL(@TotalHaber, 0)
    BEGIN
        RAISERROR('ERROR DE PARTIDA DOBLE: El asiento no cuadra. Debe y Haber no son iguales.', 16, 1);
        RETURN;
    END;
    UPDATE dbo.AsientoContable
    SET estado_a = 'CERRADO'
    WHERE id_asiento = @id_asiento;
END;
GO

-- ===== Triggers =====
IF OBJECT_ID('trg_ActualizarMontoAsiento','TR') IS NOT NULL
    DROP TRIGGER trg_ActualizarMontoAsiento;
GO
CREATE TRIGGER trg_ActualizarMontoAsiento
ON dbo.DetalleAsiento
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @id_asiento INT;
    SELECT TOP 1 @id_asiento = COALESCE(i.id_asiento, d.id_asiento)
    FROM inserted i
    FULL OUTER JOIN deleted d ON i.id_detalle = d.id_detalle;
    IF @id_asiento IS NULL
        RETURN;
    DECLARE @NuevoMonto DECIMAL(18,2);
    SELECT @NuevoMonto = ISNULL(SUM(debe), 0) FROM dbo.DetalleAsiento WHERE id_asiento = @id_asiento;
    UPDATE dbo.AsientoContable
    SET Monto = @NuevoMonto
    WHERE id_asiento = @id_asiento;
END;
GO

IF OBJECT_ID('trg_ProtegerPeriodoCerrado','TR') IS NOT NULL
    DROP TRIGGER trg_ProtegerPeriodoCerrado;
GO
CREATE TRIGGER trg_ProtegerPeriodoCerrado
ON dbo.AsientoContable
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN dbo.Periodo p ON i.id_periodo = p.id_periodo
        WHERE p.cerrado = 1
    )
    BEGIN
        RAISERROR('REGISTRO RECHAZADO: No se pueden registrar ni modificar asientos en un periodo cerrado.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

-- ===== Índices =====
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IX_Cuenta_Codigo' AND object_id = OBJECT_ID('dbo.Cuenta'))
    CREATE NONCLUSTERED INDEX IX_Cuenta_Codigo ON dbo.Cuenta(codigo_cuenta);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IX_Cuenta_Nombre' AND object_id = OBJECT_ID('dbo.Cuenta'))
    CREATE NONCLUSTERED INDEX IX_Cuenta_Nombre ON dbo.Cuenta(nombre_cuenta);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IX_Asiento_Fecha_Periodo' AND object_id = OBJECT_ID('dbo.AsientoContable'))
    CREATE NONCLUSTERED INDEX IX_Asiento_Fecha_Periodo ON dbo.AsientoContable(id_periodo, fecha);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IX_Asiento_Fecha' AND object_id = OBJECT_ID('dbo.AsientoContable'))
    CREATE NONCLUSTERED INDEX IX_Asiento_Fecha ON dbo.AsientoContable(fecha);
GO
