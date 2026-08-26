using Microsoft.AspNetCore.Mvc;
using second_project.Models;

namespace second_project.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MovieApiController : ControllerBase
{
    [HttpGet]
    public IActionResult Index()
    {
        var movie = new List<Movie>()
        {
            new Movie()
            {
                Id = 1,
                Title = "The Dark Knight",
                Genre = "Action",
                Rating = 5,
            },
            new Movie()
            {
                Id = 2,
                Title = "House Of Dragons",
                Genre = "Action",
                Rating = 5,
            }
        };

        return Ok(movie);
    }
}