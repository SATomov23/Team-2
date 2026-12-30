using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data.Repositories;

public class EfStatsRepository(LibraryDbContext context) : IStatsRepository
{
    public DashboardStats GetStats(DateTime today, int dueSoonDays)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(dueSoonDays);
        var date = today.Date;
        var endExclusive = date.AddDays(dueSoonDays + 1d);
        var activeLoans = context.Loans.AsNoTracking().Where(loan => loan.ReturnDate == null);

        var topBooks = context.Loans
            .GroupBy(loan => new { loan.BookId, loan.Book.Title })
            .Select(group => new { Id = group.Key.BookId, Name = group.Key.Title, Count = group.Count() })
            .OrderByDescending(book => book.Count)
            .ThenBy(book => book.Name)
            .ThenBy(book => book.Id)
            .Take(5)
            .Select(book => new NameCount(book.Name, book.Count))
            .ToList();

        var topReaders = context.Loans
            .GroupBy(loan => new { loan.ReaderId, loan.Reader.FirstName, loan.Reader.LastName })
            .Select(group => new
            {
                Id = group.Key.ReaderId,
                Name = group.Key.FirstName + " " + group.Key.LastName,
                Count = group.Count()
            })
            .OrderByDescending(reader => reader.Count)
            .ThenBy(reader => reader.Name)
            .ThenBy(reader => reader.Id)
            .Take(3)
            .Select(reader => new NameCount(reader.Name, reader.Count))
            .ToList();

        return new DashboardStats
        {
            TotalBooks = context.Books.Count(book => !book.IsArchived),
            TotalCopies = context.Books.Where(book => !book.IsArchived).Sum(book => (long)book.TotalCopies),
            TotalReaders = context.Readers.Count(reader => !reader.IsArchived),
            ActiveLoans = activeLoans.Count(),
            OverdueLoans = activeLoans.Count(loan => loan.DueDate < date),
            TopBooks = topBooks,
            TopReaders = topReaders,
            DueSoonLoans = activeLoans
                .Where(loan => loan.DueDate >= date && loan.DueDate < endExclusive)
                .Include(loan => loan.Book)
                .Include(loan => loan.Reader)
                .OrderBy(loan => loan.DueDate)
                .ThenBy(loan => loan.Id)
                .ToList()
        };
    }
}
