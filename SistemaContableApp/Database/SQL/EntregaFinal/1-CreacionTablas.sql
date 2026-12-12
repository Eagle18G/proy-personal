USE master;
GO

-- Si la BD existe, se elimina para crearla desde cero (modo desarrollo)
IF DB_ID('SistemaContableDB') IS NOT NULL
BEGIN
    ALTER DATABASE SistemaContableDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE SistemaContableDB;
END
GO

CREATE DATABASE SistemaContableDB;
GO

USE SistemaContableDB;
GO

-- =====================================================================================
-- 1. CREACIÓN DE TABLAS (DDL PURO) - Sin caracteres especiales y singular
-- =====================================================================================

CREATE TABLE Usuario (
    id_usuario INT IDENTITY(1,1) NOT NULL,
    nombre VARCHAR(100) NOT NULL,
    email VARCHAR(100) NOT NULL,
    clave VARCHAR(100) NOT NULL,
    activo BIT NOT NULL
);
GO

CREATE TABLE Cuenta (
    id_cuenta INT IDENTITY(1,1) NOT NULL,
    codigo_cuenta VARCHAR(50) NOT NULL,
    nombre_cuenta VARCHAR(100) NOT NULL,
    tipo VARCHAR(20) NULL,
    tipoMovimiento VARCHAR(20) NULL,
    Nivel INT NULL,
    id_cuenta_padre INT NULL
);
GO

CREATE TABLE Gestion (
    id_gestion INT IDENTITY(1,1) NOT NULL,
    anio INT NOT NULL,
    fecha_inicio SMALLDATETIME NOT NULL,
    fecha_cierre SMALLDATETIME NULL,
    cerrado BIT NOT NULL
);
GO

CREATE TABLE Periodo (
    id_periodo INT IDENTITY(1,1) NOT NULL,
    fecha_inicio SMALLDATETIME NOT NULL,
    fecha_cierre SMALLDATETIME NOT NULL,
    cerrado BIT NOT NULL,
    nombre VARCHAR(100) NULL,
    id_gestion INT NOT NULL
);
GO

CREATE TABLE AsientoContable (
    id_asiento INT IDENTITY(1,1) NOT NULL,
    fecha SMALLDATETIME NOT NULL,
    descripcion VARCHAR(255) NULL,
    Estado_A VARCHAR(20) NOT NULL,
    TipoAsiento VARCHAR(20) NOT NULL,
    Monto MONEY NOT NULL,
    id_periodo INT NULL,
    id_usuario INT NULL
);
GO

CREATE TABLE DetalleAsiento (
    id_detalle INT IDENTITY(1,1) NOT NULL,
    debe MONEY NOT NULL,
    haber MONEY NOT NULL,
    id_asiento INT NOT NULL,
    id_cuenta INT NULL
);
GO
