using Microsoft.AspNetCore.Mvc;
using SchoolLibrary.Services;

namespace SchoolLibrary.ConsoleApp.Controllers;

public class HomeController(CatalogService catalog) : Controller
{
    public IActionResult Index() => View(catalog.GetDashboard(DateTime.Today));
}
