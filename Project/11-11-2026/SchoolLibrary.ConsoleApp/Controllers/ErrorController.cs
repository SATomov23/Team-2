using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace SchoolLibrary.ConsoleApp.Controllers;

public class ErrorController : Controller
{
    [Route("/Error")]
    [IgnoreAntiforgeryToken]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Index()
    {
        var failure = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
        if (failure is null)
            return NotFound();

        var databaseUnavailable = IsDatabaseUnavailable(failure.Error);
        Response.StatusCode = databaseUnavailable
            ? StatusCodes.Status503ServiceUnavailable
            : StatusCodes.Status500InternalServerError;
        return View(databaseUnavailable);
    }

    private static bool IsDatabaseUnavailable(Exception error)
    {
        for (Exception? cause = error; cause is not null; cause = cause.InnerException)
        {
            if (cause is SqlException { Number: -2 or -1 or 2 or 26 or 40 or 50 or 52 or 53 or 207 or 208 or 233 or 4060 or 4064 or 18456 })
                return true;
        }

        return false;
    }
}
