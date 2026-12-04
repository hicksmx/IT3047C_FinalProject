using IT3047C_FinalProject.Models;
using IT3047C_FinalProject.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IT3047C_FinalProject.Controllers
{
    public class GamesController : Controller
    {
        private readonly GameReviewContext _context;
        public GamesController(GameReviewContext ctx) => _context = ctx;

        // GET /Games  - table of every game
        public IActionResult Index()
        {
            var games = _context.Games
                .Include(g => g.GamePlatforms).ThenInclude(gp => gp.Platform)
                .Include(g => g.GameGenres).ThenInclude(gg => gg.Genre)
                .Include(g => g.Reviews)
                .OrderBy(g => g.Title)
                .ToList();
            return View(games);
        }

        // GET /Games/Details/5  - one game with its reviews
        public IActionResult Details(int id)
        {
            var game = _context.Games
                .Include(g => g.GamePlatforms).ThenInclude(gp => gp.Platform)
                .Include(g => g.GameGenres).ThenInclude(gg => gg.Genre)
                .Include(g => g.Reviews).ThenInclude(r => r.Platform)
                .FirstOrDefault(g => g.GameId == id);
            if (game == null)
            {
                return NotFound();
            }
            return View(game);
        }

        // ---------- Add a game ----------

        [HttpGet]
        public IActionResult Create()
        {
            var vm = new GameFormViewModel();
            FillChoices(vm, new List<int>(), new List<int>());
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(GameFormViewModel vm)
        {
            var platformIds = SelectedIds(vm.Platforms);
            var genreIds = SelectedIds(vm.Genres);
            ValidateGame(vm, platformIds, genreIds);

            if (!ModelState.IsValid)
            {
                FillChoices(vm, platformIds, genreIds);
                return View(vm);
            }

            var game = new Game
            {
                Title = vm.Title!.Trim(),
                ReleaseDate = vm.ReleaseDate!.Value.Date
            };
            foreach (int id in platformIds)
            {
                game.GamePlatforms.Add(new GamePlatform { PlatformId = id });
            }
            foreach (int id in genreIds)
            {
                game.GameGenres.Add(new GameGenre { GenreId = id });
            }
            _context.Games.Add(game);
            _context.SaveChanges();

            // A game is only added because someone wants to review it, so go straight to the review form
            TempData["Message"] = $"\"{game.Title}\" was added. Now write your review!";
            return RedirectToAction("Create", "Reviews", new { gameId = game.GameId });
        }

        // ---------- Edit a game (this is where a game's platform list is changed) ----------

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var game = _context.Games
                .Include(g => g.GamePlatforms)
                .Include(g => g.GameGenres)
                .FirstOrDefault(g => g.GameId == id);
            if (game == null)
            {
                return NotFound();
            }

            var vm = new GameFormViewModel
            {
                GameId = game.GameId,
                Title = game.Title,
                ReleaseDate = game.ReleaseDate
            };
            FillChoices(vm,
                game.GamePlatforms.Select(gp => gp.PlatformId).ToList(),
                game.GameGenres.Select(gg => gg.GenreId).ToList());
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(GameFormViewModel vm)
        {
            var game = _context.Games
                .Include(g => g.GamePlatforms)
                .Include(g => g.GameGenres)
                .FirstOrDefault(g => g.GameId == vm.GameId);
            if (game == null)
            {
                return NotFound();
            }

            var platformIds = SelectedIds(vm.Platforms);
            var genreIds = SelectedIds(vm.Genres);
            ValidateGame(vm, platformIds, genreIds);

            if (!ModelState.IsValid)
            {
                FillChoices(vm, platformIds, genreIds);
                return View(vm);
            }

            game.Title = vm.Title!.Trim();
            game.ReleaseDate = vm.ReleaseDate!.Value.Date;

            // Platforms: remove the ones that were unchecked, add the ones that were newly checked
            _context.GamePlatforms.RemoveRange(game.GamePlatforms.Where(gp => !platformIds.Contains(gp.PlatformId)).ToList());
            foreach (int id in platformIds.Where(id => game.GamePlatforms.All(gp => gp.PlatformId != id)).ToList())
            {
                game.GamePlatforms.Add(new GamePlatform { GameId = game.GameId, PlatformId = id });
            }

            // Genres: same idea
            _context.GameGenres.RemoveRange(game.GameGenres.Where(gg => !genreIds.Contains(gg.GenreId)).ToList());
            foreach (int id in genreIds.Where(id => game.GameGenres.All(gg => gg.GenreId != id)).ToList())
            {
                game.GameGenres.Add(new GameGenre { GameId = game.GameId, GenreId = id });
            }

            _context.SaveChanges();

            TempData["Message"] = $"\"{game.Title}\" was updated.";
            return RedirectToAction(nameof(Details), new { id = game.GameId });
        }

        // ---------- helpers ----------

        private static List<int> SelectedIds(List<CheckItem> items) =>
            items.Where(i => i.Selected).Select(i => i.Id).Distinct().ToList();

        // Rules that go beyond the data annotations on the view model
        private void ValidateGame(GameFormViewModel vm, List<int> platformIds, List<int> genreIds)
        {
            if (vm.ReleaseDate.HasValue && (vm.ReleaseDate.Value.Year < 1950 || vm.ReleaseDate.Value.Year > DateTime.Today.Year + 10))
            {
                ModelState.AddModelError(nameof(vm.ReleaseDate), "Please enter a realistic release date.");
            }

            if (platformIds.Count == 0)
            {
                ModelState.AddModelError(nameof(vm.Platforms), "Please pick at least one platform.");
            }
            if (genreIds.Count == 0)
            {
                ModelState.AddModelError(nameof(vm.Genres), "Please pick at least one genre.");
            }

            // Server-side duplicate check (backs up the remote validation): UNIQUE (Title, ReleaseDate)
            if (!string.IsNullOrWhiteSpace(vm.Title) && vm.ReleaseDate.HasValue
                && ModelState.GetFieldValidationState(nameof(vm.Title)) != Microsoft.AspNetCore.Mvc.ModelBinding.ModelValidationState.Invalid)
            {
                string title = vm.Title.Trim();
                DateTime date = vm.ReleaseDate.Value.Date;
                bool exists = _context.Games.Any(g => g.Title == title && g.ReleaseDate == date && g.GameId != vm.GameId);
                if (exists)
                {
                    ModelState.AddModelError(nameof(vm.Title),
                        $"\"{title}\" ({date.Year}) is already in the database.");
                }
            }
        }

        // Rebuild the checkbox lists from the database (so names are always right)
        private void FillChoices(GameFormViewModel vm, List<int> selectedPlatforms, List<int> selectedGenres)
        {
            vm.Platforms = _context.Platforms
                .OrderBy(p => p.PlatformName)
                .Select(p => new CheckItem { Id = p.PlatformId, Name = p.PlatformName })
                .ToList();
            vm.Genres = _context.Genres
                .OrderBy(g => g.GenreName)
                .Select(g => new CheckItem { Id = g.GenreId, Name = g.GenreName })
                .ToList();

            foreach (var p in vm.Platforms) p.Selected = selectedPlatforms.Contains(p.Id);
            foreach (var g in vm.Genres) g.Selected = selectedGenres.Contains(g.Id);
        }
    }
}
