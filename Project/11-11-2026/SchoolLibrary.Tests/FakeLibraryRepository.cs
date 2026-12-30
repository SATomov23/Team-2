using SchoolLibrary.Data.Repositories;
using SchoolLibrary.Data.Models;
using SchoolLibrary.Services;

namespace SchoolLibrary.Tests;

internal sealed class FakeLibraryRepository : ILibraryRepository
{
    private readonly List<Book> books = [];
    private readonly List<Genre> genres = [];
    private readonly List<Reader> readers = [];
    private readonly List<Loan> loans = [];
    private int nextBookId = 1, nextGenreId = 1, nextReaderId = 1, nextLoanId = 1;

    public IQueryable<Book> Books => books.AsQueryable();
    public IQueryable<Genre> Genres => genres.AsQueryable();
    public IQueryable<Reader> Readers => readers.AsQueryable();
    public IQueryable<Loan> Loans => loans.AsQueryable();

    public void Write(Action operation) => operation();

    public void Add<T>(T entity) where T : class
    {
        switch (entity)
        {
            case Book b: b.Id = nextBookId++; books.Add(b); break;
            case Genre g: g.Id = nextGenreId++; genres.Add(g); break;
            case Reader r: r.Id = nextReaderId++; readers.Add(r); break;
            case Loan l: l.Id = nextLoanId++; loans.Add(l); break;
            default: throw new NotSupportedException();
        }
    }

    public void Remove<T>(T entity) where T : class
    {
        switch (entity)
        {
            case Book b: books.Remove(b); break;
            case Genre g: genres.Remove(g); break;
            case Reader r: readers.Remove(r); break;
            case Loan l: loans.Remove(l); break;
            default: throw new NotSupportedException();
        }
    }
}
