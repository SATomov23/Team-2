using SchoolLibrary.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Services;

public class GenreService(ILibraryRepository repository)
{
    public IReadOnlyList<Genre> GetAllGenres() =>
        repository.Genres.Include(g => g.Books.Where(book => !book.IsArchived)).OrderBy(g => g.Name).ToList();

    public Genre? GetGenre(int id) => repository.Genres.SingleOrDefault(g => g.Id == id);

    public OperationResult AddGenre(string name) => SaveGenre(null, name);

    public OperationResult UpdateGenre(int id, string name) => SaveGenre(id, name);

    private OperationResult SaveGenre(int? id, string name)
    {
        var error = Validation.RequiredError(name, "Името на жанра", 50);
        if (error != null)
            return OperationResult.Fail(error);

        Genre? genre = null;
        return repository.WriteResult(() =>
        {
            genre = id.HasValue ? GetGenre(id.Value) : new Genre();
            if (genre == null)
                return OperationResult.Fail("Жанрът не е намерен.");
            string normalized = name.Trim().ToUpper();
            if (repository.Genres.Any(g => g.Id != id && g.Name.ToUpper() == normalized))
                return OperationResult.Fail("Вече има такъв жанр.");

            genre.Name = name.Trim();
            if (!id.HasValue)
                repository.Add(genre);

            return OperationResult.Ok("Жанрът е запазен.");
        }, () => genre?.Id);
    }

    public OperationResult DeleteGenre(int id)
    {
        return repository.WriteResult(() =>
        {
            var genre = GetGenre(id);
            if (genre == null)
                return OperationResult.Fail("Жанрът не е намерен.");

            // Archived books also reference the genre and prevent deletion.
            int count = repository.Books.Count(b => b.GenreId == id);
            if (count > 0)
            {
                string books = count == 1 ? "1 книга" : $"{count} книги";
                return OperationResult.Fail($"Жанрът не може да се изтрие. Към него има {books} (включително архивираните).");
            }

            repository.Remove(genre);
            return OperationResult.Ok("Жанрът е изтрит.");
        });
    }
}
