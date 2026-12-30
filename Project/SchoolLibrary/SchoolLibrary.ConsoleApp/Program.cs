using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using SchoolLibrary.Data;
using SchoolLibrary.Services;

var services = new ServiceCollection();
services.AddLibraryData(LibraryConfiguration.GetConnectionString());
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

    if (choice is null || choice == "0")
    {
        running = false;
        continue;
    }

    using var scope = serviceProvider.CreateScope();
    var bookService = scope.ServiceProvider.GetRequiredService<BookService>();

    try
    {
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
                string availability = $"{b.AvailableCopies} от {b.TotalCopies}";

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
        else
        {
            Console.WriteLine("Невалиден избор. Опитайте отново.");
        }
    }
    catch (Exception error) when (IsDatabaseUnavailable(error))
    {
        Console.WriteLine("Базата данни е недостъпна. Проверете SQL Server и изпълнете dotnet ef database update.");
    }

    Console.WriteLine();
}

static bool IsDatabaseUnavailable(Exception error)
{
    for (Exception? cause = error; cause is not null; cause = cause.InnerException)
    {
        if (cause is SqlException { Number: -2 or -1 or 2 or 26 or 40 or 50 or 52 or 53 or 207 or 208 or 233 or 4060 or 4064 or 18456 })
            return true;
    }

    return false;
}
