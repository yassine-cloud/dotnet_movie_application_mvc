using MovieApplication.Data;
using MovieApplication.Models;
using Microsoft.EntityFrameworkCore;

namespace MovieApplication.Services.Services
{
    public interface IMovieService
    {
        List<Movie> GetAllMoviesWithStock();
        List<Movie> GetMoviesOrderedByDateAndTitle();
        int GetMovieCount();
        List<Customer> GetSubscribedCustomersWithDiscount();
        List<MovieGenreDto> GetMoviesWithGenre();
        List<GenrePopularityDto> GetTop3PopularGenres();
    }

    public class ServiceMovie : IMovieService
    {
        private readonly MovieApplicationContext _context;

        public ServiceMovie(MovieApplicationContext context)
        {
            _context = context;
        }

        // 1. Lister tous les films associes au genre « Action » avec stock > 0
        public List<Movie> GetAllMoviesWithStock()
        {
            var movies = (from movie in _context.Movie
                         join genre in _context.Genre on movie.GenreId equals genre.Id
                         where movie.Stock > 0 && genre.Name == "Action"
                         select movie).ToList();

            return movies;
        }

        // 2. Lister tous les films ordonnes par date de sortie puis par titre alphabetique
        public List<Movie> GetMoviesOrderedByDateAndTitle()
        {
            var movies = (from movie in _context.Movie
                         orderby movie.DateAjoutMovie, movie.Name
                         select movie).ToList();

            return movies;
        }

        // 3. Calculer le nombre total de films dans le magasin
        public int GetMovieCount()
        {
            var count = (from movie in _context.Movie select movie).Count();
            return count;
        }

        // 4. Trouver tous les clients abonnes avec remise > 10%
        public List<Customer> GetSubscribedCustomersWithDiscount()
        {
            var customers = (from customer in _context.Customer
                            join membershipType in _context.MembershipType 
                                on customer.MembershipTypeId equals membershipType.Id
                            where customer.IsSubsribed && membershipType.DiscountRate > 10
                            select customer).ToList();

            return customers;
        }

        // 5. Afficher la liste des films avec leur genre (jointure Movie et Genre)
        public List<MovieGenreDto> GetMoviesWithGenre()
        {
            var moviesWithGenre = (from movie in _context.Movie
                                  join genre in _context.Genre on movie.GenreId equals genre.Id
                                  select new MovieGenreDto
                                  {
                                      MovieTitle = movie.Name,
                                      GenreName = genre.Name
                                  }).ToList();

            return moviesWithGenre;
        }

        // 6. Retourner les 3 genres les plus populaires (avec le plus de films)
        public List<GenrePopularityDto> GetTop3PopularGenres()
        {
            var topGenres = (from genre in _context.Genre
                            join movie in _context.Movie on genre.Id equals movie.GenreId into movies
                            select new GenrePopularityDto
                            {
                                GenreName = genre.Name,
                                MovieCount = movies.Count()
                            })
                            .OrderByDescending(g => g.MovieCount)
                            .Take(3)
                            .ToList();

            return topGenres;
        }
    }

    // DTO
    public class MovieGenreDto
    {
        public string MovieTitle { get; set; }
        public string GenreName { get; set; }
    }

    public class GenrePopularityDto
    {
        public string GenreName { get; set; }
        public int MovieCount { get; set; }
    }
}
