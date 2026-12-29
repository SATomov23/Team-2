using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Services;

public class BookService(ILibraryRepository repository, LoanService? loanService = null)
{
    private readonly LoanService loans = loanService ?? new LoanService(repository);

    public IReadOnlyList<Book> GetAllBooks() => SearchBooks(null);

    public Book? GetBook(int id) => repository.Books.SingleOrDefault(b => b.Id == id);

    public IReadOnlyList<Book> SearchBooks(string? query)
    {
        var books = repository.Books;
        if (!string.IsNullOrWhiteSpace(query))
        {
            string term = query.Trim().ToUpper();
            books = books.Where(b => b.Title.ToUpper().Contains(term) || b.Author.ToUpper().Contains(term));
        }
        return books.OrderBy(b => b.Title).ToList();
    }

    public int GetAvailableCopies(int id)
    {
        var book = FindBook(id);
        return book.TotalCopies - ActiveLoans(id);
    }

    public Book AddBook(string title, string author, int year, int totalCopies, int genreId)
    {
        var book = new Book();
        repository.Write(() =>
        {
            SetDetails(book, title, author, year, totalCopies, genreId);
            repository.Add(book);
        });
        return book;
    }

    public void UpdateBook(int id, string title, string author, int year, int totalCopies, int genreId)
    {
        repository.Write(() =>
        {
            var book = FindBook(id);
            if (totalCopies < ActiveLoans(id))
                throw new InvalidOperationException("Броят копия е по-малък от броя заети книги.");

            SetDetails(book, title, author, year, totalCopies, genreId);
        });
    }

    public void DeleteBook(int id)
    {
        repository.Write(() =>
        {
            var book = FindBook(id);
            if (ActiveLoans(id) > 0)
                throw new InvalidOperationException("Не може да се изтрие книга с активно заемане.");

            repository.Remove(book);
        });
    }

    private Book FindBook(int id) =>
        GetBook(id) ?? throw new KeyNotFoundException("Книгата не е намерена.");

    private int ActiveLoans(int id) =>
        repository.Loans.Count(l => l.BookId == id && l.ReturnDate == null);

    private void SetDetails(Book book, string title, string author, int year, int totalCopies, int genreId)
    {
        title = Validation.Required(title, "Заглавието", 200);
        author = Validation.Required(author, "Името на автора", 100);
        if (year < 1 || year > DateTime.Today.Year)
            throw new ArgumentOutOfRangeException(nameof(year), "Невалидна година.");
        if (totalCopies < 1)
            throw new ArgumentOutOfRangeException(nameof(totalCopies), "Необходимо е поне едно копие.");
        if (!repository.Genres.Any(g => g.Id == genreId))
            throw new ArgumentException("Изберете съществуващ жанр.", nameof(genreId));

        book.Title = title;
        book.Author = author;
        book.Year = year;
        book.TotalCopies = totalCopies;
        book.GenreId = genreId;
    }

    // The original form only sends title and author. Never invent missing catalog data.
    public string AddBook(string title, string author) =>
        "Попълнете също година, брой копия и жанр.";

    // The original controller submits a book ID without a reader or loan ID.
    public string BorrowBook(int id, int? readerId = null)
    {
        if (readerId == null)
            return "Изберете читател за заемането.";

        loans.BorrowBook(id, readerId.Value);
        return "Книгата е заета успешно.";
    }

    public string ReturnBook(int id)
    {
        var activeIds = repository.Loans.Where(l => l.BookId == id && l.ReturnDate == null)
            .Select(l => l.Id).Take(2).ToList();
        if (activeIds.Count == 0)
            return "Книгата не е заета.";
        if (activeIds.Count > 1)
            return "Изберете конкретно заемане за връщане.";

        loans.ReturnBook(activeIds[0]);
        return "Книгата е върната успешно.";
    }
}
