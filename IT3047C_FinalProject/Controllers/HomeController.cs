using IT3047C_FinalProject.Models;
using Microsoft.AspNetCore.Mvc;

namespace IT3047C_FinalProject.Controllers
{
    public class HomeController : Controller
    {
        // The context is registered in Program.cs and injected here (D.I.)
        private readonly GameReviewContext _context;
        public HomeController(GameReviewContext ctx) => _context = ctx;

        public IActionResult Index()
        {
            ViewBag.GameCount = _context.Games.Count();
            ViewBag.ReviewCount = _context.Reviews.Count();
            return View();
        }

        public IActionResult About() => View();

        public IActionResult AboutMe() => View();

        public IActionResult Error() => View();
    }
}
