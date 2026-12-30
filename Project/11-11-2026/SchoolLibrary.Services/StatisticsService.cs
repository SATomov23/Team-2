using SchoolLibrary.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Services;

public record LoanRanking(int Id, string Name, int LoanCount);

public record LibraryStatistics(
    int TotalBooks,
    int TotalReaders,
    int ActiveLoans,
    int OverdueLoans,
    IReadOnlyList<LoanRanking> TopBooks,
    IReadOnlyList<LoanRanking> TopReaders,
    IReadOnlyList<Loan> DueSoon);

public class StatisticsService(ILibraryRepository repository, TimeProvider? clock = null)
{
    public LibraryStatistics GetDashboard()
    {
        var today = (clock ?? TimeProvider.System).GetLocalNow().Date;
        var tomorrow = today.AddDays(1);
        var end = tomorrow.AddDays(3);
        var active = repository.Loans.Where(l => l.ReturnDate == null);

        var dueSoon = active.Where(l => l.DueDate >= tomorrow && l.DueDate < end)
            .Include(l => l.Book).Include(l => l.Reader)
            .OrderBy(l => l.DueDate).ThenBy(l => l.Id).ToList();

        return new LibraryStatistics(
            repository.Books.Count(book => !book.IsArchived),
            repository.Readers.Count(reader => !reader.IsArchived),
            active.Count(),
            active.Count(l => l.DueDate < today),
            GetTopBooks(),
            GetTopReaders(),
            dueSoon);
    }

    private List<LoanRanking> GetTopBooks()
    {
        var counts = repository.Loans.GroupBy(l => l.BookId)
            .Select(g => new { Id = g.Key, Count = g.Count() });

        return (from count in counts
                join book in repository.Books on count.Id equals book.Id
                orderby count.Count descending, book.Title, book.Id
                select new LoanRanking(book.Id, book.Title, count.Count))
            .Take(5).ToList();
    }

    private List<LoanRanking> GetTopReaders()
    {
        var counts = repository.Loans.GroupBy(l => l.ReaderId)
            .Select(g => new { Id = g.Key, Count = g.Count() });

        return (from count in counts
                join reader in repository.Readers on count.Id equals reader.Id
                orderby count.Count descending, reader.LastName, reader.FirstName, reader.Id
                select new LoanRanking(reader.Id, reader.FirstName + " " + reader.LastName, count.Count))
            .Take(5).ToList();
    }
}
