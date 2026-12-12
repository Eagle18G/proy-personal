USE [SistemaContableDB];
GO

-- ========================================================
-- DEFINICIÓN DE LLAVES PRIMARIAS (PRIMARY KEYS)
-- ========================================================
ALTER TABLE dbo.Usuario ADD CONSTRAINT PK_Usuario PRIMARY KEY (id_usuario);
ALTER TABLE dbo.Gestion ADD CONSTRAINT PK_Gestion PRIMARY KEY (id_gestion);
ALTER TABLE dbo.Periodo ADD CONSTRAINT PK_Periodo PRIMARY KEY (id_periodo);
ALTER TABLE dbo.Cuenta ADD CONSTRAINT PK_Cuenta PRIMARY KEY (id_cuenta);
ALTER TABLE dbo.AsientoContable ADD CONSTRAINT PK_AsientoContable PRIMARY KEY (id_asiento);
ALTER TABLE dbo.DetalleAsiento ADD CONSTRAINT PK_DetalleAsiento PRIMARY KEY (id_detalle);
GO

-- ========================================================
-- DEFINICIÓN DE VALORES POR DEFECTO (DEFAULT CONSTRAINTS)
-- ========================================================
ALTER TABLE dbo.Usuario ADD CONSTRAINT DF_Usuario_Activo DEFAULT (1) FOR activo;
ALTER TABLE dbo.Gestion ADD CONSTRAINT DF_Gestion_Cerrado DEFAULT (0) FOR cerrado;
ALTER TABLE dbo.Periodo ADD CONSTRAINT DF_Periodo_Cerrado DEFAULT (0) FOR cerrado;
ALTER TABLE dbo.AsientoContable ADD CONSTRAINT DF_AsientoContable_Monto DEFAULT (0) FOR Monto;
ALTER TABLE dbo.AsientoContable ADD CONSTRAINT DF_AsientoContable_Estado DEFAULT ('ACTIVO') FOR estado_a;
ALTER TABLE dbo.DetalleAsiento ADD CONSTRAINT DF_DetalleAsiento_Debe DEFAULT (0) FOR debe;
ALTER TABLE dbo.DetalleAsiento ADD CONSTRAINT DF_DetalleAsiento_Haber DEFAULT (0) FOR haber;
GO

-- ========================================================
-- DEFINICIÓN DE RESTRICCIONES DE CONTROL (CHECK CONSTRAINTS)
-- ========================================================
-- 1. No permitir montos negativos
ALTER TABLE dbo.AsientoContable ADD CONSTRAINT CK_AsientoContable_Monto CHECK (Monto >= 0);
ALTER TABLE dbo.DetalleAsiento ADD CONSTRAINT CK_DetalleAsiento_Debe CHECK (debe >= 0);
ALTER TABLE dbo.DetalleAsiento ADD CONSTRAINT CK_DetalleAsiento_Haber CHECK (haber >= 0);

-- 2. Validar que Estado del asiento sea un valor controlado
ALTER TABLE dbo.AsientoContable ADD CONSTRAINT CK_AsientoContable_Estado CHECK (estado_a IN ('ACTIVO', 'ANULADO', 'PENDIENTE'));

-- 3. Fechas lógicas en Gestion y Periodo
ALTER TABLE dbo.Gestion ADD CONSTRAINT CK_Gestion_Fechas CHECK (fecha_cierre >= fecha_inicio);
ALTER TABLE dbo.Periodo ADD CONSTRAINT CK_Periodo_Fechas CHECK (fecha_cierre >= fecha_inicio);
GO

-- ========================================================
-- DEFINICIÓN DE LLAVES FORÁNEAS (FOREIGN KEYS) CON REGLAS
-- ========================================================

-- Periodo -> Gestion
ALTER TABLE dbo.Periodo 
    ADD CONSTRAINT FK_Periodo_Gestion FOREIGN KEY (id_gestion) 
    REFERENCES dbo.Gestion (id_gestion)
    ON UPDATE CASCADE
    ON DELETE NO ACTION;

-- Cuenta Recursiva
ALTER TABLE dbo.Cuenta 
    ADD CONSTRAINT FK_Cuenta_CuentaPadre FOREIGN KEY (id_cuenta_padre) 
    REFERENCES dbo.Cuenta (id_cuenta)
    ON UPDATE NO ACTION
    ON DELETE NO ACTION;

-- AsientoContable -> Periodo
ALTER TABLE dbo.AsientoContable 
    ADD CONSTRAINT FK_AsientoContable_Periodo FOREIGN KEY (id_periodo) 
    REFERENCES dbo.Periodo (id_periodo)
    ON UPDATE CASCADE
    ON DELETE NO ACTION;

-- AsientoContable -> Usuario
ALTER TABLE dbo.AsientoContable 
    ADD CONSTRAINT FK_AsientoContable_Usuario FOREIGN KEY (id_usuario) 
    REFERENCES dbo.Usuario (id_usuario)
    ON UPDATE CASCADE
    ON DELETE NO ACTION;

-- DetalleAsiento -> AsientoContable (ON DELETE CASCADE)
ALTER TABLE dbo.DetalleAsiento 
    ADD CONSTRAINT FK_DetalleAsiento_Asiento FOREIGN KEY (id_asiento) 
    REFERENCES dbo.AsientoContable (id_asiento)
    ON UPDATE CASCADE
    ON DELETE CASCADE; -- Si se borra el asiento, el detalle no tiene sentido

-- DetalleAsiento -> Cuenta
ALTER TABLE dbo.DetalleAsiento 
    ADD CONSTRAINT FK_DetalleAsiento_Cuenta FOREIGN KEY (id_cuenta) 
    REFERENCES dbo.Cuenta (id_cuenta)
    ON UPDATE CASCADE
    ON DELETE NO ACTION;
GO
