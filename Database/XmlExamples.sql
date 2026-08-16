USE BooksDb;
GO

SET QUOTED_IDENTIFIER ON;
GO

-- Return the html element as XML.
SELECT
    Id,
    Title,
    ContentsXml.query('/contents/html') AS HtmlElement
FROM dbo.Books;
GO

-- Return the HTML stored inside the CDATA section as text.
SELECT
    Id,
    Title,
    ContentsXml.value('(/contents/html/text())[1]', 'nvarchar(max)') AS ContentsHtml
FROM dbo.Books;
GO

-- Find books whose table of contents text contains the word Chapter.
SELECT
    Id,
    Title
FROM dbo.Books
WHERE ContentsXml.exist('/contents/html[contains(text()[1], "Chapter")]') = 1;
GO

-- Convert matching html elements into a row set with nodes().
SELECT
    Books.Id,
    Books.Title,
    HtmlNodes.HtmlNode.value('(text())[1]', 'nvarchar(max)') AS ContentsHtml
FROM dbo.Books AS Books
CROSS APPLY Books.ContentsXml.nodes('/contents/html') AS HtmlNodes(HtmlNode);
GO
