using System;
using System.Configuration;
using System.Globalization;
using System.Web.UI;
using Books.Data;
using Books.Data.Data;
using Books.Data.Models;

namespace Books.WebForms
{
    public partial class BookEdit : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadForm();
            }
        }

        protected void SaveButton_Click(object sender, EventArgs e)
        {
            Page.Validate();
            if (!Page.IsValid)
            {
                return;
            }

            var book = new Book
            {
                Title = TitleTextBox.Text.Trim(),
                Author = AuthorTextBox.Text.Trim(),
                PublicationYear = int.Parse(PublicationYearTextBox.Text, CultureInfo.InvariantCulture),
                ContentsXml = ContentsXmlConverter.FromHtml(ContentsHtmlField.Value)
            };

            var repository = CreateRepository();
            var idText = Request.QueryString["id"];
            int id;
            if (string.IsNullOrEmpty(idText))
            {
                id = repository.Create(book);
            }
            else if (int.TryParse(idText, out id) && id > 0 && repository.GetById(id) != null)
            {
                book.Id = id;
                repository.Update(book);
            }
            else
            {
                ShowError("Book not found.");
                return;
            }

            Response.Redirect("BookDetails.aspx?id=" + id.ToString(CultureInfo.InvariantCulture), false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private void LoadForm()
        {
            var idText = Request.QueryString["id"];
            if (string.IsNullOrEmpty(idText))
            {
                PageTitleLiteral.Text = "Create book";
                SaveButton.Text = "Create";
                ContentsHtmlField.Value = string.Empty;
                return;
            }

            if (!int.TryParse(idText, out var id) || id <= 0)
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

            PageTitleLiteral.Text = "Edit book";
            TitleTextBox.Text = book.Title;
            AuthorTextBox.Text = book.Author;
            PublicationYearTextBox.Text = book.PublicationYear.ToString(CultureInfo.InvariantCulture);
            ContentsHtmlField.Value = ContentsXmlConverter.ToHtml(book.ContentsXml);
            CancelLink.NavigateUrl = "BookDetails.aspx?id=" + id.ToString(CultureInfo.InvariantCulture);
        }

        private void ShowError(string message)
        {
            ErrorLiteral.Text = message;
            BookFormPanel.Visible = false;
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
