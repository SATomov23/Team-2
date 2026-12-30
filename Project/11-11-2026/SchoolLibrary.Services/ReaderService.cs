using SchoolLibrary.Data.Repositories;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Services;

public record ReaderProfile(Reader Reader, IReadOnlyList<Loan> ActiveLoans, IReadOnlyList<Loan> History);

public class ReaderService(ILibraryRepository repository)
{
    public IReadOnlyList<Reader> GetAllReaders() =>
        repository.Readers.Where(r => !r.IsArchived).Include(r => r.Loans).OrderBy(r => r.Grade)
            .ThenBy(r => r.LastName).ThenBy(r => r.FirstName).ThenBy(r => r.Id).ToList();

    public Reader? GetReader(int id) => repository.Readers.SingleOrDefault(r => r.Id == id && !r.IsArchived);

    public ReaderProfile GetProfile(int id)
    {
        var reader = FindReader(id);
        var loans = repository.Loans
            .Include(l => l.Book)
            .Where(l => l.ReaderId == id)
            .OrderByDescending(l => l.LoanDate)
            .ThenByDescending(l => l.Id)
            .ToList();

        return new ReaderProfile(reader,
            loans.Where(l => l.ReturnDate == null).OrderBy(l => l.DueDate).ToList(),
            loans.Where(l => l.ReturnDate != null).OrderByDescending(l => l.ReturnDate).ToList());
    }

    public Reader AddReader(string firstName, string lastName, string grade, string? email = null)
    {
        var reader = new Reader();
        SetDetails(reader, firstName, lastName, grade, email);
        repository.Write(() => repository.Add(reader));
        return reader;
    }

    public void UpdateReader(int id, string firstName, string lastName, string grade, string? email = null)
    {
        repository.Write(() => SetDetails(FindReader(id), firstName, lastName, grade, email));
    }

    public void DeleteReader(int id)
    {
        repository.Write(() =>
        {
            var reader = FindReader(id);
            if (repository.Loans.Any(l => l.ReaderId == id && l.ReturnDate == null))
                throw new InvalidOperationException("Не може да се изтрие читател с невърнати книги.");

            if (repository.Loans.Any(loan => loan.ReaderId == id))
                reader.IsArchived = true;
            else
                repository.Remove(reader);
        });
    }

    private Reader FindReader(int id) =>
        GetReader(id) ?? throw new KeyNotFoundException("Читателят не е намерен.");

    private static void SetDetails(Reader reader, string firstName, string lastName, string grade, string? email)
    {
        firstName = Validation.Required(firstName, "Името", 50);
        lastName = Validation.Required(lastName, "Фамилията", 50);
        grade = Validation.Required(grade, "Класът", 5);
        email = string.IsNullOrWhiteSpace(email) ? null : email.Trim();
        if (email != null && (email.Length > 256 || !new EmailAddressAttribute().IsValid(email)))
            throw new ArgumentException("Невалиден имейл адрес.", nameof(email));

        reader.FirstName = firstName;
        reader.LastName = lastName;
        reader.Grade = grade.ToUpperInvariant();
        reader.Email = email;
    }
}
