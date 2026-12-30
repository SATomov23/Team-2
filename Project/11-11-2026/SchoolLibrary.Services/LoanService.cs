using SchoolLibrary.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Services;

public record LoanListItem(Loan Loan, int DaysOverdue);

public class LoanService(ILibraryRepository repository, TimeProvider? clock = null)
{
    public const int LoanDays = 14;
    public const int MaxActiveLoans = 3;
    private DateTime Today => (clock ?? TimeProvider.System).GetLocalNow().Date;

    public OperationResult BorrowBook(int bookId, int readerId)
    {
        var loan = new Loan { BookId = bookId, ReaderId = readerId };
        return repository.WriteResult(() =>
        {
            var today = Today;
            var book = repository.Books.SingleOrDefault(b => b.Id == bookId && !b.IsArchived);
            if (book == null)
                return OperationResult.Fail("Книгата не е намерена.");
            if (!repository.Readers.Any(r => r.Id == readerId && !r.IsArchived))
                return OperationResult.Fail("Читателят не е намерен.");

            var active = repository.Loans.Where(l => l.ReturnDate == null);
            if (active.Count(l => l.BookId == bookId) >= book.TotalCopies)
                return OperationResult.Fail("Няма свободно копие.");

            var current = active.Where(l => l.ReaderId == readerId);
            if (current.Count() >= MaxActiveLoans)
                return OperationResult.Fail($"Читателят вече има {MaxActiveLoans} активни заемания.");
            if (current.Any(l => l.DueDate < today))
                return OperationResult.Fail("Читателят има просрочена книга.");

            string title = book.Title.ToUpper();
            var borrowedBooks = current.Join(repository.Books, l => l.BookId, b => b.Id, (l, b) => b);
            if (borrowedBooks.Any(b => b.Title.ToUpper() == title))
                return OperationResult.Fail("Читателят вече е заел това заглавие.");

            loan.LoanDate = today;
            loan.DueDate = today.AddDays(LoanDays);
            repository.Add(loan);
            return OperationResult.Ok("Заемането е записано.", dueDate: loan.DueDate);
        }, () => loan.Id);
    }

    public OperationResult ReturnBook(int loanId)
    {
        return repository.WriteResult(() =>
        {
            var loan = repository.Loans.SingleOrDefault(l => l.Id == loanId);
            if (loan == null)
                return OperationResult.Fail("Заемането не е намерено.");
            if (loan.ReturnDate != null)
                return OperationResult.Fail("Книгата вече е върната.");

            loan.ReturnDate = Today;
            return OperationResult.Ok("Връщането е записано.");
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
