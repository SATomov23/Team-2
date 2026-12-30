using SchoolLibrary.Data.Models;
using SchoolLibrary.Services;

namespace SchoolLibrary.Tests;

public class BookServiceTests
{
    private readonly FakeLibraryRepository repository = new();
    private readonly BookService books;
    private readonly GenreService genres;

    public BookServiceTests()
    {
        books = new BookService(repository);
        genres = new GenreService(repository);
        genres.AddGenre("Classic");
    }

    [Fact]
    public void BookCanBeAddedEditedAndDeleted()
    {
        var book = books.AddBook(" Dune ", " Herbert ", 1965, 2, 1);
        Assert.Equal("Dune", books.GetBook(book.Id)!.Title);
        Assert.Equal("Herbert", book.Author);
        var genre = genres.AddGenre("Science fiction");
        books.UpdateBook(book.Id, "Foundation", "Asimov", 1951, 4, genre.Id);
        Assert.Equal(("Foundation", "Asimov", 1951, 4, genre.Id),
            (book.Title, book.Author, book.Year, book.TotalCopies, book.GenreId));
        books.DeleteBook(book.Id);
        Assert.Empty(books.GetAllBooks());
    }

    [Theory]
    [InlineData("", "Author", 2000, 1, 1)]
    [InlineData("Title", " ", 2000, 1, 1)]
    [InlineData("Title", "Author", 0, 1, 1)]
    [InlineData("Title", "Author", 9999, 1, 1)]
    [InlineData("Title", "Author", 2000, 0, 1)]
    [InlineData("Title", "Author", 2000, 1, 99)]
    public void InvalidBookIsNotSaved(string title, string author, int year, int copies, int genre)
    {
        Assert.ThrowsAny<ArgumentException>(() => books.AddBook(title, author, year, copies, genre));
        Assert.Empty(books.GetAllBooks());
    }

    [Fact]
    public void ActiveLoansProtectBooksAndReduceAvailability()
    {
        var book = books.AddBook("Dune", "Herbert", 1965, 3, 1);
        repository.Add(new Loan { BookId = book.Id });
        repository.Add(new Loan { BookId = book.Id });
        repository.Add(new Loan { BookId = book.Id, ReturnDate = DateTime.Today });
        Assert.Equal(1, books.GetAvailableCopies(book.Id));
        Assert.Throws<InvalidOperationException>(() => books.DeleteBook(book.Id));
        Assert.Throws<InvalidOperationException>(() => books.UpdateBook(book.Id, "New", "A", 2000, 1, 1));
        Assert.Equal("Dune", book.Title);
        Assert.Equal(3, book.TotalCopies);
    }

    [Fact]
    public void DeletingBookWithReturnedLoanArchivesItAndRetainsHistory()
    {
        var book = books.AddBook("Dune", "Herbert", 1965, 1, 1);
        var loan = new Loan { BookId = book.Id, ReturnDate = new DateTime(2026, 12, 1) };
        repository.Add(loan);

        books.DeleteBook(book.Id);

        Assert.True(book.IsArchived);
        Assert.Null(books.GetBook(book.Id));
        Assert.Empty(books.GetCatalog());
        Assert.Same(loan, Assert.Single(repository.Loans));
    }

    [Fact]
    public void GenreNamesMustBeValidAndUnique()
    {
        Assert.Throws<ArgumentException>(() => genres.AddGenre(" "));
        Assert.Throws<ArgumentException>(() => genres.AddGenre(new string('a', 51)));
        Assert.Throws<InvalidOperationException>(() => genres.AddGenre(" classic "));
        var genre = genres.AddGenre("Fantasy");
        Assert.Throws<InvalidOperationException>(() => genres.UpdateGenre(genre.Id, "Classic"));
        genres.UpdateGenre(genre.Id, " History ");
        Assert.Equal("History", genres.GetGenre(genre.Id)!.Name);
        genres.DeleteGenre(genre.Id);
        Assert.Single(genres.GetAllGenres());
    }

    [Fact]
    public void CannotDeleteGenreUntilItsBooksAreRemoved()
    {
        var book = books.AddBook("Dune", "Herbert", 1965, 1, 1);
        Assert.Throws<InvalidOperationException>(() => genres.DeleteGenre(1));
        books.DeleteBook(book.Id);
        genres.DeleteGenre(1);
        Assert.Empty(genres.GetAllGenres());
    }
}
