using Microsoft.AspNetCore.Mvc;

public class LoansController : Controller
{
    public ActionResult Borrow()
    {
        ViewBag.AvailableBooks = LibraryDataStore.Books.Where(b => !b.IsBorrowed).ToList();
        ViewBag.Members = LibraryDataStore.Members.ToList();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Borrow(int bookId, int memberId)
    {
        var book = LibraryDataStore.Books.FirstOrDefault(b => b.Id == bookId);
        if (book != null && !book.IsBorrowed)
        {
            var newLoan = new Loan
            {
                Id = LibraryDataStore.GetNextLoanId(),
                BookId = bookId,
                MemberId = memberId,
                BorrowDate = DateTime.Now
            };

            LibraryDataStore.Loans.Add(newLoan);

            book.IsBorrowed = true;

            return RedirectToAction("Index", "Home");
        }

        return RedirectToAction("Borrow");
    }

    public ActionResult Return(int id)
    {
        var loan = LibraryDataStore.Loans.FirstOrDefault(l => l.Id == id && l.ReturnDate == null);
        if (loan != null)
        {
            loan.ReturnDate = DateTime.Now;

            var book = LibraryDataStore.Books.FirstOrDefault(b => b.Id == loan.BookId);
            if (book != null)
            {
                book.IsBorrowed = false;
            }
        }
        return RedirectToAction("Index", "Loans");
    }

    public ActionResult Index()
    {
        return View(LibraryDataStore.Loans.ToList());
    }
}