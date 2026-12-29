using Microsoft.Extensions.DependencyInjection;

namespace SchoolLibrary.Services;

public static class ServiceRegistration
{
    public static IServiceCollection AddLibraryServices(this IServiceCollection services)
    {
        services.AddScoped<ILibraryRepository, LibraryRepository>();
        services.AddScoped<BookService>();
        services.AddScoped<GenreService>();
        services.AddScoped<ReaderService>();
        services.AddScoped<LoanService>();
        services.AddScoped<StatisticsService>();
        return services;
    }
}
