using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data.Repositories;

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
        using var transaction = context.Database.BeginTransaction(IsolationLevel.Serializable);
        try
        {
            if (context.Database.IsSqlServer())
            {
                // Take the lock before reading availability so concurrent writes do not try
                // to upgrade shared row locks at the same time.
                var result = new SqlParameter("@result", SqlDbType.Int) { Direction = ParameterDirection.Output };
                context.Database.ExecuteSqlRaw(
                    """
                    EXEC @result = sys.sp_getapplock
                        @Resource = N'SchoolLibrary.Write',
                        @LockMode = N'Exclusive',
                        @LockOwner = N'Transaction',
                        @LockTimeout = 10000;
                    """, result);
                if (result.Value is not int status || status < 0)
                    throw new InvalidOperationException("Библиотеката обработва друга промяна. Опитайте отново.");
            }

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
