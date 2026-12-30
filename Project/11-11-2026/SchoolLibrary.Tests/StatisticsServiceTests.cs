using SchoolLibrary.Data.Models;
using SchoolLibrary.Services;

namespace SchoolLibrary.Tests;

public class StatisticsServiceTests
{
    private readonly FakeLibraryRepository repository = new();
    private readonly FixedClock clock = new();

    [Fact]
    public void EmptyLibraryHasZeroCountsAndEmptyLists()
    {
        var result = new StatisticsService(repository, clock).GetDashboard();
        Assert.Equal((0, 0, 0, 0), (result.TotalBooks, result.TotalReaders, result.ActiveLoans, result.OverdueLoans));
        Assert.Empty(result.TopBooks);
        Assert.Empty(result.TopReaders);
        Assert.Empty(result.DueSoon);
    }

    [Fact]
    public void DashboardUsesAllLoansForRankingsAndOnlyOpenLoansForDeadlines()
    {
        var today = clock.GetLocalNow().Date;
        for (int i = 1; i <= 6; i++)
        {
            repository.Add(new Book { Title = $"Book {i}", TotalCopies = 2 });
            repository.Add(new Reader { FirstName = "Reader", LastName = i.ToString() });
            repository.Add(new Loan { BookId = i, ReaderId = i, DueDate = today.AddDays(i - 2) });
        }
        repository.Add(new Loan { BookId = 6, ReaderId = 5, DueDate = today.AddDays(1), ReturnDate = today });
        repository.Add(new Loan { BookId = 6, ReaderId = 5, DueDate = today.AddDays(-1), ReturnDate = today });

        var result = new StatisticsService(repository, clock).GetDashboard();

        Assert.Equal(6, result.TotalBooks);
        Assert.Equal(6, result.TotalReaders);
        Assert.Equal(6, result.ActiveLoans);
        Assert.Equal(1, result.OverdueLoans);
        Assert.Equal(new[] { 3, 4, 5 }, result.DueSoon.Select(l => l.BookId));
        Assert.Equal(5, result.TopBooks.Count);
        Assert.Equal(new LoanRanking(6, "Book 6", 3), result.TopBooks[0]);
        Assert.Equal(new LoanRanking(5, "Reader 5", 3), result.TopReaders[0]);
    }
}
