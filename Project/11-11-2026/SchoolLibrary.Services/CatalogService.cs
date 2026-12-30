using SchoolLibrary.Data.Models;
using SchoolLibrary.Data.Repositories;

namespace SchoolLibrary.Services;

public class CatalogService(IBookRepository books, IStatsRepository stats)
{
    public const int DueSoonDays = 3;

    public List<BookListItem> GetBooks(BookFilter filter) => books.GetList(filter);

    public DashboardStats GetDashboard(DateTime today) => stats.GetStats(today, DueSoonDays);
}
