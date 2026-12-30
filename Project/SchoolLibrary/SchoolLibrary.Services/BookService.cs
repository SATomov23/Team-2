using SchoolLibrary.Data.Models;
using SchoolLibrary.Data.Repositories;

namespace SchoolLibrary.Services;

public class BookService
{
    private readonly IBookRepository _repository;

    public BookService(IBookRepository repository)
    {
        _repository = repository;
    }

    public List<BookListItem> SearchBooks(string? search)
    {
        return _repository.GetList(new BookFilter { Search = search });
    }

    public Book? GetBook(int id)
    {
        return _repository.GetById(id);
    }
}
