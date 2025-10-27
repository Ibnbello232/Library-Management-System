using Microsoft.AspNetCore.Mvc;

public class BooksController : Controller
{
    public ActionResult Index()
    {
        return View(LibraryDataStore.Books.ToList());
    }

    public ActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(Book book)
    {
        if (ModelState.IsValid)
        {
            book.Id = LibraryDataStore.GetNextBookId();
            LibraryDataStore.Books.Add(book);
            return RedirectToAction("Index");
        }
        return View(book);
    }

    public ActionResult Details(int id)
    {
        var book = LibraryDataStore.Books.FirstOrDefault(b => b.Id == id);
        if (book == null)
        {
            return HttpNotFound();
        }
        return View(book);
    }

    private ActionResult HttpNotFound()
    {
        throw new NotImplementedException();
    }

}