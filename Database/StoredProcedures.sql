USE BooksDb;
GO

CREATE PROCEDURE dbo.Book_GetAll
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Id,
        Title,
        Author,
        PublicationYear,
        ContentsXml
    FROM dbo.Books
    ORDER BY Title, Id;
END;
GO

CREATE PROCEDURE dbo.Book_GetById
    @Id int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Id,
        Title,
        Author,
        PublicationYear,
        ContentsXml
    FROM dbo.Books
    WHERE Id = @Id;
END;
GO

CREATE PROCEDURE dbo.Book_Create
    @Title nvarchar(200),
    @Author nvarchar(200),
    @PublicationYear int,
    @ContentsXml xml
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Books
    (
        Title,
        Author,
        PublicationYear,
        ContentsXml
    )
    VALUES
    (
        @Title,
        @Author,
        @PublicationYear,
        @ContentsXml
    );

    SELECT CAST(SCOPE_IDENTITY() AS int) AS Id;
END;
GO

CREATE PROCEDURE dbo.Book_Update
    @Id int,
    @Title nvarchar(200),
    @Author nvarchar(200),
    @PublicationYear int,
    @ContentsXml xml
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Books
    SET
        Title = @Title,
        Author = @Author,
        PublicationYear = @PublicationYear,
        ContentsXml = @ContentsXml
    WHERE Id = @Id;
END;
GO

CREATE PROCEDURE dbo.Book_Delete
    @Id int
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.Books
    WHERE Id = @Id;
END;
GO
