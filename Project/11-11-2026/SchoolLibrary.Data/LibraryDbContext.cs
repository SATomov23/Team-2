using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data;

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options)
        : base(options)
    {
    }

    public DbSet<Genre> Genres { get; set; } = null!;
    public DbSet<Book> Books { get; set; } = null!;
    public DbSet<Reader> Readers { get; set; } = null!;
    public DbSet<Loan> Loans { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Genre>(entity =>
        {
            entity.Property(g => g.Name)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasIndex(g => g.Name)
                .IsUnique();

            entity.ToTable(t => t.HasCheckConstraint("CK_Genre_Name", "LEN([Name]) > 0"));
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.Property(b => b.Title)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(b => b.Author)
                .IsRequired()
                .HasMaxLength(100);

            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Book_TotalCopies", "[TotalCopies] >= 1");
                t.HasCheckConstraint("CK_Book_Details", "LEN([Title]) > 0 AND LEN([Author]) > 0");
            });

            entity.HasOne(b => b.Genre)
                .WithMany(g => g.Books)
                .HasForeignKey(b => b.GenreId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Reader>(entity =>
        {
            entity.Property(r => r.FirstName)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(r => r.LastName)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(r => r.Grade)
                .IsRequired()
                .HasMaxLength(5);

            entity.Property(r => r.Email)
                .HasMaxLength(256);

            entity.Ignore(r => r.FullName);
            entity.ToTable(t => t.HasCheckConstraint("CK_Reader_Details",
                "LEN([FirstName]) > 0 AND LEN([LastName]) > 0 AND LEN([Grade]) > 0"));
        });

        modelBuilder.Entity<Loan>(entity =>
        {
            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Loan_DueDate", "[DueDate] >= [LoanDate]");
                t.HasCheckConstraint("CK_Loan_ReturnDate", "[ReturnDate] IS NULL OR [ReturnDate] >= [LoanDate]");
            });

            // History queries need all loans, including those outside the filtered index.
            entity.HasIndex(loan => loan.BookId);

            // A reader may borrow the same book again after returning it.
            entity.HasIndex(loan => new { loan.BookId, loan.ReaderId })
                .IsUnique()
                .HasFilter("[ReturnDate] IS NULL");

            entity.HasIndex(loan => loan.DueDate)
                .HasFilter("[ReturnDate] IS NULL");

            entity.HasOne(loan => loan.Book)
                .WithMany(book => book.Loans)
                .HasForeignKey(loan => loan.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(loan => loan.Reader)
                .WithMany(reader => reader.Loans)
                .HasForeignKey(loan => loan.ReaderId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Genre>().HasData(
            new Genre { Id = 1, Name = "Българска класика" },
            new Genre { Id = 2, Name = "Фентъзи" },
            new Genre { Id = 3, Name = "Научна фантастика" },
            new Genre { Id = 4, Name = "История и наука" }
        );

        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "Под игото", Author = "Иван Вазов", Year = 1894, TotalCopies = 4, GenreId = 1 },
            new Book { Id = 2, Title = "Тютюн", Author = "Димитър Димов", Year = 1951, TotalCopies = 3, GenreId = 1 },
            new Book { Id = 3, Title = "Железният светилник", Author = "Димитър Талев", Year = 1952, TotalCopies = 3, GenreId = 1 },
            new Book { Id = 4, Title = "Хари Потър и Философският камък", Author = "Дж. К. Роулинг", Year = 1997, TotalCopies = 5, GenreId = 2 },
            new Book { Id = 5, Title = "Властелинът на пръстените", Author = "Дж. Р. Р. Толкин", Year = 1954, TotalCopies = 2, GenreId = 2 },
            new Book { Id = 6, Title = "Дюн", Author = "Франк Хърбърт", Year = 1965, TotalCopies = 3, GenreId = 3 },
            new Book { Id = 7, Title = "Фондацията", Author = "Айзък Азимов", Year = 1951, TotalCopies = 2, GenreId = 3 },
            new Book { Id = 8, Title = "1984", Author = "Джордж Оруел", Year = 1949, TotalCopies = 4, GenreId = 3 },
            new Book { Id = 9, Title = "Кратка история на почти всичко", Author = "Бил Брайсън", Year = 2003, TotalCopies = 2, GenreId = 4 },
            new Book { Id = 10, Title = "Sapiens: Кратка история на човечеството", Author = "Ювал Ноа Харари", Year = 2011, TotalCopies = 1, GenreId = 4 }
        );

        modelBuilder.Entity<Reader>().HasData(
            new Reader { Id = 1, FirstName = "Иван", LastName = "Петров", Grade = "11А", Email = "ivan.petrov@school.bg" },
            new Reader { Id = 2, FirstName = "Мария", LastName = "Георгиева", Grade = "10Б", Email = "maria.g@school.bg" },
            new Reader { Id = 3, FirstName = "Николай", LastName = "Димитров", Grade = "11В", Email = null },
            new Reader { Id = 4, FirstName = "Елена", LastName = "Стоянова", Grade = "9А", Email = "elena.st@school.bg" },
            new Reader { Id = 5, FirstName = "Георги", LastName = "Тодоров", Grade = "12Б", Email = null }
        );

        // Keep HasData deterministic. RefreshDemoLoanDates adjusts only untouched demo loans.
        modelBuilder.Entity<Loan>().HasData(
            new Loan
            {
                Id = 1,
                BookId = 10,
                ReaderId = 1,
                LoanDate = new DateTime(2026, 11, 25),
                DueDate = new DateTime(2026, 12, 15),
                ReturnDate = null
            },
            new Loan
            {
                Id = 2,
                BookId = 1,
                ReaderId = 2,
                LoanDate = new DateTime(2026, 10, 10),
                DueDate = new DateTime(2026, 11, 10),
                ReturnDate = null
            },
            new Loan
            {
                Id = 3,
                BookId = 4,
                ReaderId = 3,
                LoanDate = new DateTime(2026, 10, 1),
                DueDate = new DateTime(2026, 10, 20),
                ReturnDate = new DateTime(2026, 10, 18)
            }
        );
    }
}
