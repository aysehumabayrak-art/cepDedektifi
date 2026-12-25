-- CepDedektifi Veritabanı Kurulum Scripti (MSSQL)

IF DB_ID(N'CepDedektifiDB') IS NULL
BEGIN
    CREATE DATABASE CepDedektifiDB;
END
GO

USE CepDedektifiDB;
GO

IF OBJECT_ID(N'dbo.Abonelikler', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Abonelikler
    (
        Id              INT            IDENTITY(1,1) PRIMARY KEY,
        PlatformAdi     NVARCHAR(100)  NOT NULL,
        Kategori        NVARCHAR(50)   NOT NULL,
        AylikUcret      DECIMAL(10, 2) NOT NULL CHECK (AylikUcret >= 0),
        BaslangicTarihi DATE           NOT NULL,
        BitisTarihi     DATE           NOT NULL,
        AktifMi         BIT            NOT NULL DEFAULT 1,
        CHECK (BitisTarihi >= BaslangicTarihi)
    );
END
GO
