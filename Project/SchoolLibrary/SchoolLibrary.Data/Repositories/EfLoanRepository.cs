using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data.Repositories;

public class EfLoanRepository(LibraryDbContext context) : ILoanRepository
{
    public List<Loan> GetLoans(LoanFilter filter, DateTime today)
    {
        var date = today.Date;
        var query = WithDetails().AsNoTracking();
        query = filter switch
        {
            LoanFilter.Active => query.Where(loan => loan.ReturnDate == null),
            LoanFilter.Overdue => query.Where(loan => loan.ReturnDate == null && loan.DueDate < date),
            LoanFilter.All => query,
            _ => throw new ArgumentOutOfRangeException(nameof(filter))
        };

        return query.OrderBy(loan => loan.DueDate).ThenBy(loan => loan.Id).ToList();
    }

    public Loan? GetById(int id) => WithDetails().FirstOrDefault(loan => loan.Id == id);

    public void Add(Loan loan)
    {
        context.Loans.Add(loan);
        context.SaveChanges();
    }

    public void Update(Loan loan)
    {
        context.Entry(loan).Property(item => item.ReturnDate).IsModified = true;
        context.SaveChanges();
    }

    private IQueryable<Loan> WithDetails() => context.Loans
        .Include(loan => loan.Book)
        .Include(loan => loan.Reader);
}
