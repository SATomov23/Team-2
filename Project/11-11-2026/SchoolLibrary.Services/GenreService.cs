using SchoolLibrary.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Services;

public class GenreService(ILibraryRepository repository)
{
    public IReadOnlyList<Genre> GetAllGenres() =>
        repository.Genres.Include(g => g.Books.Where(book => !book.IsArchived)).OrderBy(g => g.Name).ToList();

    public Genre? GetGenre(int id) => repository.Genres.SingleOrDefault(g => g.Id == id);

    public Genre AddGenre(string name)
    {
        var genre = new Genre();
        repository.Write(() =>
        {
            genre.Name = ValidateName(name);
            repository.Add(genre);
        });
        return genre;
    }

    public void UpdateGenre(int id, string name)
    {
        repository.Write(() =>
        {
            var genre = FindGenre(id);
            genre.Name = ValidateName(name, id);
        });
    }

    public void DeleteGenre(int id)
    {
        repository.Write(() =>
        {
            var genre = FindGenre(id);
            if (repository.Books.Any(b => b.GenreId == id))
                throw new InvalidOperationException("Не може да се изтрие жанр, свързан с книги или архивирани заглавия.");

            repository.Remove(genre);
        });
    }

    private Genre FindGenre(int id) =>
        GetGenre(id) ?? throw new KeyNotFoundException("Жанрът не е намерен.");

    private string ValidateName(string name, int? currentId = null)
    {
        string text = Validation.Required(name, "Името на жанра", 50);
        string normalized = text.ToUpper();
        if (repository.Genres.Any(g => g.Id != currentId && g.Name.ToUpper() == normalized))
            throw new InvalidOperationException("Вече има такъв жанр.");

        return text;
    }
}
