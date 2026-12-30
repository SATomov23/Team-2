using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data.Repositories;

public interface ILibraryRepository
{
    IQueryable<Book> Books { get; }
    IQueryable<Genre> Genres { get; }
    IQueryable<Reader> Readers { get; }
    IQueryable<Loan> Loans { get; }

    void Add<T>(T entity) where T : class;
    void Remove<T>(T entity) where T : class;

    // Run the checks and save the changes in the same transaction.
    void Write(Action operation);
}
