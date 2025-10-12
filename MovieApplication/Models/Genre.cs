using System.ComponentModel.DataAnnotations;

namespace MovieApplication.Models
{
    public class Genre
    {
        public Genre()
        {
            Movies = new HashSet<Movie>();
        }
        public Guid Id { get; set; }
        [Display(Name = "Genre")]
        public required string Name { get; set; }
        // optional: reverse navigation
        public ICollection<Movie> Movies { get; set; }
    }
}
