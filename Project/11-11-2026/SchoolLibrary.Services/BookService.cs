using SchoolLibrary.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Services;

public enum BookSort { Title, Author, Year }

public class BookService(ILibraryRepository repository)
{
    public Book? GetBook(int id) =>
        repository.Books.Include(b => b.Genre).Include(b => b.Loans)
            .SingleOrDefault(b => b.Id == id && !b.IsArchived);

    public IReadOnlyList<BookListItem> GetCatalog(string? query = null, int? genreId = null,
        bool? available = null, BookSort sort = BookSort.Title)
    {
        var books = Search(query);
        if (genreId.HasValue)
            books = books.Where(b => b.GenreId == genreId.Value);

        var active = repository.Loans.Where(l => l.ReturnDate == null);
        var items = from book in books
                    join genre in repository.Genres on book.GenreId equals genre.Id
                    select new BookListItem
                    {
                        Id = book.Id,
                        Title = book.Title,
                        Author = book.Author,
                        GenreName = genre.Name,
                        Year = book.Year,
                        TotalCopies = book.TotalCopies,
                        AvailableCopies = book.TotalCopies - active.Count(l => l.BookId == book.Id)
                    };

        if (available == true)
            items = items.Where(b => b.AvailableCopies > 0);
        else if (available == false)
            items = items.Where(b => b.AvailableCopies <= 0);

        var sorted = sort switch
        {
            BookSort.Title => items.OrderBy(b => b.Title),
            BookSort.Author => items.OrderBy(b => b.Author).ThenBy(b => b.Title),
            BookSort.Year => items.OrderBy(b => b.Year).ThenBy(b => b.Title),
            _ => throw new ArgumentOutOfRangeException(nameof(sort))
        };
        return sorted.ThenBy(b => b.Id).ToList();
    }

    private IQueryable<Book> Search(string? query)
    {
        var books = repository.Books.Where(book => !book.IsArchived);
        if (!string.IsNullOrWhiteSpace(query))
        {
            string term = query.Trim().ToUpper();
            books = books.Where(b => b.Title.ToUpper().Contains(term) || b.Author.ToUpper().Contains(term));
        }
        return books;
    }

    public int GetAvailableCopies(int id)
    {
        var book = FindBook(id) ?? throw new KeyNotFoundException("Книгата не е намерена.");
        return book.TotalCopies - ActiveLoans(id);
    }

    public OperationResult AddBook(string title, string author, int year, int totalCopies, int genreId) =>
        SaveBook(null, title, author, year, totalCopies, genreId);

    public OperationResult UpdateBook(int id, string title, string author, int year, int totalCopies, int genreId) =>
        SaveBook(id, title, author, year, totalCopies, genreId);

    private OperationResult SaveBook(int? id, string title, string author, int year, int totalCopies, int genreId)
    {
        var error = Validation.RequiredError(title, "Заглавието", 200)
            ?? Validation.RequiredError(author, "Името на автора", 100);
        if (error != null)
            return OperationResult.Fail(error);
        if (year < 1450 || year > DateTime.Today.Year)
            return OperationResult.Fail("Невалидна година.");
        if (totalCopies < 1)
            return OperationResult.Fail("Необходимо е поне едно копие.");

        Book? book = null;
        return repository.WriteResult(() =>
        {
            book = id.HasValue ? FindBook(id.Value) : new Book();
            if (book == null)
                return OperationResult.Fail("Книгата не е намерена.");
            if (id.HasValue && totalCopies < ActiveLoans(id.Value))
                return OperationResult.Fail("Броят копия е по-малък от броя заети книги.");
            if (!repository.Genres.Any(g => g.Id == genreId))
                return OperationResult.Fail("Изберете съществуващ жанр.");

            book.Title = title.Trim();
            book.Author = author.Trim();
            book.Year = year;
            book.TotalCopies = totalCopies;
            book.GenreId = genreId;
            if (!id.HasValue)
                repository.Add(book);

            return OperationResult.Ok("Книгата е запазена.");
        }, () => book?.Id);
    }

    public OperationResult DeleteBook(int id)
    {
        return repository.WriteResult(() =>
        {
            var book = FindBook(id);
            if (book == null)
                return OperationResult.Fail("Книгата не е намерена.");
            if (ActiveLoans(id) > 0)
                return OperationResult.Fail("Не може да се изтрие книга с активно заемане.");

            if (repository.Loans.Any(loan => loan.BookId == id))
                book.IsArchived = true;
            else
                repository.Remove(book);

            return OperationResult.Ok("Книгата е изтрита.");
        });
    }

    private Book? FindBook(int id) =>
        repository.Books.SingleOrDefault(b => b.Id == id && !b.IsArchived);

    private int ActiveLoans(int id) =>
        repository.Loans.Count(l => l.BookId == id && l.ReturnDate == null);
}
