USE [SistemaContableDB];
GO

-- ========================================================
-- ÍNDICES NO AGRUPADOS (Optimizaciones)
-- ========================================================

-- Acelerar búsquedas por nombre y código de cuenta
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IX_Cuenta_Codigo' AND object_id = OBJECT_ID('dbo.Cuenta'))
    CREATE NONCLUSTERED INDEX IX_Cuenta_Codigo ON dbo.Cuenta(codigo_cuenta);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IX_Cuenta_Nombre' AND object_id = OBJECT_ID('dbo.Cuenta'))
    CREATE NONCLUSTERED INDEX IX_Cuenta_Nombre ON dbo.Cuenta(nombre_cuenta);
GO

-- Acelerar filtrado de asientos por fecha y periodo
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IX_Asiento_Fecha_Periodo' AND object_id = OBJECT_ID('dbo.AsientoContable'))
    CREATE NONCLUSTERED INDEX IX_Asiento_Fecha_Periodo ON dbo.AsientoContable(id_periodo, fecha);
GO

-- ========================================================
-- VISTAS (Consultas simplificadas para Reportes UI / PDF)
-- ========================================================

IF OBJECT_ID('dbo.vw_LibroDiario', 'V') IS NOT NULL DROP VIEW dbo.vw_LibroDiario;
GO
CREATE VIEW dbo.vw_LibroDiario AS
SELECT 
    A.id_asiento,
    A.fecha,
    A.descripcion,
    A.estado_a,
    A.TipoAsiento,
    D.id_detalle,
    C.codigo_cuenta,
    C.nombre_cuenta AS Cuenta,
    D.debe,
    D.haber,
    U.nombre AS UsuarioCarga,
    P.nombre AS NombrePeriodo,
    G.anio AS GestionAnio
FROM dbo.AsientoContable A
INNER JOIN dbo.DetalleAsiento D ON A.id_asiento = D.id_asiento
INNER JOIN dbo.Cuenta C ON D.id_cuenta = C.id_cuenta
INNER JOIN dbo.Usuario U ON A.id_usuario = U.id_usuario
INNER JOIN dbo.Periodo P ON A.id_periodo = P.id_periodo
INNER JOIN dbo.Gestion G ON P.id_gestion = G.id_gestion
WHERE A.estado_a != 'ANULADO'; -- Excluir asientos explícitamente anulados para libro diario
GO


IF OBJECT_ID('dbo.vw_LibroMayor', 'V') IS NOT NULL DROP VIEW dbo.vw_LibroMayor;
GO
CREATE VIEW dbo.vw_LibroMayor AS
SELECT 
    C.id_cuenta,
    C.codigo_cuenta,
    C.nombre_cuenta,
    A.fecha,
    A.id_asiento,
    A.descripcion,
    D.debe,
    D.haber,
    P.id_periodo,
    G.id_gestion,
    G.anio
FROM dbo.Cuenta C
INNER JOIN dbo.DetalleAsiento D ON C.id_cuenta = D.id_cuenta
INNER JOIN dbo.AsientoContable A ON D.id_asiento = A.id_asiento
INNER JOIN dbo.Periodo P ON A.id_periodo = P.id_periodo
INNER JOIN dbo.Gestion G ON P.id_gestion = G.id_gestion
WHERE A.estado_a = 'ACTIVO';
GO
