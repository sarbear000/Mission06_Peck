using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Mission06_Peck.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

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
        ViewBag.Categories = new SelectList(
            _context.Categories,
            "CategoryId",
            "CategoryName"
        );

        return View();
    }

    [HttpPost]
    public IActionResult MovieForm(Movie response)
    {
        if (!ModelState.IsValid)
        {
            foreach (var key in ModelState.Keys)
            {
                var state = ModelState[key];
                foreach (var error in state.Errors)
                {
                    Console.WriteLine($"FIELD: {key}");
                    Console.WriteLine($"ERROR: {error.ErrorMessage}");
                }
            }

            ViewBag.Categories = new SelectList(
                _context.Categories,
                "CategoryId",
                "CategoryName"
            );

            return View(response);
        }

        _context.Movies.Add(response);
        _context.SaveChanges();

        return RedirectToAction("MovieList");
    }
    
    public IActionResult MovieList()
    {
        var movies = _context.Movies
            .ToList();

        return View(movies);
    }
    
   
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var recordToEdit = _context.Movies.Single(x => x.MovieId == id);

        ViewBag.Categories = new SelectList(
            _context.Categories,
            "CategoryId",
            "CategoryName",
            recordToEdit.CategoryId  // pre-select current category
        );

        return View("MovieForm", recordToEdit);
    }

    [HttpPost]
    public IActionResult Edit(Movie updatedInfo)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = new SelectList(
                _context.Categories,
                "CategoryId",
                "CategoryName",
                updatedInfo.CategoryId
            );

            return View("MovieForm", updatedInfo);
        }

        _context.Update(updatedInfo);
        _context.SaveChanges();

        return RedirectToAction("MovieList");
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        var recordToDelete = _context.Movies.Single(x => x.MovieId == id);
        
        return View(recordToDelete);
    }

    [HttpPost]
    public IActionResult Delete(Movie application)
    {
        _context.Movies.Remove(application);
        _context.SaveChanges();
        return RedirectToAction("MovieList");
    }


}