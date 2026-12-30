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
    public void ArchivedBooksAndReadersCannotBeUsedForNewLoans()
    {
        repository.Books.Single(b => b.Id == 1).IsArchived = true;
        repository.Readers.Single(r => r.Id == 2).IsArchived = true;
        Assert.False(service.BorrowBook(1, 1).Success);
        Assert.False(service.BorrowBook(2, 2).Success);
        Assert.Empty(repository.Loans);
    }

    [Fact]
    public void LoanIsDueAfterFourteenCalendarDays()
    {
        var loanResult = service.BorrowBook(1, 1);
        Assert.True(loanResult.Success, loanResult.Message);
        var loan = repository.Loans.Single(item => item.Id == loanResult.Id);
        Assert.Equal(new DateTime(2026, 12, 20), loan.LoanDate);
        Assert.Equal(new DateTime(2027, 1, 3), loan.DueDate);
        Assert.Equal(14, LoanService.LoanDays);
        Assert.Equal(loan.DueDate, loanResult.DueDate);
        Assert.Null(loan.ReturnDate);
        Assert.Equal(1, new BookService(repository).GetAvailableCopies(1));
    }

    [Theory]
    [InlineData(9, 1)]
    [InlineData(1, 9)]
    public void MissingBookOrReaderIsRejected(int book, int reader)
    {
        Assert.False(service.BorrowBook(book, reader).Success);
        Assert.Empty(repository.Loans);
    }

    [Fact]
    public void AnotherReaderCannotTakeAnUnavailableCopy()
    {
        Assert.True(service.BorrowBook(2, 1).Success);
        var result = service.BorrowBook(2, 2);
        Assert.False(result.Success);
        Assert.Contains("Няма свободно копие", result.Message);
        Assert.Null(result.Id);
        Assert.Null(result.DueDate);
        Assert.Single(repository.Loans);
    }

    [Fact]
    public void AReaderCannotTakeTheSameTitleTwiceEvenWithMoreCopies()
    {
        Assert.True(service.BorrowBook(1, 1).Success);
        var rejected = service.BorrowBook(1, 1);
        Assert.False(rejected.Success);
        Assert.Contains("вече е заел", rejected.Message);
        repository.Add(new Book { Title = "BOOK 1", TotalCopies = 3 });
        Assert.False(service.BorrowBook(5, 1).Success);
        Assert.True(service.BorrowBook(1, 2).Success);
        Assert.Equal(0, new BookService(repository).GetAvailableCopies(1));
    }

    [Fact]
    public void FourthActiveLoanIsBlockedUntilOneIsReturned()
    {
        var firstResult = service.BorrowBook(1, 1);
        Assert.True(firstResult.Success, firstResult.Message);
        var first = repository.Loans.Single(item => item.Id == firstResult.Id);
        Assert.True(service.BorrowBook(2, 1).Success);
        Assert.True(service.BorrowBook(3, 1).Success);
        var rejected = service.BorrowBook(4, 1);
        Assert.False(rejected.Success);
        Assert.Contains("3 активни заемания", rejected.Message);
        Assert.Equal(LoanService.MaxActiveLoans, repository.Loans.Count());
        Assert.True(service.ReturnBook(first.Id).Success);
        Assert.True(service.BorrowBook(4, 1).Success);
        Assert.Equal(3, service.GetLoans(LoanFilter.Active).Count);
        Assert.Equal(4, service.GetLoans().Count);
    }

    [Fact]
    public void DueTodayIsAllowedButAnOverdueLoanBlocksBorrowing()
    {
        var firstResult = service.BorrowBook(1, 1);
        Assert.True(firstResult.Success, firstResult.Message);
        var first = repository.Loans.Single(item => item.Id == firstResult.Id);
        clock.AdvanceDays(14);
        Assert.Empty(service.GetLoans(LoanFilter.Overdue));
        Assert.True(service.BorrowBook(2, 1).Success);
        clock.AdvanceDays(2);
        var rejected = service.BorrowBook(3, 1);
        Assert.False(rejected.Success);
        Assert.Contains("просрочена", rejected.Message);
        var overdue = Assert.Single(service.GetLoans(LoanFilter.Overdue));
        Assert.Equal(first.Id, overdue.Loan.Id);
        Assert.Equal(2, overdue.DaysOverdue);
        Assert.True(service.ReturnBook(first.Id).Success);
        Assert.Empty(service.GetLoans(LoanFilter.Overdue));
        Assert.True(service.BorrowBook(3, 1).Success);
    }

    [Fact]
    public void ReturnOnlyAffectsSelectedLoanAndAllowsReborrowing()
    {
        var firstResult = service.BorrowBook(1, 1);
        Assert.True(firstResult.Success, firstResult.Message);
        var first = repository.Loans.Single(item => item.Id == firstResult.Id);
        var secondResult = service.BorrowBook(1, 2);
        Assert.True(secondResult.Success, secondResult.Message);
        var second = repository.Loans.Single(item => item.Id == secondResult.Id);
        clock.AdvanceDays(3);
        Assert.True(service.ReturnBook(first.Id).Success);
        Assert.Equal(new DateTime(2026, 12, 23), first.ReturnDate);
        Assert.Null(second.ReturnDate);
        Assert.False(service.ReturnBook(first.Id).Success);
        Assert.False(service.ReturnBook(99).Success);
        Assert.True(service.BorrowBook(1, 1).Success);
        Assert.Equal(2, service.GetLoans(LoanFilter.Active).Count);
    }
}
