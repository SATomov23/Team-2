using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SchoolLibrary.ConsoleApp.Models;
using SchoolLibrary.Data.Models;
using SchoolLibrary.Services;

namespace SchoolLibrary.ConsoleApp.Controllers;

public class BooksController(BookService books, GenreService genres, CatalogService catalog) : AppController
{
    public IActionResult Index(BookFilter filter) =>
        View(new CatalogPage(filter, catalog.GetBooks(filter), genres.GetAllGenres()));

    public IActionResult Details(int id)
    {
        var book = books.GetBook(id);
        return book is null ? NotFound() : View(new BookDetails(book, books.GetAvailableCopies(id)));
    }

    public IActionResult Create() => ShowForm(new BookForm());

    [HttpPost]
    public IActionResult Create(BookForm form) => Save(form);

    public IActionResult Edit(int id)
    {
        var book = books.GetBook(id);
        return book is null ? NotFound() : ShowForm(new BookForm
        {
            Title = book.Title, Author = book.Author, Year = book.Year,
            TotalCopies = book.TotalCopies, GenreId = book.GenreId
        }, id);
    }

    [HttpPost]
    public IActionResult Edit(int id, BookForm form) => Save(form, id);

    [HttpPost]
    public IActionResult Delete(int id)
    {
        try
        {
            books.DeleteBook(id);
            Notify("Книгата е изтрита.");
            return RedirectToAction(nameof(Index));
        }
        catch (Exception error) when (IsOperationError(error))
        {
            Notify(error.Message, error: true);
            return error is KeyNotFoundException
                ? RedirectToAction(nameof(Index))
                : RedirectToAction(nameof(Details), new { id });
        }
    }

    private IActionResult Save(BookForm form, int? id = null)
    {
        if (!ModelState.IsValid)
            return ShowForm(form, id);

        try
        {
            if (id is int bookId)
                books.UpdateBook(bookId, form.Title, form.Author, form.Year, form.TotalCopies, form.GenreId);
            else
                id = books.AddBook(form.Title, form.Author, form.Year, form.TotalCopies, form.GenreId).Id;

            Notify("Книгата е запазена.");
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (Exception error) when (IsOperationError(error))
        {
            ModelState.AddModelError("", error.Message);
            return ShowForm(form, id);
        }
    }

    private ViewResult ShowForm(BookForm form, int? id = null)
    {
        ViewData["BookId"] = id;
        ViewData["Genres"] = new SelectList(genres.GetAllGenres(), "Id", "Name", form.GenreId);
        return View("Form", form);
    }
}
