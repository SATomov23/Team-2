using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data.Repositories;

public class EfGenreRepository(LibraryDbContext context) : IGenreRepository
{
    public List<Genre> GetAll() => context.Genres
        .AsNoTracking()
        .Include(genre => genre.Books.Where(book => !book.IsArchived))
        .OrderBy(genre => genre.Name)
        .ToList();

    public Genre? GetById(int id) => context.Genres
        .Include(genre => genre.Books.Where(book => !book.IsArchived))
        .FirstOrDefault(genre => genre.Id == id);

    public bool NameExists(string name, int? exceptId = null)
    {
        string normalized = name?.Trim() ?? "";
        return context.Genres.Any(genre => genre.Name == normalized && genre.Id != exceptId);
    }

    public void Add(Genre genre)
    {
        context.Genres.Add(genre);
        context.SaveChanges();
    }

    public void Update(Genre genre)
    {
        context.Entry(genre).State = EntityState.Modified;
        context.SaveChanges();
    }

    public void Delete(Genre genre)
    {
        context.Genres.Remove(genre);
        context.SaveChanges();
    }
}
