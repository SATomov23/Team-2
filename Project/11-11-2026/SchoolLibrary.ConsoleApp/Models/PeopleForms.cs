using System.ComponentModel.DataAnnotations;

namespace SchoolLibrary.ConsoleApp.Models;

public class GenreForm
{
    [Display(Name = "Име на жанра"), Required(ErrorMessage = "Въведете име."), StringLength(50, ErrorMessage = "Името на жанра е до 50 знака.")]
    public string Name { get; set; } = "";
}

public class ReaderForm
{
    [Display(Name = "Име"), Required(ErrorMessage = "Въведете име."), StringLength(50, ErrorMessage = "Името е до 50 знака.")]
    public string FirstName { get; set; } = "";

    [Display(Name = "Фамилия"), Required(ErrorMessage = "Въведете фамилия."), StringLength(50, ErrorMessage = "Фамилията е до 50 знака.")]
    public string LastName { get; set; } = "";

    [Display(Name = "Клас"), Required(ErrorMessage = "Въведете клас."), StringLength(5, ErrorMessage = "Класът е до 5 знака.")]
    public string Grade { get; set; } = "";

    [Display(Name = "Имейл"), EmailAddress(ErrorMessage = "Въведете валиден имейл."), StringLength(256, ErrorMessage = "Имейлът е до 256 знака.")]
    public string? Email { get; set; }
}
