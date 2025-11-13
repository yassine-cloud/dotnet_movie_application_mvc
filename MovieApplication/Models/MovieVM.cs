using Microsoft.AspNetCore.Http;

namespace MovieApplication.Models
{
    public class MovieVM
    {
        public Movie movie { get; set; }
        public IFormFile photo { get; set; }
    }
}
