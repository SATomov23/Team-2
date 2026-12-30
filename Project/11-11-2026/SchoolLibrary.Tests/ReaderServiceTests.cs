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
        var readerResult = service.AddReader(" Ada ", "Lovelace", "11A", "  ");
        Assert.True(readerResult.Success, readerResult.Message);
        var reader = repository.Readers.Single(item => item.Id == readerResult.Id);
        Assert.Null(reader.Email);
        Assert.Equal("Ada Lovelace", reader.FullName);
        Assert.True(service.UpdateReader(reader.Id, "Grace", "Hopper", "11B", " grace@example.com ").Success);
        Assert.Equal("Grace Hopper", service.GetReader(reader.Id)!.FullName);
        Assert.Equal("11B", reader.Grade);
        Assert.Equal("grace@example.com", reader.Email);
        Assert.True(service.DeleteReader(reader.Id).Success);
        Assert.Empty(service.GetAllReaders());
        Assert.Null(service.GetReader(reader.Id));
    }

    [Theory]
    [InlineData(" ", "Lovelace", "11A", null)]
    [InlineData("Ada", "", "11A", null)]
    [InlineData("Ada", "Lovelace", " ", null)]
    [InlineData("Ada", "Lovelace", "123456", null)]
    [InlineData("Ada", "Lovelace", "11A", "bad-email")]
    public void InvalidReaderIsRejected(string first, string last, string grade, string? email)
    {
        Assert.False(service.AddReader(first, last, grade, email).Success);
        Assert.Empty(service.GetAllReaders());
    }

    [Fact]
    public void DeletingReaderWithReturnedLoanArchivesThemAndRetainsHistory()
    {
        var readerResult = service.AddReader("Ada", "Lovelace", "11A");
        Assert.True(readerResult.Success, readerResult.Message);
        var reader = repository.Readers.Single(item => item.Id == readerResult.Id);
        var loan = new Loan { ReaderId = reader.Id, ReturnDate = new DateTime(2026, 12, 1) };
        repository.Add(loan);

        Assert.True(service.DeleteReader(reader.Id).Success);

        Assert.True(reader.IsArchived);
        Assert.Null(service.GetReader(reader.Id));
        Assert.Empty(service.GetAllReaders());
        Assert.Same(loan, Assert.Single(repository.Loans));
    }

    [Fact]
    public void ProfileSeparatesActiveAndReturnedLoansForOneReader()
    {
        var readerResult = service.AddReader("Ada", "Lovelace", "11A");
        Assert.True(readerResult.Success, readerResult.Message);
        var reader = repository.Readers.Single(item => item.Id == readerResult.Id);
        var active = new Loan { ReaderId = reader.Id, BookId = 1 };
        var returned = new Loan { ReaderId = reader.Id, BookId = 2, ReturnDate = DateTime.Today };
        repository.Add(active);
        repository.Add(returned);
        repository.Add(new Loan { ReaderId = 42, BookId = 3 });

        var profile = service.GetProfile(reader.Id);

        Assert.Same(active, Assert.Single(profile.ActiveLoans));
        Assert.Same(returned, Assert.Single(profile.History));
        var result = service.DeleteReader(reader.Id);
        Assert.False(result.Success);
        Assert.Contains("1 невърната книга", result.Message);
        Assert.Single(service.GetAllReaders());
    }

    [Fact]
    public void ReaderDeletionCountsOnlyTheirOutstandingBooks()
    {
        Assert.True(service.AddReader("Ada", "Lovelace", "11A").Success);
        repository.Add(new Loan { ReaderId = 1, BookId = 1 });
        repository.Add(new Loan { ReaderId = 1, BookId = 2 });
        repository.Add(new Loan { ReaderId = 1, BookId = 3, ReturnDate = DateTime.Today });
        repository.Add(new Loan { ReaderId = 2, BookId = 4 });

        var result = service.DeleteReader(1);
        Assert.False(result.Success);
        Assert.Contains("2 невърнати книги", result.Message);
        Assert.NotNull(service.GetReader(1));
    }

    [Fact]
    public void FailedUpdatePreservesReaderDetails()
    {
        Assert.True(service.AddReader("Ada", "Lovelace", "11A").Success);
        var result = service.UpdateReader(1, "Grace", "Hopper", "11B", "invalid");
        Assert.False(result.Success);
        Assert.Contains("имейл", result.Message);
        Assert.Equal("Ada Lovelace", service.GetReader(1)!.FullName);
        Assert.False(service.UpdateReader(99, "Grace", "Hopper", "11B").Success);
        Assert.False(service.DeleteReader(99).Success);
    }
}
