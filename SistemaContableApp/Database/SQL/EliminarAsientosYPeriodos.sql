USE SistemaContableDB;
GO

PRINT '--- Deshabilitando triggers temporalmente para permitir eliminacion ---';
ALTER TABLE DetalleAsiento DISABLE TRIGGER ALL;
ALTER TABLE AsientoContable DISABLE TRIGGER ALL;
GO

PRINT '--- Eliminando detalles de asientos contables ---';
DELETE FROM DetalleAsiento;
PRINT 'Detalles eliminados.';

PRINT '--- Eliminando asientos contables ---';
DELETE FROM AsientoContable;
PRINT 'Asientos eliminados.';

PRINT '--- Eliminando periodos contables ---';
DELETE FROM Periodo;
PRINT 'Periodos eliminados.';

PRINT '--- Reiniciando correlativos IDENTITY a 0 ---';
DBCC CHECKIDENT ('DetalleAsiento', RESEED, 0);
DBCC CHECKIDENT ('AsientoContable', RESEED, 0);
DBCC CHECKIDENT ('Periodo', RESEED, 0);
GO

PRINT '--- Rehabilitando triggers ---';
ALTER TABLE DetalleAsiento ENABLE TRIGGER ALL;
ALTER TABLE AsientoContable ENABLE TRIGGER ALL;
GO

PRINT '=== Operacion completada con exito ===';
GO
