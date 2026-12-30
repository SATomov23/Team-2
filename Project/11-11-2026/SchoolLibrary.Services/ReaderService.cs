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
        var reader = GetReader(id) ?? throw new KeyNotFoundException("Читателят не е намерен.");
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

    public OperationResult AddReader(string firstName, string lastName, string grade, string? email = null) =>
        SaveReader(null, firstName, lastName, grade, email);

    public OperationResult UpdateReader(int id, string firstName, string lastName, string grade, string? email = null) =>
        SaveReader(id, firstName, lastName, grade, email);

    private OperationResult SaveReader(int? id, string firstName, string lastName, string grade, string? email)
    {
        var error = Validation.RequiredError(firstName, "Името", 50)
            ?? Validation.RequiredError(lastName, "Фамилията", 50)
            ?? Validation.RequiredError(grade, "Класът", 5);
        if (error != null)
            return OperationResult.Fail(error);
        email = string.IsNullOrWhiteSpace(email) ? null : email.Trim();
        if (email != null && (email.Length > 256 || !new EmailAddressAttribute().IsValid(email)))
            return OperationResult.Fail("Невалиден имейл адрес.");

        Reader? reader = null;
        return repository.WriteResult(() =>
        {
            reader = id.HasValue ? GetReader(id.Value) : new Reader();
            if (reader == null)
                return OperationResult.Fail("Читателят не е намерен.");

            reader.FirstName = firstName.Trim();
            reader.LastName = lastName.Trim();
            reader.Grade = grade.Trim().ToUpperInvariant();
            reader.Email = email;
            if (!id.HasValue)
                repository.Add(reader);

            return OperationResult.Ok("Читателят е запазен.");
        }, () => reader?.Id);
    }

    public OperationResult DeleteReader(int id)
    {
        return repository.WriteResult(() =>
        {
            var reader = GetReader(id);
            if (reader == null)
                return OperationResult.Fail("Читателят не е намерен.");
            int count = repository.Loans.Count(l => l.ReaderId == id && l.ReturnDate == null);
            if (count > 0)
            {
                string books = count == 1 ? "1 невърната книга" : $"{count} невърнати книги";
                return OperationResult.Fail($"Читателят не може да се изтрие. Има {books}.");
            }

            if (repository.Loans.Any(loan => loan.ReaderId == id))
                reader.IsArchived = true;
            else
                repository.Remove(reader);

            return OperationResult.Ok("Читателят е изтрит.");
        });
    }
}
