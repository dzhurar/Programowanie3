IF DB_ID(N'Biblioteka') IS NULL
BEGIN
    CREATE DATABASE [Biblioteka];
END
GO

USE [Biblioteka];
GO

IF OBJECT_ID(N'dbo.Ksiazki', N'U') IS NOT NULL
    DROP TABLE dbo.Ksiazki;
GO

IF OBJECT_ID(N'dbo.Kategorie', N'U') IS NOT NULL
    DROP TABLE dbo.Kategorie;
GO

CREATE TABLE dbo.Kategorie
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Kategorie PRIMARY KEY,
    Nazwa NVARCHAR(100) NOT NULL CONSTRAINT UQ_Kategorie_Nazwa UNIQUE
);
GO

CREATE TABLE dbo.Ksiazki
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Ksiazki PRIMARY KEY,
    Tytul NVARCHAR(200) NOT NULL,
    Autor NVARCHAR(150) NOT NULL,
    RokWydania INT NULL,
    KategoriaId INT NOT NULL CONSTRAINT FK_Ksiazki_Kategorie FOREIGN KEY REFERENCES dbo.Kategorie(Id),
    Przeczytana BIT NOT NULL CONSTRAINT DF_Ksiazki_Przeczytana DEFAULT (0)
);
GO

INSERT INTO dbo.Kategorie (Nazwa) VALUES
(N'Fantastyka'),
(N'Programowanie'),
(N'Historia'),
(N'Klasyka');
GO

INSERT INTO dbo.Ksiazki (Tytul, Autor, RokWydania, KategoriaId, Przeczytana) VALUES
(N'Wiedźmin: Ostatnie życzenie', N'Andrzej Sapkowski', 1993, 1, 1),
(N'Diuna', N'Frank Herbert', 1965, 1, 1),
(N'Czysty kod', N'Robert C. Martin', 2008, 2, 1),
(N'Wzorce projektowe', N'Erich Gamma i in.', NULL, 2, 0),
(N'C# w pigułce', N'Joseph Albahari', 2022, 2, 0),
(N'Krótka historia czasu', N'Stephen Hawking', 1988, 3, 1),
(N'Sapiens', N'Yuval Noah Harari', NULL, 3, 0),
(N'Zbrodnia i kara', N'Fiodor Dostojewski', 1866, 4, 1),
(N'Lalka', N'Bolesław Prus', 1890, 4, 0),
(N'Rok 1984', N'George Orwell', NULL, 4, 1);
GO


USE [Biblioteka];
GO

IF OBJECT_ID(N'dbo.usp_StatystykiKategorii', N'P') IS NOT NULL
    DROP PROCEDURE dbo.usp_StatystykiKategorii;
GO

CREATE PROCEDURE dbo.usp_StatystykiKategorii
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        kat.Id AS KategoriaId,
        kat.Nazwa AS KategoriaNazwa,
        COUNT(k.Id) AS LiczbaKsiazek,
        SUM(CASE WHEN k.Przeczytana = 1 THEN 1 ELSE 0 END) AS LiczbaPrzeczytanych
    FROM dbo.Kategorie AS kat
    LEFT JOIN dbo.Ksiazki AS k ON k.KategoriaId = kat.Id
    GROUP BY kat.Id, kat.Nazwa
    ORDER BY kat.Nazwa;
END;
GO