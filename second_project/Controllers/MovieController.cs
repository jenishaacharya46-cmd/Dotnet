using Microsoft.AspNetCore.Mvc;
using second_project.Models;
namespace second_project.Models;
public class MovieController : Controller
{
    [HttpGet]
    public IActionResult Add()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Add(Movie movie)
    {
        if (ModelState.IsValid)
        {
            return View("Result", movie);
        }
        return View(movie);
    }
    
}