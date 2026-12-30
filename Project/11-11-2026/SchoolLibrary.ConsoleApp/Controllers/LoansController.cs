using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SchoolLibrary.ConsoleApp.Models;
using SchoolLibrary.Data.Models;
using SchoolLibrary.Services;

namespace SchoolLibrary.ConsoleApp.Controllers;

public class LoansController(LoanService loans, CatalogService catalog, ReaderService readers) : AppController
{
    public IActionResult Index(LoanFilter filter = LoanFilter.Active)
    {
        if (!Enum.IsDefined(filter))
            filter = LoanFilter.Active;
        return View(new LoansPage(filter, loans.GetLoans(filter)));
    }

    public IActionResult Create(int bookId) => ShowForm(new LoanForm { BookId = bookId });

    [HttpPost]
    public IActionResult Create(LoanForm form)
    {
        if (!ModelState.IsValid)
            return ShowForm(form);

        try
        {
            var loan = loans.BorrowBook(form.BookId, form.ReaderId);
            Notify($"Заемането е записано. Срок за връщане {loan.DueDate:dd.MM.yyyy}.");
            return RedirectToAction(nameof(Index));
        }
        catch (Exception error) when (IsOperationError(error))
        {
            ModelState.AddModelError("", error.Message);
            return ShowForm(form);
        }
    }

    [HttpPost]
    public IActionResult Return(int id)
    {
        try
        {
            loans.ReturnBook(id);
            Notify("Връщането е записано.");
        }
        catch (Exception error) when (IsOperationError(error))
        {
            Notify(error.Message, error: true);
        }
        return RedirectToAction(nameof(Index));
    }

    private ViewResult ShowForm(LoanForm form)
    {
        ViewData["Books"] = new SelectList(catalog.GetBooks(new BookFilter { OnlyAvailable = true }),
            "Id", "Title", form.BookId);
        ViewData["Readers"] = new SelectList(readers.GetAllReaders(), "Id", "FullName", form.ReaderId);
        return View("Create", form);
    }
}
