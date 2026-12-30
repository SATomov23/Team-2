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
        Assert.True(genres.AddGenre("Classic").Success);
    }

    [Fact]
    public void BookCanBeAddedEditedAndDeleted()
    {
        var bookResult = books.AddBook(" Dune ", " Herbert ", 1965, 2, 1);
        Assert.True(bookResult.Success, bookResult.Message);
        var book = repository.Books.Single(item => item.Id == bookResult.Id);
        Assert.Equal("Dune", books.GetBook(book.Id)!.Title);
        Assert.Equal("Herbert", book.Author);
        var genreResult = genres.AddGenre("Science fiction");
        Assert.True(genreResult.Success, genreResult.Message);
        var genre = repository.Genres.Single(item => item.Id == genreResult.Id);
        Assert.True(books.UpdateBook(book.Id, "Foundation", "Asimov", 1951, 4, genre.Id).Success);
        Assert.Equal(("Foundation", "Asimov", 1951, 4, genre.Id),
            (book.Title, book.Author, book.Year, book.TotalCopies, book.GenreId));
        Assert.True(books.DeleteBook(book.Id).Success);
        Assert.Empty(books.GetCatalog());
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
        var result = books.AddBook(title, author, year, copies, genre);
        Assert.False(result.Success);
        Assert.False(string.IsNullOrWhiteSpace(result.Message));
        Assert.Null(result.Id);
        Assert.Empty(repository.Books);
    }

    [Fact]
    public void ActiveLoansProtectBooksAndReduceAvailability()
    {
        var bookResult = books.AddBook("Dune", "Herbert", 1965, 3, 1);
        Assert.True(bookResult.Success, bookResult.Message);
        var book = repository.Books.Single(item => item.Id == bookResult.Id);
        repository.Add(new Loan { BookId = book.Id });
        repository.Add(new Loan { BookId = book.Id });
        repository.Add(new Loan { BookId = book.Id, ReturnDate = DateTime.Today });
        Assert.Equal(1, books.GetAvailableCopies(book.Id));
        Assert.False(books.DeleteBook(book.Id).Success);
        Assert.False(books.UpdateBook(book.Id, "New", "A", 2000, 1, 1).Success);
        Assert.Equal("Dune", book.Title);
        Assert.Equal(3, book.TotalCopies);
    }

    [Fact]
    public void DeletingBookWithReturnedLoanArchivesItAndRetainsHistory()
    {
        var bookResult = books.AddBook("Dune", "Herbert", 1965, 1, 1);
        Assert.True(bookResult.Success, bookResult.Message);
        var book = repository.Books.Single(item => item.Id == bookResult.Id);
        var loan = new Loan { BookId = book.Id, ReturnDate = new DateTime(2026, 12, 1) };
        repository.Add(loan);

        Assert.True(books.DeleteBook(book.Id).Success);

        Assert.True(book.IsArchived);
        Assert.Null(books.GetBook(book.Id));
        Assert.Empty(books.GetCatalog());
        Assert.Same(loan, Assert.Single(repository.Loans));
    }

    [Fact]
    public void GenreNamesMustBeValidAndUnique()
    {
        Assert.False(genres.AddGenre(" ").Success);
        Assert.False(genres.AddGenre(new string('a', 51)).Success);
        Assert.False(genres.AddGenre(" classic ").Success);
        var genreResult = genres.AddGenre("Fantasy");
        Assert.True(genreResult.Success, genreResult.Message);
        var genre = repository.Genres.Single(item => item.Id == genreResult.Id);
        Assert.False(genres.UpdateGenre(genre.Id, "Classic").Success);
        Assert.True(genres.UpdateGenre(genre.Id, " History ").Success);
        Assert.Equal("History", genres.GetGenre(genre.Id)!.Name);
        Assert.True(genres.DeleteGenre(genre.Id).Success);
        Assert.Single(genres.GetAllGenres());
    }

    [Fact]
    public void CannotDeleteGenreUntilItsBooksAreRemoved()
    {
        var bookResult = books.AddBook("Dune", "Herbert", 1965, 1, 1);
        Assert.True(bookResult.Success, bookResult.Message);
        var book = repository.Books.Single(item => item.Id == bookResult.Id);
        var result = genres.DeleteGenre(1);
        Assert.False(result.Success);
        Assert.Contains("1 книга", result.Message);
        Assert.True(books.DeleteBook(book.Id).Success);
        Assert.True(genres.DeleteGenre(1).Success);
        Assert.Empty(genres.GetAllGenres());
    }

    [Fact]
    public void GenreDeletionCountsAllLinkedTitlesIncludingArchivedOnes()
    {
        repository.Add(new Book { GenreId = 1, TotalCopies = 3 });
        repository.Add(new Book { GenreId = 1, IsArchived = true });
        Assert.True(genres.AddGenre("Fantasy").Success);
        repository.Add(new Book { GenreId = 2 });

        var result = genres.DeleteGenre(1);

        Assert.False(result.Success);
        Assert.Contains("2 книги", result.Message);
        Assert.NotNull(genres.GetGenre(1));
    }

    [Fact]
    public void MissingBooksAndGenresReturnFailure()
    {
        Assert.False(books.UpdateBook(42, "Dune", "Herbert", 1965, 1, 1).Success);
        Assert.False(books.DeleteBook(42).Success);
        Assert.False(genres.UpdateGenre(42, "Mystery").Success);
        Assert.False(genres.DeleteGenre(42).Success);
        Assert.Single(repository.Genres);
        Assert.Empty(repository.Books);
    }
}
