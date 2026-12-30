using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data.Repositories;

public class EfReaderRepository(LibraryDbContext context) : IReaderRepository
{
    public List<Reader> GetAll() => context.Readers
        .AsNoTracking()
        .Include(reader => reader.Loans)
        .OrderBy(reader => reader.Grade)
        .ThenBy(reader => reader.LastName)
        .ThenBy(reader => reader.FirstName)
        .ThenBy(reader => reader.Id)
        .ToList();

    public Reader? GetById(int id) => context.Readers
        .Include(reader => reader.Loans)
        .ThenInclude(loan => loan.Book)
        .FirstOrDefault(reader => reader.Id == id);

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
        context.Readers.Remove(reader);
        context.SaveChanges();
    }
}
