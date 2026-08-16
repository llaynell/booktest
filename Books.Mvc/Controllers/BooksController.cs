using System.Configuration;
using System.Web.Mvc;
using Books.Data;
using Books.Data.Data;
using Books.Data.Models;

namespace Books.Mvc.Controllers
{
    public class BooksController : Controller
    {
        private const string ConnectionStringName = "BooksDb";
        private const string ContentsXmlFieldName = "ContentsXml";
        private const string ContentsHtmlFieldName = "ContentsHtml";

        private readonly BookRepository repository;

        public BooksController()
        {
            var connectionString = ConfigurationManager.ConnectionStrings[ConnectionStringName];
            if (connectionString == null)
            {
                throw new ConfigurationErrorsException("The BooksDb connection string is missing.");
            }

            repository = new BookRepository(connectionString.ConnectionString);
        }

        public ActionResult Index()
        {
            return View(repository.GetAll());
        }

        public ActionResult Details(int id)
        {
            var book = repository.GetById(id);
            if (book == null)
            {
                return HttpNotFound();
            }

            ViewBag.ContentsHtml = ContentsXmlConverter.ToHtml(book.ContentsXml);
            return View(book);
        }

        public ActionResult Create()
        {
            ViewBag.ContentsHtml = string.Empty;
            return View(new Book { ContentsXml = ContentsXmlConverter.FromHtml(string.Empty) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Title,Author,PublicationYear")] Book book)
        {
            SetContentsXmlFromHtml(book);
            if (!ModelState.IsValid)
            {
                return View(book);
            }

            var id = repository.Create(book);
            return RedirectToAction("Details", new { id });
        }

        public ActionResult Edit(int id)
        {
            var book = repository.GetById(id);
            if (book == null)
            {
                return HttpNotFound();
            }

            ViewBag.ContentsHtml = ContentsXmlConverter.ToHtml(book.ContentsXml);
            return View(book);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, [Bind(Include = "Title,Author,PublicationYear")] Book book)
        {
            book.Id = id;
            SetContentsXmlFromHtml(book);
            if (!ModelState.IsValid)
            {
                return View(book);
            }

            if (repository.GetById(id) == null)
            {
                return HttpNotFound();
            }

            repository.Update(book);
            return RedirectToAction("Details", new { id });
        }

        public ActionResult Delete(int id)
        {
            var book = repository.GetById(id);
            if (book == null)
            {
                return HttpNotFound();
            }

            return View(book);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            if (repository.GetById(id) == null)
            {
                return HttpNotFound();
            }

            repository.Delete(id);
            return RedirectToAction("Index");
        }

        private void SetContentsXmlFromHtml(Book book)
        {
            ModelState.Remove(ContentsXmlFieldName);
            var contentsHtml = Request.Unvalidated.Form[ContentsHtmlFieldName] ?? string.Empty;
            ViewBag.ContentsHtml = contentsHtml;
            book.ContentsXml = ContentsXmlConverter.FromHtml(contentsHtml);
        }
    }
}
