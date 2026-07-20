IF DB_ID('PDVnetControleCaixa') IS NULL
BEGIN
    EXEC('CREATE DATABASE PDVnetControleCaixa');
END
GO

USE PDVnetControleCaixa;
GO

IF OBJECT_ID('dbo.MovimentacaoCaixa', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.MovimentacaoCaixa
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Descricao VARCHAR(200) NOT NULL,
        Tipo INT NOT NULL,
        Categoria VARCHAR(100) NULL,
        Valor DECIMAL(10,2) NOT NULL,
        DataMovimento DATETIME NOT NULL DEFAULT GETDATE(),
        Status BIT NOT NULL DEFAULT 1,

        CONSTRAINT CK_MovimentacaoCaixa_Valor
            CHECK (Valor > 0),

        CONSTRAINT CK_MovimentacaoCaixa_Tipo
            CHECK (Tipo IN (1,2))
    );
END
GO