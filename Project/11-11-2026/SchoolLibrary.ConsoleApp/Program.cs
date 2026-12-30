using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data;
using SchoolLibrary.Data.Repositories;
using SchoolLibrary.Services;
using Microsoft.AspNetCore.Mvc;
 
var builder = WebApplication.CreateBuilder(args);
 
builder.Services.AddControllersWithViews(options =>
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
 
builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("Library")));
builder.Services.AddLibraryServices();
builder.Services.AddScoped<IBookRepository, EfBookRepository>();
builder.Services.AddScoped<IStatsRepository, EfStatsRepository>();
builder.Services.AddScoped<CatalogService>();
 
var app = builder.Build();
app.UseStaticFiles();
 
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
 
app.Run();
