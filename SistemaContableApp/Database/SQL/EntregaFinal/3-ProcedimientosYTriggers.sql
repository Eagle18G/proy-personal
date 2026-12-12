USE SistemaContableDB;
GO

-- =====================================================================================
-- 3. PROCEDIMIENTOS ALMACENADOS Y TRIGGERS (LÓGICA T-SQL)
-- =====================================================================================

-- ----------------------------------------------------
-- A. PROCEDIMIENTOS ALMACENADOS (SPs)
-- ----------------------------------------------------

-- SP para Aperturar un Nuevo Asiento Contable
IF OBJECT_ID('sp_InsertarAsiento', 'P') IS NOT NULL DROP PROCEDURE sp_InsertarAsiento;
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
    
    INSERT INTO AsientoContable (fecha, descripcion, Estado_A, TipoAsiento, Monto, id_periodo, id_usuario)
    VALUES (@fecha, @descripcion, 'ABIERTO', @tipoAsiento, 0, @id_periodo, @id_usuario);
    
    SET @id_generado = SCOPE_IDENTITY();
END
GO

-- SP para Insertar Detalle al Asiento
IF OBJECT_ID('sp_InsertarDetalleAsiento', 'P') IS NOT NULL DROP PROCEDURE sp_InsertarDetalleAsiento;
GO
CREATE PROCEDURE sp_InsertarDetalleAsiento
    @debe MONEY,
    @haber MONEY,
    @id_asiento INT,
    @id_cuenta INT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Validar que el asiento esté abierto
    DECLARE @estado VARCHAR(20);
    SELECT @estado = Estado_A FROM AsientoContable WHERE id_asiento = @id_asiento;
    
    IF @estado != 'ABIERTO'
    BEGIN
        RAISERROR('No se pueden agregar detalles a un asiento que no esté ABIERTO.', 16, 1);
        RETURN;
    END

    INSERT INTO DetalleAsiento (debe, haber, id_asiento, id_cuenta)
    VALUES (@debe, @haber, @id_asiento, @id_cuenta);
END
GO

-- SP para Cerrar Asiento (Validar Partida Doble)
IF OBJECT_ID('sp_CerrarAsiento', 'P') IS NOT NULL DROP PROCEDURE sp_CerrarAsiento;
GO
CREATE PROCEDURE sp_CerrarAsiento
    @id_asiento INT
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @TotalDebe MONEY;
    DECLARE @TotalHaber MONEY;
    
    SELECT 
        @TotalDebe = SUM(debe), 
        @TotalHaber = SUM(haber) 
    FROM DetalleAsiento 
    WHERE id_asiento = @id_asiento;

    -- Regla de Negocio: Partida Doble
    IF ISNULL(@TotalDebe, 0) != ISNULL(@TotalHaber, 0)
    BEGIN
        RAISERROR('ERROR DE PARTIDA DOBLE: El asiendo no cuadra. El Debe y el Haber no son iguales.', 16, 1);
        RETURN;
    END

    -- Si pasa la validación, cerrar el asiento
    UPDATE AsientoContable
    SET Estado_A = 'CERRADO'
    WHERE id_asiento = @id_asiento;
END
GO

-- ----------------------------------------------------
-- B. TRIGGERS (DESENCADENADORES)
-- ----------------------------------------------------

-- Trigger: Cuando se inserta, actualiza o borra un detalle, se recalcula el Monto del Asiento
IF OBJECT_ID('trg_ActualizarMontoAsiento', 'TR') IS NOT NULL DROP TRIGGER trg_ActualizarMontoAsiento;
GO
CREATE TRIGGER trg_ActualizarMontoAsiento
ON DetalleAsiento
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @id_asiento INT;

    -- Obtener el id_asiento afectado (ya sea de inserted o deleted)
    IF EXISTS (SELECT * FROM inserted)
    BEGIN
        SELECT TOP 1 @id_asiento = id_asiento FROM inserted;
    END
    ELSE
    BEGIN
        SELECT TOP 1 @id_asiento = id_asiento FROM deleted;
    END

    -- Declarar variable para el total (se suma solo el DEBE por regla contable básica para el monto del asiento)
    DECLARE @NuevoMonto MONEY;
    SELECT @NuevoMonto = ISNULL(SUM(debe), 0) FROM DetalleAsiento WHERE id_asiento = @id_asiento;

    -- Actualizar el Asiento Contable
    UPDATE AsientoContable
    SET Monto = @NuevoMonto
    WHERE id_asiento = @id_asiento;
END
GO

-- Trigger: Proteger Periodos Cerrados
IF OBJECT_ID('trg_ProtegerPeriodoCerrado', 'TR') IS NOT NULL DROP TRIGGER trg_ProtegerPeriodoCerrado;
GO
CREATE TRIGGER trg_ProtegerPeriodoCerrado
ON AsientoContable
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    
    IF EXISTS (
        SELECT 1 
        FROM inserted i
        INNER JOIN Periodo p ON i.id_periodo = p.id_periodo
        WHERE p.cerrado = 1
    )
    BEGIN
        RAISERROR('REGISTRO RECHAZADO: No se pueden registrar ni modificar asientos en un período contable CERRADO.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
END
GO
