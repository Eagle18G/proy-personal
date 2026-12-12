CREATE TABLE dbo.LibroDiario (
    id_libro_diario INT IDENTITY(1,1) PRIMARY KEY,
    id_asiento INT NOT NULL,
    fecha DATE NOT NULL,
    glosa VARCHAR(200),

    CONSTRAINT FK_LibroDiario_Asiento
        FOREIGN KEY (id_asiento) REFERENCES dbo.AsientoContable(id_asiento)
);
