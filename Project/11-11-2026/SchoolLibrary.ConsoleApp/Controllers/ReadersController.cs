using Microsoft.AspNetCore.Mvc;
using SchoolLibrary.ConsoleApp.Models;
using SchoolLibrary.Services;

namespace SchoolLibrary.ConsoleApp.Controllers;

public class ReadersController(ReaderService readers) : AppController
{
    public IActionResult Index() => View(readers.GetAllReaders());

    public IActionResult Details(int id)
    {
        try
        {
            return View(readers.GetProfile(id));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    public IActionResult Create() => ShowForm(new ReaderForm());

    [HttpPost]
    public IActionResult Create(ReaderForm form) => Save(form);

    public IActionResult Edit(int id)
    {
        var reader = readers.GetReader(id);
        return reader is null ? NotFound() : ShowForm(new ReaderForm
        {
            FirstName = reader.FirstName, LastName = reader.LastName,
            Grade = reader.Grade, Email = reader.Email
        }, id);
    }

    [HttpPost]
    public IActionResult Edit(int id, ReaderForm form) => Save(form, id);

    [HttpPost]
    public IActionResult Delete(int id)
    {
        try
        {
            readers.DeleteReader(id);
            Notify("Читателят е изтрит.");
            return RedirectToAction(nameof(Index));
        }
        catch (Exception error) when (IsOperationError(error))
        {
            Notify(error.Message, error: true);
            return error is KeyNotFoundException
                ? RedirectToAction(nameof(Index))
                : RedirectToAction(nameof(Details), new { id });
        }
    }

    private IActionResult Save(ReaderForm form, int? id = null)
    {
        if (!ModelState.IsValid)
            return ShowForm(form, id);
        try
        {
            if (id is int readerId)
                readers.UpdateReader(readerId, form.FirstName, form.LastName, form.Grade, form.Email);
            else
                id = readers.AddReader(form.FirstName, form.LastName, form.Grade, form.Email).Id;
            Notify("Читателят е запазен.");
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (Exception error) when (IsOperationError(error))
        {
            ModelState.AddModelError("", error.Message);
            return ShowForm(form, id);
        }
    }

    private ViewResult ShowForm(ReaderForm form, int? id = null)
    {
        ViewData["ItemId"] = id;
        return View("Form", form);
    }
}
