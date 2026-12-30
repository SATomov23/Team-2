using SchoolLibrary.Data.Models;
using SchoolLibrary.Services;

namespace SchoolLibrary.Tests;

public class ReaderServiceTests
{
    private readonly FakeLibraryRepository repository = new();
    private readonly ReaderService service;

    public ReaderServiceTests() => service = new ReaderService(repository);

    [Fact]
    public void ReaderCanBeAddedUpdatedAndDeleted()
    {
        var reader = service.AddReader(" Ada ", "Lovelace", "11A", "  ");
        Assert.Null(reader.Email);
        Assert.Equal("Ada Lovelace", reader.FullName);
        service.UpdateReader(reader.Id, "Grace", "Hopper", "11B", " grace@example.com ");
        Assert.Equal("Grace Hopper", service.GetReader(reader.Id)!.FullName);
        Assert.Equal("11B", reader.Grade);
        Assert.Equal("grace@example.com", reader.Email);
        service.DeleteReader(reader.Id);
        Assert.Empty(service.GetAllReaders());
        Assert.Throws<KeyNotFoundException>(() => service.GetProfile(reader.Id));
    }

    [Theory]
    [InlineData(" ", "Lovelace", "11A", null)]
    [InlineData("Ada", "", "11A", null)]
    [InlineData("Ada", "Lovelace", " ", null)]
    [InlineData("Ada", "Lovelace", "123456", null)]
    [InlineData("Ada", "Lovelace", "11A", "bad-email")]
    public void InvalidReaderIsRejected(string first, string last, string grade, string? email)
    {
        Assert.Throws<ArgumentException>(() => service.AddReader(first, last, grade, email));
        Assert.Empty(service.GetAllReaders());
    }

    [Fact]
    public void DeletingReaderWithReturnedLoanArchivesThemAndRetainsHistory()
    {
        var reader = service.AddReader("Ada", "Lovelace", "11A");
        var loan = new Loan { ReaderId = reader.Id, ReturnDate = new DateTime(2026, 12, 1) };
        repository.Add(loan);

        service.DeleteReader(reader.Id);

        Assert.True(reader.IsArchived);
        Assert.Null(service.GetReader(reader.Id));
        Assert.Empty(service.GetAllReaders());
        Assert.Same(loan, Assert.Single(repository.Loans));
    }

    [Fact]
    public void ProfileSeparatesActiveAndReturnedLoansForOneReader()
    {
        var reader = service.AddReader("Ada", "Lovelace", "11A");
        var active = new Loan { ReaderId = reader.Id, BookId = 1 };
        var returned = new Loan { ReaderId = reader.Id, BookId = 2, ReturnDate = DateTime.Today };
        repository.Add(active);
        repository.Add(returned);
        repository.Add(new Loan { ReaderId = 42, BookId = 3 });

        var profile = service.GetProfile(reader.Id);

        Assert.Same(active, Assert.Single(profile.ActiveLoans));
        Assert.Same(returned, Assert.Single(profile.History));
        Assert.Throws<InvalidOperationException>(() => service.DeleteReader(reader.Id));
        Assert.Single(service.GetAllReaders());
    }
}
