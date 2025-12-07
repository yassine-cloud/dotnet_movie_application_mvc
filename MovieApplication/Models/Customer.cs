using System.ComponentModel.DataAnnotations;

namespace MovieApplication.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        [Display(Name = "Membership Name")]
        public int MembershipTypeId { get; set; }
        public bool IsSubsribed { get; set; }

        public MembershipType? MembershipType { get; set; }
        public ICollection<Movie> Movies { get; set; } = new HashSet<Movie>();

        }
}
