using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SchoolLibrary.Data;
using SchoolLibrary.Data.Repositories;
using SchoolLibrary.Services;

var services = new ServiceCollection();
services.AddDbContext<LibraryDbContext>(options =>
    options.UseSqlServer(LibraryConfiguration.GetConnectionString()));
services.AddScoped<IBookRepository, EfBookRepository>();
services.AddScoped<IGenreRepository, EfGenreRepository>();
services.AddScoped<IReaderRepository, EfReaderRepository>();
services.AddScoped<ILoanRepository, EfLoanRepository>();
services.AddScoped<IStatsRepository, EfStatsRepository>();
services.AddScoped<BookService>();

var serviceProvider = services.BuildServiceProvider();

bool running = true;
while (running)
{
    Console.WriteLine("=== Училищна библиотека ===");
    Console.WriteLine("1. Всички книги / Търсене");
    Console.WriteLine("2. Детайли за книга по номер (Id)");
    Console.WriteLine("0. Изход");
    Console.Write("Избор: ");
    string? choice = Console.ReadLine();

    using var scope = serviceProvider.CreateScope();
    var bookService = scope.ServiceProvider.GetRequiredService<BookService>();

    if (choice == "1")
    {
        Console.Write("Търсене по заглавие или автор (Enter за всички): ");
        string? search = Console.ReadLine();
        var books = bookService.SearchBooks(search);

        Console.WriteLine();
        Console.WriteLine($"{"№",-4} | {"Заглавие",-40} | {"Автор",-22} | {"Жанр",-20} | {"Год.",-5} | Наличност");
        Console.WriteLine(new string('-', 110));

        foreach (var b in books)
        {
            Console.ForegroundColor = b.AvailableCopies > 0 ? ConsoleColor.Green : ConsoleColor.Red;
            string availability = $"{b.AvailableCopies} от {b.TotalCopies}";
            Console.ResetColor();

            Console.Write($"{b.Id,-4} | {b.Title,-40} | {b.Author,-22} | {b.GenreName,-20} | {b.Year,-5} | ");
            Console.ForegroundColor = b.AvailableCopies > 0 ? ConsoleColor.Green : ConsoleColor.Red;
            Console.WriteLine(availability);
            Console.ResetColor();
        }
    }
    else if (choice == "2")
    {
        Console.Write("Въведете Id на книга: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            var book = bookService.GetBook(id);
            if (book == null)
            {
                Console.WriteLine("Книгата не е намерена.");
            }
            else
            {
                Console.WriteLine($"\nЗаглавие: {book.Title}");
                Console.WriteLine($"Автор: {book.Author}");
                Console.WriteLine($"Жанр: {book.Genre.Name}");
                Console.WriteLine($"Година: {book.Year}");
                Console.WriteLine($"Общо копия: {book.TotalCopies}");
            }
        }
        else
        {
            Console.WriteLine("Невалиден номер.");
        }
    }
    else if (choice == "0")
    {
        running = false;
    }
    else
    {
        Console.WriteLine("Невалиден избор. Опитайте отново.");
    }

    Console.WriteLine();
}
