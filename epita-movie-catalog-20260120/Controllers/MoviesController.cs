using epita_movie_catalog_20260120.Data;
using Microsoft.AspNetCore.Mvc;

namespace epita_movie_catalog_20260120.Controllers
{
    public class MoviesController : Controller
    {
        private readonly AppDbContext _db;

        public MoviesController(AppDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            var movies = _db.Movies.ToList();


            return View(movies);
        }
    }
}
