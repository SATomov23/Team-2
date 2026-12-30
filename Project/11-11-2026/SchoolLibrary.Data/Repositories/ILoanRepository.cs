using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data.Repositories;

public interface ILoanRepository
{
    List<Loan> GetLoans(LoanFilter filter, DateTime today);
    Loan? GetById(int id);
    void Add(Loan loan);
    void Update(Loan loan);
}
