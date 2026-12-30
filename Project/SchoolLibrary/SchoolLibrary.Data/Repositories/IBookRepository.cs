using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data.Repositories;

public interface IBookRepository
{
    List<BookListItem> GetList(BookFilter filter);
    Book? GetById(int id);
    void Add(Book book);
    void Update(Book book);
    void Delete(Book book);
    int CountActiveLoans(int bookId);
}
