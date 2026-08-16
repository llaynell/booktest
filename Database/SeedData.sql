USE BooksDb;
GO

INSERT INTO dbo.Books
(
    Title,
    Author,
    PublicationYear,
    ContentsXml
)
VALUES
(
    N'The Master and Margarita',
    N'Mikhail Bulgakov',
    1967,
    CONVERT(xml, N'<contents><html><![CDATA[<h2>Part One</h2><p>Introduction.</p>]]></html></contents>')
),
(
    N'Roadside Picnic',
    N'Arkady and Boris Strugatsky',
    1972,
    CONVERT(xml, N'<contents><html><![CDATA[<h2>Chapter 1</h2><p>Introduction.</p>]]></html></contents>')
),
(
    N'The Twelve Chairs',
    N'Ilya Ilf and Yevgeny Petrov',
    1928,
    CONVERT(xml, N'<contents><html><![CDATA[<h2>Part One</h2><p>Introduction.</p>]]></html></contents>')
);
GO
