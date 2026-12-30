using Microsoft.AspNetCore.Mvc;
using SchoolLibrary.Data;
using SchoolLibrary.Services;
 
var builder = WebApplication.CreateBuilder(args);
 
builder.Services.AddControllersWithViews(options =>
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
 
builder.Services.AddLibraryData(builder.Configuration.GetConnectionString("Library")
    ?? throw new InvalidOperationException("Липсва настройката за връзка Library."));
builder.Services.AddLibraryServices();
 
var app = builder.Build();
app.UseExceptionHandler("/Error");
app.UseStaticFiles();
 
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
 
app.Run();
