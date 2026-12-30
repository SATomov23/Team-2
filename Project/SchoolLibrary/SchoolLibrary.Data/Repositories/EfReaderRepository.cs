using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data.Repositories;

public class EfReaderRepository(LibraryDbContext context) : IReaderRepository
{
    public List<Reader> GetAll() => context.Readers
        .AsNoTracking()
        .Where(reader => !reader.IsArchived)
        .Include(reader => reader.Loans)
        .OrderBy(reader => reader.Grade)
        .ThenBy(reader => reader.LastName)
        .ThenBy(reader => reader.FirstName)
        .ThenBy(reader => reader.Id)
        .ToList();

    public Reader? GetById(int id) => context.Readers
        .Include(reader => reader.Loans)
        .ThenInclude(loan => loan.Book)
        .FirstOrDefault(reader => reader.Id == id && !reader.IsArchived);

    public void Add(Reader reader)
    {
        context.Readers.Add(reader);
        context.SaveChanges();
    }

    public void Update(Reader reader)
    {
        context.Entry(reader).State = EntityState.Modified;
        context.SaveChanges();
    }

    public void Delete(Reader reader)
    {
        new LibraryRepository(context).Write(() =>
        {
            if (context.Loans.Any(loan => loan.ReaderId == reader.Id && loan.ReturnDate == null))
                throw new InvalidOperationException("Не може да се изтрие читател с невърнати книги.");

            if (context.Loans.Any(loan => loan.ReaderId == reader.Id))
            {
                reader.IsArchived = true;
                context.Entry(reader).Property(item => item.IsArchived).IsModified = true;
            }
            else
            {
                context.Readers.Remove(reader);
            }
        });
    }
}
