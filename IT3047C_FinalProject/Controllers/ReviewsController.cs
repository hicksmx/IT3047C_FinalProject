using IT3047C_FinalProject.Models;
using IT3047C_FinalProject.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace IT3047C_FinalProject.Controllers
{
    public class ReviewsController : Controller
    {
        private const string OtherChoice = "other";

        private readonly GameReviewContext _context;
        public ReviewsController(GameReviewContext ctx) => _context = ctx;

        // GET /Reviews  - every review in the database, newest first
        public IActionResult Index()
        {
            var reviews = _context.Reviews
                .Include(r => r.Game)
                .Include(r => r.Platform)
                .OrderByDescending(r => r.CreatedAtUtc)
                .ThenByDescending(r => r.ReviewId)
                .ToList();
            return View(reviews);
        }

        // GET /Reviews/Create?gameId=5  - reached from a game's page ("Add review")
        [HttpGet]
        public IActionResult Create(int gameId)
        {
            var game = LoadGame(gameId);
            if (game == null)
            {
                return NotFound();
            }

            var vm = new ReviewFormViewModel { GameId = game.GameId };
            FillForm(vm, game);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ReviewFormViewModel vm)
        {
            var game = LoadGame(vm.GameId);
            if (game == null)
            {
                return NotFound();
            }

            // The platform is EITHER a dropdown pick OR the "Other" text, never both and never neither
            int? platformId = null;
            string? otherPlatform = null;

            if (vm.PlatformChoice == OtherChoice)
            {
                otherPlatform = vm.OtherPlatform?.Trim();
                if (string.IsNullOrEmpty(otherPlatform))
                {
                    ModelState.AddModelError(nameof(vm.OtherPlatform), "Please type the platform you played on.");
                }
            }
            else if (!string.IsNullOrEmpty(vm.PlatformChoice))
            {
                if (int.TryParse(vm.PlatformChoice, out int id) && game.GamePlatforms.Any(gp => gp.PlatformId == id))
                {
                    platformId = id;
                }
                else
                {
                    ModelState.AddModelError(nameof(vm.PlatformChoice), "Please choose a platform from the list.");
                }
            }

            if (!ModelState.IsValid)
            {
                FillForm(vm, game);
                return View(vm);
            }

            var review = new Review
            {
                GameId = game.GameId,
                Username = vm.Username!.Trim(),
                Score = (byte)vm.Score!.Value,
                ReviewText = vm.ReviewText!.Trim(),
                PlatformId = platformId,
                OtherPlatform = otherPlatform
                // CreatedAtUtc is filled in by the database (DEFAULT SYSUTCDATETIME())
            };
            _context.Reviews.Add(review);
            _context.SaveChanges();

            TempData["Message"] = "Thanks! Your review of \"" + game.Title + "\" was posted.";
            return RedirectToAction("Details", "Games", new { id = game.GameId });
        }

        private Game? LoadGame(int gameId) =>
            _context.Games
                .Include(g => g.GamePlatforms).ThenInclude(gp => gp.Platform)
                .FirstOrDefault(g => g.GameId == gameId);

        // Title + dropdown choices (the game's own platforms, then "Other")
        private static void FillForm(ReviewFormViewModel vm, Game game)
        {
            vm.GameId = game.GameId;
            vm.GameTitle = game.Title;
            vm.PlatformOptions = game.GamePlatforms
                .Select(gp => gp.Platform)
                .OrderBy(p => p.PlatformName)
                .Select(p => new SelectListItem { Value = p.PlatformId.ToString(), Text = p.PlatformName })
                .ToList();
            vm.PlatformOptions.Add(new SelectListItem
            {
                Value = OtherChoice,
                Text = "Other (emulator, fan port, etc.)"
            });
        }
    }
}
