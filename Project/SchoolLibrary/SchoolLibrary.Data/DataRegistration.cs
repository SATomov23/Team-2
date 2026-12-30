using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SchoolLibrary.Data.Repositories;

namespace SchoolLibrary.Data;

public static class DataRegistration
{
    public static IServiceCollection AddLibraryData(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<LibraryDbContext>(options => options.UseSqlServer(connectionString));
        services.AddScoped<ILibraryRepository, LibraryRepository>();
        services.AddScoped<IBookRepository, EfBookRepository>();
        services.AddScoped<IGenreRepository, EfGenreRepository>();
        services.AddScoped<IReaderRepository, EfReaderRepository>();
        services.AddScoped<ILoanRepository, EfLoanRepository>();
        services.AddScoped<IStatsRepository, EfStatsRepository>();
        return services;
    }
}
