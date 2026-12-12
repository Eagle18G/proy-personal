-- =====================================================================================
-- Script: ResetAndSeedDatabase.sql
-- Descripcion: Limpia todos los registros y restablece los datos iniciales / semilla.
-- =====================================================================================

USE SistemaContableDB;
GO

PRINT 'Iniciando limpieza de base de datos y restauracion de datos iniciales...';

-- 1. Deshabilitar temporalmente restricciones y triggers para evitar bloqueos
EXEC sp_MSforeachtable "ALTER TABLE ? NOCHECK CONSTRAINT ALL";
GO

-- 2. Eliminar datos existentes
IF OBJECT_ID('DetalleAsiento', 'U') IS NOT NULL DELETE FROM DetalleAsiento;
IF OBJECT_ID('AsientoContable', 'U') IS NOT NULL DELETE FROM AsientoContable;
IF OBJECT_ID('BalanceApertura', 'U') IS NOT NULL DELETE FROM BalanceApertura;
IF OBJECT_ID('Periodo', 'U') IS NOT NULL DELETE FROM Periodo;
IF OBJECT_ID('Gestion', 'U') IS NOT NULL DELETE FROM Gestion;
IF OBJECT_ID('Cuenta', 'U') IS NOT NULL DELETE FROM Cuenta;
IF OBJECT_ID('Usuario', 'U') IS NOT NULL DELETE FROM Usuario;
GO

-- 3. Reiniciar correlativos IDENTITY a 0
IF OBJECT_ID('DetalleAsiento', 'U') IS NOT NULL DBCC CHECKIDENT ('DetalleAsiento', RESEED, 0);
IF OBJECT_ID('AsientoContable', 'U') IS NOT NULL DBCC CHECKIDENT ('AsientoContable', RESEED, 0);
IF OBJECT_ID('Periodo', 'U') IS NOT NULL DBCC CHECKIDENT ('Periodo', RESEED, 0);
IF OBJECT_ID('Gestion', 'U') IS NOT NULL DBCC CHECKIDENT ('Gestion', RESEED, 0);
IF OBJECT_ID('Cuenta', 'U') IS NOT NULL DBCC CHECKIDENT ('Cuenta', RESEED, 0);
IF OBJECT_ID('Usuario', 'U') IS NOT NULL DBCC CHECKIDENT ('Usuario', RESEED, 0);
GO

-- 4. Rehabilitar restricciones
EXEC sp_MSforeachtable "ALTER TABLE ? WITH CHECK CHECK CONSTRAINT ALL";
GO

-- 5. Poblar datos semilla iniciales
PRINT 'Insertando usuarios iniciales...';
INSERT INTO Usuario (nombre, clave, email, activo) 
VALUES ('admin', 'admin', 'admin@sistema.com', 1),
       ('test_auto', 'test', 'test@sistema.com', 1);

PRINT 'Insertando gestion del anio en curso...';
INSERT INTO Gestion (anio, fecha_inicio, fecha_cierre, cerrado) 
VALUES (YEAR(GETDATE()), DATEFROMPARTS(YEAR(GETDATE()), 1, 1), DATEFROMPARTS(YEAR(GETDATE()), 12, 31), 0);

PRINT 'Insertando periodo inicial...';
DECLARE @idGestion INT = (SELECT TOP 1 id_gestion FROM Gestion);
INSERT INTO Periodo (id_gestion, nombre, fecha_inicio, fecha_cierre, cerrado) 
VALUES (@idGestion, 'Periodo Inicial', DATEFROMPARTS(YEAR(GETDATE()), 1, 1), DATEFROMPARTS(YEAR(GETDATE()), 12, 31), 0);

PRINT 'Insertando catalogo de cuentas base...';
INSERT INTO Cuenta (codigo_cuenta, nombre_cuenta, tipo) 
VALUES 
('1000', 'Caja General', 'Activo'),
('1010', 'Banco Nacional', 'Activo'),
('2000', 'Cuentas por Pagar', 'Pasivo'),
('3000', 'Capital Social', 'Capital'),
('4000', 'Ingresos por Servicios', 'Ingreso'),
('5000', 'Gastos Operativos', 'Gasto');

PRINT '=== Limpieza y restauracion completada con exito ===';
GO
