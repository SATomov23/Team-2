using SchoolLibrary.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Services;

public record LoanListItem(Loan Loan, int DaysOverdue);

public class LoanService(ILibraryRepository repository, TimeProvider? clock = null)
{
    private const int LoanPeriodDays = 14;
    private const int MaxActiveLoans = 3;
    private DateTime Today => (clock ?? TimeProvider.System).GetLocalNow().Date;

    public Loan BorrowBook(int bookId, int readerId)
    {
        var loan = new Loan { BookId = bookId, ReaderId = readerId };
        repository.Write(() =>
        {
            var today = Today;
            var book = repository.Books.SingleOrDefault(b => b.Id == bookId && !b.IsArchived)
                ?? throw new KeyNotFoundException("Книгата не е намерена.");
            if (!repository.Readers.Any(r => r.Id == readerId && !r.IsArchived))
                throw new KeyNotFoundException("Читателят не е намерен.");

            var active = repository.Loans.Where(l => l.ReturnDate == null);
            if (active.Count(l => l.BookId == bookId) >= book.TotalCopies)
                throw new InvalidOperationException("Няма свободно копие.");

            var current = active.Where(l => l.ReaderId == readerId);
            if (current.Count() >= MaxActiveLoans)
                throw new InvalidOperationException("Читателят вече има три активни заемания.");
            if (current.Any(l => l.DueDate < today))
                throw new InvalidOperationException("Читателят има просрочена книга.");

            string title = book.Title.ToUpper();
            var borrowedBooks = current.Join(repository.Books, l => l.BookId, b => b.Id, (l, b) => b);
            if (borrowedBooks.Any(b => b.Title.ToUpper() == title))
                throw new InvalidOperationException("Читателят вече е заел това заглавие.");

            loan.LoanDate = today;
            loan.DueDate = today.AddDays(LoanPeriodDays);
            repository.Add(loan);
        });
        return loan;
    }

    public void ReturnBook(int loanId)
    {
        repository.Write(() =>
        {
            var loan = repository.Loans.SingleOrDefault(l => l.Id == loanId)
                ?? throw new KeyNotFoundException("Заемането не е намерено.");
            if (loan.ReturnDate != null)
                throw new InvalidOperationException("Книгата вече е върната.");

            loan.ReturnDate = Today;
        });
    }

    public IReadOnlyList<LoanListItem> GetLoans(LoanFilter filter = LoanFilter.All)
    {
        var today = Today;
        var loans = repository.Loans;
        var filtered = filter switch
        {
            LoanFilter.All => loans,
            LoanFilter.Active => loans.Where(l => l.ReturnDate == null),
            LoanFilter.Overdue => loans.Where(l => l.ReturnDate == null && l.DueDate < today),
            _ => throw new ArgumentOutOfRangeException(nameof(filter))
        };

        return filtered.Include(l => l.Book).Include(l => l.Reader)
            .OrderBy(l => l.DueDate).ThenBy(l => l.Id)
            .AsEnumerable()
            .Select(l => new LoanListItem(l, l.ReturnDate == null ? Math.Max(0, (today - l.DueDate.Date).Days) : 0))
            .ToList();
    }
}
