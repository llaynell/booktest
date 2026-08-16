using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Books.Data.Models;

namespace Books.Data.Data
{
    public class BookRepository
    {
        private const string GetAllProcedureName = "dbo.Book_GetAll";
        private const string GetByIdProcedureName = "dbo.Book_GetById";
        private const string CreateProcedureName = "dbo.Book_Create";
        private const string UpdateProcedureName = "dbo.Book_Update";
        private const string DeleteProcedureName = "dbo.Book_Delete";

        private const string ParameterPrefix = "@";

        private const string IdName = "Id";
        private const string TitleName = "Title";
        private const string AuthorName = "Author";
        private const string PublicationYearName = "PublicationYear";
        private const string ContentsXmlName = "ContentsXml";

        private const string IdParameterName = ParameterPrefix + IdName;
        private const string TitleParameterName = ParameterPrefix + TitleName;
        private const string AuthorParameterName = ParameterPrefix + AuthorName;
        private const string PublicationYearParameterName = ParameterPrefix + PublicationYearName;
        private const string ContentsXmlParameterName = ParameterPrefix + ContentsXmlName;

        private readonly string connectionString;

        public BookRepository(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new ArgumentException("Connection string is required.", nameof(connectionString));
            }

            this.connectionString = connectionString;
        }

        public List<Book> GetAll()
        {
            var books = new List<Book>();

            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(GetAllProcedureName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        books.Add(ReadBook(reader));
                    }
                }
            }

            return books;
        }

        public Book GetById(int id)
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(GetByIdProcedureName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add(IdParameterName, SqlDbType.Int).Value = id;
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    return reader.Read() ? ReadBook(reader) : null;
                }
            }
        }

        public int Create(Book book)
        {
            if (book == null)
            {
                throw new ArgumentNullException(nameof(book));
            }

            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(CreateProcedureName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                AddBookParameters(command, book);
                connection.Open();

                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public void Update(Book book)
        {
            if (book == null)
            {
                throw new ArgumentNullException(nameof(book));
            }

            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(UpdateProcedureName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add(IdParameterName, SqlDbType.Int).Value = book.Id;
                AddBookParameters(command, book);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(DeleteProcedureName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add(IdParameterName, SqlDbType.Int).Value = id;
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        private static void AddBookParameters(SqlCommand command, Book book)
        {
            command.Parameters.Add(TitleParameterName, SqlDbType.NVarChar, Book.TextMaxLength).Value = book.Title;
            command.Parameters.Add(AuthorParameterName, SqlDbType.NVarChar, Book.TextMaxLength).Value = book.Author;
            command.Parameters.Add(PublicationYearParameterName, SqlDbType.Int).Value = book.PublicationYear;
            command.Parameters.Add(ContentsXmlParameterName, SqlDbType.Xml).Value = book.ContentsXml;
        }

        private static Book ReadBook(SqlDataReader reader)
        {
            return new Book
            {
                Id = reader.GetInt32(reader.GetOrdinal(IdName)),
                Title = reader.GetString(reader.GetOrdinal(TitleName)),
                Author = reader.GetString(reader.GetOrdinal(AuthorName)),
                PublicationYear = reader.GetInt32(reader.GetOrdinal(PublicationYearName)),
                ContentsXml = reader.GetString(reader.GetOrdinal(ContentsXmlName))
            };
        }
    }
}
