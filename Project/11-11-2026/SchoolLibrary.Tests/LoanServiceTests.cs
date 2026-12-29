using SchoolLibrary.Data.Models;
using SchoolLibrary.Services;

namespace SchoolLibrary.Tests;

public class LoanServiceTests
{
    private readonly FakeLibraryRepository repository = new();
    private readonly FixedClock clock = new();
    private readonly LoanService service;

    public LoanServiceTests()
    {
        service = new LoanService(repository, clock);
        repository.Add(new Reader { FirstName = "Ada" });
        repository.Add(new Reader { FirstName = "Grace" });
        for (int i = 1; i <= 4; i++)
            repository.Add(new Book { Title = $"Book {i}", TotalCopies = i == 1 ? 2 : 1 });
    }

    [Fact]
    public void OriginalBookFormCannotGuessReaderOrReturnTheWrongCopy()
    {
        var books = new BookService(repository, service);
        books.BorrowBook(1);
        Assert.Empty(repository.Loans);
        books.BorrowBook(1, 1);
        books.BorrowBook(1, 2);
        books.ReturnBook(1);
        Assert.Equal(2, service.GetLoans(LoanFilter.Active).Count);
        service.ReturnBook(repository.Loans.First().Id);
        books.ReturnBook(1);
        Assert.Empty(service.GetLoans(LoanFilter.Active));
    }

    [Fact]
    public void LoanIsDueAfterFourteenCalendarDays()
    {
        var loan = service.BorrowBook(1, 1);
        Assert.Equal(new DateTime(2026, 12, 20), loan.LoanDate);
        Assert.Equal(new DateTime(2027, 1, 3), loan.DueDate);
        Assert.Null(loan.ReturnDate);
        Assert.Equal(1, new BookService(repository).GetAvailableCopies(1));
    }

    [Theory]
    [InlineData(9, 1)]
    [InlineData(1, 9)]
    public void MissingBookOrReaderIsRejected(int book, int reader)
    {
        Assert.Throws<KeyNotFoundException>(() => service.BorrowBook(book, reader));
        Assert.Empty(repository.Loans);
    }

    [Fact]
    public void AnotherReaderCannotTakeAnUnavailableCopy()
    {
        service.BorrowBook(2, 1);
        Assert.Throws<InvalidOperationException>(() => service.BorrowBook(2, 2));
        Assert.Single(repository.Loans);
    }

    [Fact]
    public void AReaderCannotTakeTheSameTitleTwiceEvenWithMoreCopies()
    {
        service.BorrowBook(1, 1);
        Assert.Throws<InvalidOperationException>(() => service.BorrowBook(1, 1));
        repository.Add(new Book { Title = "BOOK 1", TotalCopies = 3 });
        Assert.Throws<InvalidOperationException>(() => service.BorrowBook(5, 1));
        service.BorrowBook(1, 2);
        Assert.Equal(0, new BookService(repository).GetAvailableCopies(1));
    }

    [Fact]
    public void FourthActiveLoanIsBlockedUntilOneIsReturned()
    {
        var first = service.BorrowBook(1, 1);
        service.BorrowBook(2, 1);
        service.BorrowBook(3, 1);
        Assert.Throws<InvalidOperationException>(() => service.BorrowBook(4, 1));
        service.ReturnBook(first.Id);
        service.BorrowBook(4, 1);
        Assert.Equal(3, service.GetLoans(LoanFilter.Active).Count);
        Assert.Equal(4, service.GetLoans().Count);
    }

    [Fact]
    public void DueTodayIsAllowedButAnOverdueLoanBlocksBorrowing()
    {
        var first = service.BorrowBook(1, 1);
        clock.AdvanceDays(14);
        Assert.Empty(service.GetLoans(LoanFilter.Overdue));
        service.BorrowBook(2, 1);
        clock.AdvanceDays(2);
        Assert.Throws<InvalidOperationException>(() => service.BorrowBook(3, 1));
        var overdue = Assert.Single(service.GetLoans(LoanFilter.Overdue));
        Assert.Equal(first.Id, overdue.Loan.Id);
        Assert.Equal(2, overdue.DaysOverdue);
        service.ReturnBook(first.Id);
        Assert.Empty(service.GetLoans(LoanFilter.Overdue));
        service.BorrowBook(3, 1);
    }

    [Fact]
    public void ReturnOnlyAffectsSelectedLoanAndAllowsReborrowing()
    {
        var first = service.BorrowBook(1, 1);
        var second = service.BorrowBook(1, 2);
        clock.AdvanceDays(3);
        service.ReturnBook(first.Id);
        Assert.Equal(new DateTime(2026, 12, 23), first.ReturnDate);
        Assert.Null(second.ReturnDate);
        Assert.Throws<InvalidOperationException>(() => service.ReturnBook(first.Id));
        Assert.Throws<KeyNotFoundException>(() => service.ReturnBook(99));
        service.BorrowBook(1, 1);
        Assert.Equal(2, service.GetLoans(LoanFilter.Active).Count);
    }
}
