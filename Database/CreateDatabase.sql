USE master;
GO

IF DB_ID(N'BooksDb') IS NULL
BEGIN
    CREATE DATABASE BooksDb;
END
GO

USE BooksDb;
GO

CREATE TABLE dbo.Books
(
    Id int IDENTITY(1, 1) NOT NULL
        CONSTRAINT PK_Books PRIMARY KEY,
    Title nvarchar(200) NOT NULL,
    Author nvarchar(200) NOT NULL,
    PublicationYear int NOT NULL,
    ContentsXml xml NOT NULL
);
GO
