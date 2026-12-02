namespace SchoolLibrary.Data.Models;

public class Reader
{
    public int Id { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Grade { get; set; } = null!;
    public string? Email { get; set; }

    public string FullName => $"{FirstName} {LastName}";

    public ICollection<Loan> Loans { get; set; } = new List<Loan>();
}
