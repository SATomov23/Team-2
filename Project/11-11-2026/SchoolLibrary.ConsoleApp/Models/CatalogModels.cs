using System.ComponentModel.DataAnnotations;
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.ConsoleApp.Models;

public record CatalogPage(BookFilter Filter, IReadOnlyList<BookListItem> Books, IReadOnlyList<Genre> Genres);
public record BookDetails(Book Book, int AvailableCopies);

public class BookForm
{
    [Display(Name = "Заглавие"), Required(ErrorMessage = "Въведете заглавие."), StringLength(200, ErrorMessage = "Заглавието е до 200 знака.")]
    public string Title { get; set; } = "";

    [Display(Name = "Автор"), Required(ErrorMessage = "Въведете автор."), StringLength(100, ErrorMessage = "Името на автора е до 100 знака.")]
    public string Author { get; set; } = "";

    [Display(Name = "Година"), Required(ErrorMessage = "Въведете година."), Range(1450, 9999, ErrorMessage = "Въведете година от 1450 нататък.")]
    public int Year { get; set; } = DateTime.Today.Year;

    [Display(Name = "Брой копия"), Required(ErrorMessage = "Въведете брой копия."), Range(1, int.MaxValue, ErrorMessage = "Въведете поне едно копие.")]
    public int TotalCopies { get; set; } = 1;

    [Display(Name = "Жанр"), Required(ErrorMessage = "Изберете жанр."), Range(1, int.MaxValue, ErrorMessage = "Изберете жанр.")]
    public int GenreId { get; set; }
}
