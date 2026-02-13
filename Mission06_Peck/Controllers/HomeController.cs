using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Mission06_Peck.Models;

namespace Mission06_Peck.Controllers;

public class HomeController : Controller
{
    private FormContext _context;

    public HomeController(FormContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult GetToKnowJoel()
    {
        return View();
    }

    public IActionResult MovieForm()
    {
        return View();
    }

    [HttpPost]
    public IActionResult MovieForm(Form response)
    {
        if (ModelState.IsValid)
        {
            _context.Forms.Add(response);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        return View(response);
    }
    
    public IActionResult MovieList()
    {
        var movies = _context.Forms.ToList();
        return View(movies);
    }

}