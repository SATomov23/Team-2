using SchoolLibrary.Data.Models;
using SchoolLibrary.Services;

namespace SchoolLibrary.Tests;

public class CatalogTests
{
    private readonly FakeLibraryRepository repository = new();
    private readonly BookService books;

    public CatalogTests()
    {
        books = new BookService(repository);
        var genres = new GenreService(repository);
        Assert.True(genres.AddGenre("Science fiction").Success);
        Assert.True(genres.AddGenre("Mystery").Success);
        Assert.True(books.AddBook("Dune", "Herbert", 1965, 2, 1).Success);
        Assert.True(books.AddBook("Foundation", "Asimov", 1951, 1, 1).Success);
        Assert.True(books.AddBook("The Caves of Steel", "Asimov", 1954, 1, 2).Success);
        repository.Add(new Loan { BookId = 1 });
        repository.Add(new Loan { BookId = 1, ReturnDate = DateTime.Today });
        repository.Add(new Loan { BookId = 2 });
    }

    [Fact]
    public void SearchGenreAndAvailabilityAreCombinedBeforeSorting()
    {
        var book = Assert.Single(books.GetCatalog("  ASIM ", 1, false));
        Assert.Equal("Foundation", book.Title);
        Assert.Equal("Science fiction", book.GenreName);
        Assert.Equal(0, book.AvailableCopies);
        Assert.Empty(books.GetCatalog("Asimov", 1, true));
        Assert.Equal(1, Assert.Single(books.GetCatalog("dUn", available: true)).AvailableCopies);
        Assert.Equal(2, books.GetCatalog("asimov").Count);
    }

    [Theory]
    [InlineData(BookSort.Title, 1, 2, 3)]
    [InlineData(BookSort.Year, 2, 3, 1)]
    [InlineData(BookSort.Author, 2, 3, 1)]
    public void CatalogSupportsEachSortOrder(BookSort sort, int first, int second, int third)
    {
        var result = books.GetCatalog(" ", sort: sort);
        Assert.Equal(new[] { first, second, third }, result.Select(b => b.Id));
    }
}
