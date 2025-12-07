using Microsoft.AspNetCore.Mvc;
using MovieApplication.Services.Services;

namespace MovieApplication.Controllers
{
    public class ReportsController : Controller
    {
        private readonly IMovieService _movieService;

        public ReportsController(IMovieService movieService)
        {
            _movieService = movieService;
        }

        // Page d'accueil des rapports
        public IActionResult Index()
        {
            return View();
        }

        // Liste tous les films "Action" avec stock > 0
        public IActionResult ActionMoviesWithStock()
        {
            var movies = _movieService.GetAllMoviesWithStock();
            return View(movies);
        }

        // Liste tous les films ordonnés par date puis titre
        public IActionResult MoviesOrderedByDate()
        {
            var movies = _movieService.GetMoviesOrderedByDateAndTitle();
            return View(movies);
        }

        // Affiche le nombre total de films
        public IActionResult MovieCount()
        {
            var count = _movieService.GetMovieCount();
            ViewBag.Count = count;
            return View();
        }

        // Liste des clients abonnés avec remise > 10%
        public IActionResult SubscribedCustomers()
        {
            var customers = _movieService.GetSubscribedCustomersWithDiscount();
            return View(customers);
        }

        // Liste des films avec leur genre
        public IActionResult MoviesWithGenre()
        {
            var moviesWithGenre = _movieService.GetMoviesWithGenre();
            return View(moviesWithGenre);
        }

        // Top 3 genres les plus populaires
        public IActionResult TopGenres()
        {
            var topGenres = _movieService.GetTop3PopularGenres();
            return View(topGenres);
        }
    }
}
