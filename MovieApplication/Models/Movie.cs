using System.ComponentModel.DataAnnotations;

namespace MovieApplication.Models
{
    public class Movie
    {
        public Movie() { 
            Customers = new HashSet<Customer>();
        }

        public int Id { get; set; }
        public string? Name { get; set; }
        public int Stock {  get; set; } = 0;
        [Display(Name = "Genre")]
        public Guid GenreId { get; set; }
        public Genre? Genre { get; set; }
        public ICollection<Customer> Customers { get; set; }

        public string? ImageFile { get; set; }
        public DateTime? DateAjoutMovie { get; set; }
    }
}
