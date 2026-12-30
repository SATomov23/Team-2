using Microsoft.AspNetCore.Mvc;
using SchoolLibrary.ConsoleApp.Models;
using SchoolLibrary.Services;

namespace SchoolLibrary.ConsoleApp.Controllers;

public class GenresController(GenreService genres) : AppController
{
    public IActionResult Index() => View(genres.GetAllGenres());

    public IActionResult Create() => ShowForm(new GenreForm());

    [HttpPost]
    public IActionResult Create(GenreForm form) => Save(form);

    public IActionResult Edit(int id)
    {
        var genre = genres.GetGenre(id);
        return genre is null ? NotFound() : ShowForm(new GenreForm { Name = genre.Name }, id);
    }

    [HttpPost]
    public IActionResult Edit(int id, GenreForm form) => Save(form, id);

    [HttpPost]
    public IActionResult Delete(int id)
    {
        try
        {
            genres.DeleteGenre(id);
            Notify("Жанрът е изтрит.");
        }
        catch (Exception error) when (IsOperationError(error))
        {
            Notify(error.Message, error: true);
        }
        return RedirectToAction(nameof(Index));
    }

    private IActionResult Save(GenreForm form, int? id = null)
    {
        if (!ModelState.IsValid)
            return ShowForm(form, id);
        try
        {
            if (id is int genreId)
                genres.UpdateGenre(genreId, form.Name);
            else
                genres.AddGenre(form.Name);
            Notify("Жанрът е запазен.");
            return RedirectToAction(nameof(Index));
        }
        catch (Exception error) when (IsOperationError(error))
        {
            ModelState.AddModelError("", error.Message);
            return ShowForm(form, id);
        }
    }

    private ViewResult ShowForm(GenreForm form, int? id = null)
    {
        ViewData["ItemId"] = id;
        return View("Form", form);
    }
}
