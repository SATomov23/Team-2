using System.Data;
using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data;
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Services;

internal sealed class LibraryRepository(LibraryDbContext context) : ILibraryRepository
{
    public IQueryable<Book> Books => context.Books;
    public IQueryable<Genre> Genres => context.Genres;
    public IQueryable<Reader> Readers => context.Readers;
    public IQueryable<Loan> Loans => context.Loans;

    public void Add<T>(T entity) where T : class => context.Set<T>().Add(entity);
    public void Remove<T>(T entity) where T : class => context.Set<T>().Remove(entity);

    public void Write(Action operation)
    {
        // A concurrent request must not borrow the last copy twice.
        using var transaction = context.Database.BeginTransaction(IsolationLevel.Serializable);
        try
        {
            operation();
            context.SaveChanges();
            transaction.Commit();
        }
        catch
        {
            context.ChangeTracker.Clear();
            throw;
        }
    }
}
