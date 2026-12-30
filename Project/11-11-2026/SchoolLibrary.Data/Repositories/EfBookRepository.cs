using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data.Repositories;

public class EfBookRepository : IBookRepository
{
    private readonly LibraryDbContext _context;

    public EfBookRepository(LibraryDbContext context)
    {
        _context = context;
    }

    public List<BookListItem> GetList(BookFilter filter)
    {
        IQueryable<Book> query = _context.Books.AsNoTracking().Where(book => !book.IsArchived);

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            string term = filter.Search.Trim();
            query = query.Where(b => b.Title.Contains(term) || b.Author.Contains(term));
        }

        if (filter.GenreId is int genreId)
        {
            query = query.Where(book => book.GenreId == genreId);
        }

        if (filter.OnlyAvailable)
        {
            query = query.Where(book => book.Loans.Count(loan => loan.ReturnDate == null) < book.TotalCopies);
        }

        var sorted = filter.Sort?.Trim().ToLowerInvariant() switch
        {
            "author" => query.OrderBy(book => book.Author).ThenBy(book => book.Title),
            "year" => query.OrderByDescending(book => book.Year).ThenBy(book => book.Title),
            _ => query.OrderBy(book => book.Title)
        };

        return sorted.ThenBy(book => book.Id)
            .Select(b => new BookListItem
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                Year = b.Year,
                GenreName = b.Genre.Name,
                TotalCopies = b.TotalCopies,
                AvailableCopies = b.TotalCopies - b.Loans.Count(l => l.ReturnDate == null)
            })
            .ToList();
    }

    public Book? GetById(int id)
    {
        return _context.Books
            .Include(b => b.Genre)
            .FirstOrDefault(b => b.Id == id && !b.IsArchived);
    }

    public void Add(Book book)
    {
        _context.Books.Add(book);
        _context.SaveChanges();
    }

    public void Update(Book book)
    {
        _context.Entry(book).State = EntityState.Modified;
        _context.SaveChanges();
    }

    public void Delete(Book book)
    {
        new LibraryRepository(_context).Write(() =>
        {
            if (CountActiveLoans(book.Id) != 0)
                throw new InvalidOperationException("Не може да се изтрие книга с активно заемане.");

            if (_context.Loans.Any(loan => loan.BookId == book.Id))
            {
                book.IsArchived = true;
                _context.Entry(book).Property(item => item.IsArchived).IsModified = true;
            }
            else
            {
                _context.Books.Remove(book);
            }
        });
    }

    public int CountActiveLoans(int bookId) => _context.Loans
        .Count(loan => loan.BookId == bookId && loan.ReturnDate == null);
}
