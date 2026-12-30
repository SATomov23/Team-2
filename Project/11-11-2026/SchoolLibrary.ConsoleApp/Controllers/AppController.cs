using Microsoft.AspNetCore.Mvc;

namespace SchoolLibrary.ConsoleApp.Controllers;

public abstract class AppController : Controller
{
    protected void Notify(string message, bool error = false)
    {
        TempData["Message"] = message;
        TempData["MessageError"] = error;
    }

    protected static bool IsOperationError(Exception error) =>
        error.InnerException is null && error is (ArgumentException or InvalidOperationException or KeyNotFoundException);
}
