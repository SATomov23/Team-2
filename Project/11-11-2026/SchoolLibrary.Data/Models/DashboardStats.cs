namespace SchoolLibrary.Data.Models;

public class DashboardStats
{
    public int TotalBooks { get; init; }
    public long TotalCopies { get; init; }
    public int TotalReaders { get; init; }
    public int ActiveLoans { get; init; }
    public int OverdueLoans { get; init; }
    public IReadOnlyList<NameCount> TopBooks { get; init; } = [];
    public IReadOnlyList<NameCount> TopReaders { get; init; } = [];
    public IReadOnlyList<Loan> DueSoonLoans { get; init; } = [];
}
