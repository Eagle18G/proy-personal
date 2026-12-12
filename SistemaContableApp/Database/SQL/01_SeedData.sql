-- Script: 01_SeedData.sql
-- Objetivo: Poblar la BD recién creada con un usuario administrador y catálogos base para evitar bloqueos.

USE SistemaContableDB;
GO

-- 1. Insertar Usuario 'admin' por defecto
IF NOT EXISTS (SELECT 1 FROM Usuario)
BEGIN
    PRINT 'Insertando usuario administrador por defecto...';
    INSERT INTO Usuario (nombre, clave, email, activo) 
    VALUES ('admin', 'admin', 'admin@sistema.com', 1),
           ('test_auto', 'test', 'test@sistema.com', 1);
END

-- 2. Insertar Gestión del año en curso
IF NOT EXISTS (SELECT 1 FROM Gestion)
BEGIN
    PRINT 'Insertando Gestiones Básicas...';
    INSERT INTO Gestion (anio, fecha_inicio, fecha_cierre, cerrado) 
    VALUES (YEAR(GETDATE()), DATEFROMPARTS(YEAR(GETDATE()), 1, 1), DATEFROMPARTS(YEAR(GETDATE()), 12, 31), 0);
END

-- 3. Insertar Periodo base
IF NOT EXISTS (SELECT 1 FROM Periodo)
BEGIN
    PRINT 'Insertando Periodos Básicos...';
    DECLARE @idGestion INT = (SELECT TOP 1 id_gestion FROM Gestion);
    -- Insert parameters are: id_gestion, nombre, fecha_inicio, fecha_cierre, cerrado
    INSERT INTO Periodo (id_gestion, nombre, fecha_inicio, fecha_cierre, cerrado) 
    VALUES (@idGestion, 'Periodo Inicial', DATEFROMPARTS(YEAR(GETDATE()), 1, 1), DATEFROMPARTS(YEAR(GETDATE()), 12, 31), 0);
END

-- 4. Insertar Cuentas de Prueba
IF NOT EXISTS (SELECT 1 FROM Cuenta)
BEGIN
    PRINT 'Insertando catálogo de cuentas base...';
    INSERT INTO Cuenta (codigo_cuenta, nombre_cuenta, tipo) 
    VALUES 
    ('1000', 'Caja General', 'Activo'),
    ('1010', 'Banco Nacional', 'Activo'),
    ('2000', 'Cuentas por Pagar', 'Pasivo'),
    ('3000', 'Capital Social', 'Capital'),
    ('4000', 'Ingresos por Servicios', 'Ingreso'),
    ('5000', 'Gastos Operativos', 'Gasto');
END

PRINT '=== SeedData ejecutado exitosamente ===';
GO
