using Microsoft.AspNetCore.Mvc;
using SchoolLibrary.Data;
using SchoolLibrary.Services;
 
var builder = WebApplication.CreateBuilder(args);
 
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    var messages = options.ModelBindingMessageProvider;
    messages.SetValueMustNotBeNullAccessor(_ => "Полето е задължително.");
    messages.SetValueIsInvalidAccessor(_ => "Невалидна стойност.");
    messages.SetAttemptedValueIsInvalidAccessor((_, name) => $"Невалидна стойност за „{name}“.");
    messages.SetMissingBindRequiredValueAccessor(name => $"Липсва стойност за „{name}“.");
    messages.SetMissingKeyOrValueAccessor(() => "Полето е задължително.");
    messages.SetValueMustBeANumberAccessor(name => $"Полето „{name}“ трябва да е число.");
    messages.SetNonPropertyAttemptedValueIsInvalidAccessor(_ => "Невалидна стойност.");
    messages.SetNonPropertyValueMustBeANumberAccessor(() => "Стойността трябва да е число.");
    messages.SetUnknownValueIsInvalidAccessor(name => $"Невалидна стойност за „{name}“.");
    messages.SetNonPropertyUnknownValueIsInvalidAccessor(() => "Невалидна стойност.");
});
 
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
