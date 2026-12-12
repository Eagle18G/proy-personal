CREATE TABLE dbo.BalanceApertura (
    id_balance INT IDENTITY(1,1) PRIMARY KEY,
    id_cuenta INT NOT NULL,
    periodo VARCHAR(20) NOT NULL,
    saldo_inicial DECIMAL(10,2) NOT NULL,
    tipo VARCHAR(10) CHECK (tipo IN ('DEBE', 'HABER')),

    CONSTRAINT FK_BalanceApertura_Cuenta
        FOREIGN KEY (id_cuenta) REFERENCES  dbo.Cuenta(id_cuenta)
);
