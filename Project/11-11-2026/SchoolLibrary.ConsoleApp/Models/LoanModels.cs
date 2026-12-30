using System.ComponentModel.DataAnnotations;
using SchoolLibrary.Data.Models;
using SchoolLibrary.Services;

namespace SchoolLibrary.ConsoleApp.Models;

public record LoansPage(LoanFilter Filter, IReadOnlyList<LoanListItem> Items);

public class LoanForm
{
    [Display(Name = "Книга"), Required(ErrorMessage = "Изберете книга."), Range(1, int.MaxValue, ErrorMessage = "Изберете книга.")]
    public int BookId { get; set; }

    [Display(Name = "Читател"), Required(ErrorMessage = "Изберете читател."), Range(1, int.MaxValue, ErrorMessage = "Изберете читател.")]
    public int ReaderId { get; set; }
}
