using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MovieApplication.Models;
using MovieApplication.Services.Interfaces;
using MovieApplication.Repositories.Interfaces;
using X.PagedList.Extensions;

namespace MovieApplication.Controllers
{
    /// <summary>
    /// Contrôleur Movies utilisant le Repository Pattern
    /// Démonstration de l'utilisation du service et du repository
    /// </summary>
    public class MoviesRepositoryController : Controller
    {
        private readonly IMovieServiceRepository _movieService;
        private readonly IUnitOfWork _unitOfWork;

        public MoviesRepositoryController(IMovieServiceRepository movieService, IUnitOfWork unitOfWork)
        {
            _movieService = movieService;
            _unitOfWork = unitOfWork;
        }

        // GET: MoviesRepository
        public async Task<IActionResult> Index(int? page)
        {
            var pageNumber = page ?? 1;
            int pageSize = 5;

            // Utilisation du service avec repository pattern
            var movies = await _movieService.GetMoviesWithGenreAsync();
            var moviesPaged = movies.ToPagedList(pageNumber, pageSize);

            return View(moviesPaged);
        }

        // GET: MoviesRepository/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Utilisation du service pour récupérer les détails
            var movie = await _movieService.GetMovieWithDetailsAsync(id.Value);
            
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // GET: MoviesRepository/Create
        public async Task<IActionResult> Create()
        {
            // Utilisation du Unit of Work pour accéder aux genres
            var genres = await _unitOfWork.Genres.GetAllAsync();
            ViewData["GenreId"] = new SelectList(genres, "Id", "Name");
            return View();
        }

        // POST: MoviesRepository/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,GenreId,Stock,DateAjoutMovie")] Movie movie)
        {
            if (ModelState.IsValid)
            {
                // Utilisation du service pour créer le film
                await _movieService.CreateMovieAsync(movie);
                return RedirectToAction(nameof(Index));
            }

            var genres = await _unitOfWork.Genres.GetAllAsync();
            ViewData["GenreId"] = new SelectList(genres, "Id", "Name", movie.GenreId);
            return View(movie);
        }

        // GET: MoviesRepository/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Utilisation du repository directement via Unit of Work
            var movie = await _unitOfWork.Movies.GetByIdAsync(id.Value);
            
            if (movie == null)
            {
                return NotFound();
            }

            var genres = await _unitOfWork.Genres.GetAllAsync();
            ViewData["GenreId"] = new SelectList(genres, "Id", "Name", movie.GenreId);
            return View(movie);
        }

        // POST: MoviesRepository/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,GenreId,Stock,DateAjoutMovie,ImageFile")] Movie movie)
        {
            if (id != movie.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Utilisation du service pour mettre à jour
                    await _movieService.UpdateMovieAsync(movie);
                }
                catch (Exception)
                {
                    var exists = await _movieService.GetMovieByIdAsync(movie.Id);
                    if (exists == null)
                    {
                        return NotFound();
                    }
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            var genres = await _unitOfWork.Genres.GetAllAsync();
            ViewData["GenreId"] = new SelectList(genres, "Id", "Name", movie.GenreId);
            return View(movie);
        }

        // GET: MoviesRepository/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _movieService.GetMovieWithDetailsAsync(id.Value);
            
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // POST: MoviesRepository/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _movieService.DeleteMovieAsync(id);
            return RedirectToAction(nameof(Index));
        }

        // Méthodes supplémentaires utilisant le repository pattern

        // GET: MoviesRepository/InStock
        public async Task<IActionResult> InStock()
        {
            var movies = await _movieService.GetMoviesInStockAsync();
            return View("Index", movies.ToPagedList(1, 10));
        }

        // GET: MoviesRepository/ByGenre/5
        public async Task<IActionResult> ByGenre(Guid genreId)
        {
            var movies = await _movieService.GetMoviesByGenreAsync(genreId);
            var genre = await _unitOfWork.Genres.GetByIdAsync(genreId);
            ViewBag.GenreName = genre?.Name;
            return View("Index", movies.ToPagedList(1, 10));
        }

        // GET: MoviesRepository/Stats
        public async Task<IActionResult> Stats()
        {
            var totalMovies = await _movieService.GetMovieCountAsync();
            var moviesInStock = await _movieService.GetMoviesInStockAsync();
            
            ViewBag.TotalMovies = totalMovies;
            ViewBag.MoviesInStock = moviesInStock.Count();
            
            return View();
        }
    }
}
