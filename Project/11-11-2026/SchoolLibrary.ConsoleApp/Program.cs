using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data;
 
var builder = WebApplication.CreateBuilder(args);
 
builder.Services.AddControllersWithViews();
 
builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("Library")));
 
var app = builder.Build();
 
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Books}/{action=Index}/{id?}");
 
app.Run();