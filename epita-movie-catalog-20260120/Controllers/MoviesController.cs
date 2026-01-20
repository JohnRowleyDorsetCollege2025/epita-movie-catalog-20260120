using Microsoft.AspNetCore.Mvc;

namespace epita_movie_catalog_20260120.Controllers
{
    public class MoviesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
