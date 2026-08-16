using System;
using System.Configuration;
using System.Web.UI;
using Books.Data.Data;

namespace Books.WebForms
{
    public partial class Books : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var repository = CreateRepository();
                BooksRepeater.DataSource = repository.GetAll();
                BooksRepeater.DataBind();
            }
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
