using Microsoft.Extensions.Configuration;

internal static class LibraryConfiguration
{
    public static string GetConnectionString()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json")
            .AddEnvironmentVariables()
            .Build();

        return configuration.GetConnectionString("Library")
            ?? throw new InvalidOperationException("Missing connection string 'Library'.");
    }
}
