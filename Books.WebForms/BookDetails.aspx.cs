using System;
using System.Configuration;
using System.Globalization;
using System.Web.UI;
using Books.Data;
using Books.Data.Data;

namespace Books.WebForms
{
    public partial class BookDetails : Page
    {
        protected string ContentsHtml { get; private set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadBook();
            }
        }

        protected void DeleteButton_Click(object sender, EventArgs e)
        {
            if (!TryGetBookId(out var id))
            {
                ShowError("Enter a valid book id.");
                return;
            }

            var repository = CreateRepository();
            if (repository.GetById(id) == null)
            {
                ShowError("Book not found.");
                return;
            }

            repository.Delete(id);
            Response.Redirect("Books.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private void LoadBook()
        {
            if (!TryGetBookId(out var id))
            {
                ShowError("Enter a valid book id.");
                return;
            }

            var book = CreateRepository().GetById(id);
            if (book == null)
            {
                ShowError("Book not found.");
                return;
            }

            TitleLiteral.Text = book.Title;
            AuthorLiteral.Text = book.Author;
            PublicationYearLiteral.Text = book.PublicationYear.ToString(CultureInfo.InvariantCulture);
            ContentsXmlLiteral.Text = book.ContentsXml;
            ContentsHtml = ContentsXmlConverter.ToHtml(book.ContentsXml);
            EditLink.NavigateUrl = "BookEdit.aspx?id=" + id.ToString(CultureInfo.InvariantCulture);
        }

        private bool TryGetBookId(out int id)
        {
            return int.TryParse(Request.QueryString["id"], out id) && id > 0;
        }

        private void ShowError(string message)
        {
            ErrorLiteral.Text = message;
            ErrorPanel.Visible = true;
            BookPanel.Visible = false;
        }

        private static BookRepository CreateRepository()
        {
            var connectionString = ConfigurationManager.ConnectionStrings["BooksDb"];
            if (connectionString == null)
            {
                throw new ConfigurationErrorsException("The BooksDb connection string is missing.");
            }

            return new BookRepository(connectionString.ConnectionString);
        }
    }
}
